/*using AppSupportDashboard1.Data;
using AppSupportDashboard1.Interface;
using AppSupportDashboard1.Model.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Linq.Expressions;
using System.Reflection;

namespace AppSupportDashboard1.Services
{
    public class USSDQueryService : IQueryService
    {
        private readonly MonitorDbContext _db;

        // map entity name -> DbSet property name or type (optional)
        private readonly Dictionary<string, PropertyInfo> _dbSetProps;

        public USSDQueryService(MonitorDbContext db)
        {
            _db = db;
            
            _dbSetProps = _db.GetType()
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>))
                .ToDictionary(p => p.PropertyType.GetGenericArguments()[0].Name, p => p, StringComparer.OrdinalIgnoreCase);
        }

        public async Task<QueryResultDto> QueryAsync(QueryRequestDto request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Entity))
                    return new QueryResultDto { Success = false, Message = "Invalid request: Entity required." };

                if (!_dbSetProps.TryGetValue(request.Entity, out var prop))
                    return new QueryResultDto { Success = false, Message = $"Entity '{request.Entity}' is not exposed by the DbContext." };

                var entityType = prop.PropertyType.GetGenericArguments()[0];
                var dbSet = (IQueryable)prop.GetValue(_db)!; 

                
                var query = dbSet.AsQueryable(); 

                
                if (request.Filters != null && request.Filters.Any())
                {
                    foreach (var f in request.Filters)
                    {
                        query = ApplyFilter(query, entityType, f);
                    }
                }

                
                var totalCount = await CountAsync(query, entityType);

                
                if (request.Sort != null && !string.IsNullOrEmpty(request.Sort.Field))
                {
                    query = ApplyOrderBy(query, entityType, request.Sort.Field, request.Sort.Direction);
                }
                else
                {
                    
                    var preferred = entityType.GetProperty("LogDateTime") ?? entityType.GetProperty("TransactionDate") ?? entityType.GetProperty("CreatedAt");
                    if (preferred != null)
                        query = ApplyOrderBy(query, entityType, preferred.Name, "desc");
                }

                
                var page = request.Pagination?.Page ?? 1;
                var pageSize = request.Pagination?.PageSize ?? 20;
                query = ApplyPaging(query, page, pageSize);

                //Console.WriteLine($"Selected columns: {string.Join(", ", selectedColumns)}");

                var resultList = await ToListAsync(query, entityType, request.Select);

                var totalPages = pageSize == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

                return new QueryResultDto
                {
                    Success = true,
                    Message = "Query executed",
                    Data = resultList,
                    Pagination = new PaginationInfo
                    {
                        TotalRecords = totalCount,
                        TotalPages = totalPages,
                        CurrentPage = page,
                        PageSize = pageSize
                    }
                };
            }
            catch (Exception ex)
            {
                
                return new QueryResultDto { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        #region Helpers: dynamic expression building & execution

        private IQueryable ApplyFilter(IQueryable source, Type entityType, FilterDto f)
        {
            
            var parameter = Expression.Parameter(entityType, "x");
            var prop = entityType.GetProperty(f.Field, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (prop == null) return source; 

            var member = Expression.Property(parameter, prop);
            Expression? predicate = null;

            var op = (f.Operator ?? "eq").ToLowerInvariant();

            if (op == "in" && f.Value is IEnumerable vals)
            {
                
                var constVals = Expression.Constant(((IEnumerable)f.Value).Cast<object>().Select(v => ChangeType(v, prop.PropertyType)).ToList());
                var containsMethod = typeof(Enumerable).GetMethods(BindingFlags.Static | BindingFlags.Public)
                    .First(m => m.Name == "Contains" && m.GetParameters().Length == 2)
                    .MakeGenericMethod(prop.PropertyType);
                predicate = Expression.Call(null, containsMethod, constVals, member);
            }
            else if (op == "between" && f.Value is IEnumerable rangeVals)
            {
                var arr = rangeVals.Cast<object>().ToArray();
                if (arr.Length >= 2)
                {
                    var v0 = ChangeType(arr[0], prop.PropertyType);
                    var v1 = ChangeType(arr[1], prop.PropertyType);
                    var lower = Expression.GreaterThanOrEqual(member, Expression.Constant(v0));
                    var upper = Expression.LessThanOrEqual(member, Expression.Constant(v1));
                    predicate = Expression.AndAlso(lower, upper);
                }
            }
            else
            {
                
                var valueObj = ChangeType(f.Value, prop.PropertyType);
                var constant = Expression.Constant(valueObj, prop.PropertyType);

                switch (op)
                {
                    case "eq":
                        predicate = Expression.Equal(member, constant);
                        break;
                    case "neq":
                        predicate = Expression.NotEqual(member, constant);
                        break;
                    case "gt":
                        predicate = Expression.GreaterThan(member, constant);
                        break;
                    case "gte":
                        predicate = Expression.GreaterThanOrEqual(member, constant);
                        break;
                    case "lt":
                        predicate = Expression.LessThan(member, constant);
                        break;
                    case "lte":
                        predicate = Expression.LessThanOrEqual(member, constant);
                        break;
                    case "contains":
                    case "startswith":
                    case "endswith":
                        
                        var methodName = op == "contains" ? "Contains" : (op == "startswith" ? "StartsWith" : "EndsWith");
                        var notNull = Expression.NotEqual(member, Expression.Constant(null));
                        var method = typeof(string).GetMethod(methodName, new[] { typeof(string) });
                        if (method != null)
                        {
                            var call = Expression.Call(member, method, Expression.Constant(valueObj?.ToString() ?? string.Empty));
                            predicate = Expression.AndAlso(notNull, call);
                        }
                        break;
                    default:
                        
                        break;
                }
            }

            if (predicate == null) return source;

            var lambda = Expression.Lambda(predicate, parameter);

            
            var whereMethod = typeof(Queryable).GetMethods()
                .Where(m => m.Name == "Where" && m.IsGenericMethodDefinition)
                .First(m => m.GetParameters().Length == 2)
                .MakeGenericMethod(entityType);

            return (IQueryable)whereMethod.Invoke(null, new object[] { source, lambda })!;
        }

        private IQueryable ApplyOrderBy(IQueryable source, Type entityType, string field, string direction)
        {
            var prop = entityType.GetProperty(field, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (prop == null) return source;

            var parameter = Expression.Parameter(entityType, "x");
            var member = Expression.Property(parameter, prop);
            var lambda = Expression.Lambda(member, parameter);

            var methodName = direction?.ToLower() == "asc" ? "OrderBy" : "OrderByDescending";

            var method = typeof(Queryable).GetMethods().First(
                m => m.Name == methodName && m.GetParameters().Length == 2)
                .MakeGenericMethod(entityType, prop.PropertyType);

            return (IQueryable)method.Invoke(null, new object[] { source, lambda })!;
        }

        private IQueryable ApplyPaging(IQueryable source, int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize <= 0) pageSize = 20;
            var skip = (page - 1) * pageSize;

            var elementType = source.ElementType;

            var skipMethod = typeof(Queryable).GetMethods().First(m => m.Name == "Skip" && m.GetParameters().Length == 2).MakeGenericMethod(elementType);
            var takeMethod = typeof(Queryable).GetMethods().First(m => m.Name == "Take" && m.GetParameters().Length == 2).MakeGenericMethod(elementType);

            source = (IQueryable)skipMethod.Invoke(null, new object[] { source, skip })!;
            source = (IQueryable)takeMethod.Invoke(null, new object[] { source, pageSize })!;
            return source;
        }

        private async Task<int> CountAsync(IQueryable query, Type entityType)
        {
            var countMethod = typeof(EntityFrameworkQueryableExtensions)
                .GetMethods(BindingFlags.Static | BindingFlags.Public)
                .Where(m => m.Name == "CountAsync" && m.GetParameters().Length >= 1)
                .First()
                .MakeGenericMethod(entityType);

            var task = (Task)countMethod.Invoke(null, new object[] { query, default(System.Threading.CancellationToken) })!;
            await task.ConfigureAwait(false);
            var resultProp = task.GetType().GetProperty("Result");
            return (int)resultProp!.GetValue(task)!;
        }
        private async Task<List<object>> ToListAsync(IQueryable query, Type entityType, List<string>? select)
        {
            // Get the EF Core ToListAsync method for the entity type
            var toListMethod = typeof(EntityFrameworkQueryableExtensions)
                .GetMethods(BindingFlags.Static | BindingFlags.Public)
                .First(m => m.Name == "ToListAsync" && m.GetParameters().Length >= 1)
                .MakeGenericMethod(entityType);

            // Invoke ToListAsync dynamically
            var task = (Task)toListMethod.Invoke(null, new object[] { query, default(System.Threading.CancellationToken) })!;
            await task.ConfigureAwait(false);

            var resultProp = task.GetType().GetProperty("Result");
            var list = (IEnumerable)resultProp!.GetValue(task)!;

            if (select == null || !select.Any())
                return list.Cast<object>().ToList();

            // Project only the selected fields
            var outList = new List<object>();
            foreach (var item in list)
            {
                var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                foreach (var s in select)
                {
                    var propInfo = entityType.GetProperty(s, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                    dict[s] = propInfo?.GetValue(item);
                }
                outList.Add(dict);
            }

            return outList;
        }



        *//*private async Task<List<object>> ToListAsync(IQueryable query, Type entityType, List<string>? select)
        {
            // if select null -> return entire entity instances
            var toListMethod = typeof(EntityFrameworkQueryableExtensions)
                .GetMethods(BindingFlags.Static | BindingFlags.Public)
                .Where(m => m.Name == "ToListAsync" && m.GetParameters().Length >= 1)
                .First()
                .MakeGenericMethod(entityType);

            var task = (Task)toListMethod.Invoke(null, new object[] { query, default(System.Threading.CancellationToken) })!;
            await task.ConfigureAwait(false);
            var resultProp = task.GetType().GetProperty("Result");
            var list = (IEnumerable)resultProp!.GetValue(task)!;

            var outList = new List<object>();
            foreach (var item in list)
            {
                if (select == null || !select.Any())
                {
                    outList.Add(item);
                }
                else
                {
                    // project to dictionary of selected fields
                    var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                    foreach (var s in select)
                    {
                        var p = entityType.GetProperty(s, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                        if (p != null)
                        {
                            dict[s] = p.GetValue(item);
                        }
                        else
                        {
                            dict[s] = null;
                        }
                    }
                    outList.Add(dict);
                }
            }
            return outList;
        }*//*
        private object? ChangeType(object value, Type targetType)
        {
            if (value == null || value is DBNull)
                return null;

            var underlying = Nullable.GetUnderlyingType(targetType) ?? targetType;

            try
            {
                if (underlying.IsEnum)
                    return Enum.Parse(underlying, value.ToString()!, true);

                if (underlying == typeof(Guid))
                    return Guid.Parse(value.ToString()!);

                if (underlying == typeof(DateTime))
                    return DateTime.Parse(value.ToString()!);

                if (underlying == typeof(decimal))
                    return Convert.ToDecimal(value);

                if (underlying == typeof(long))
                {
                    if (value is int iVal) return (long)iVal;  // handle int -> long
                    return Convert.ToInt64(value);
                }

                if (underlying == typeof(int))
                    return Convert.ToInt32(value);

                return Convert.ChangeType(value, underlying);
            }
            catch
            {
                return null;
            }
        }


        *//*private object? ChangeType(object value, Type targetType)
        {
            if (value == null || value is DBNull)
                return null;

            
            var underlying = Nullable.GetUnderlyingType(targetType) ?? targetType;

            
            if (underlying.IsInstanceOfType(value))
                return value;

            try
            {
                
                if (underlying == typeof(DateTime))
                    return DateTime.Parse(value.ToString());

                
                if (underlying == typeof(decimal))
                    return Convert.ToDecimal(value);

                
                if (underlying == typeof(Guid))
                    return Guid.Parse(value.ToString());

                
                if (underlying.IsEnum)
                    return Enum.Parse(underlying, value.ToString(), true);

                
                return Convert.ChangeType(value, underlying);
            }
            catch
            {
                return null; 
            }
        }*//*




        #endregion
    }
}

*/