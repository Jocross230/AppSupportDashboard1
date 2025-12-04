using AppSupportDashboard1.Data;
using AppSupportDashboard1.Interface;
using AppSupportDashboard1.Services;
using AppSupportDashboard1.RepositoryLayer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<MonitorDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ibs_db")));
/*builder.Services.AddDbContext<CoralPayDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CoralPayDB")));*/





//builder.Services.AddScoped<IQueryService, USSDQueryService>();
//builder.Services.AddScoped<IQueryService, CoralPayQueryService>();
builder.Services.AddScoped<IRetailUserProfileService, RetailUserProfileService>();
builder.Services.AddScoped<IUserProfileRepository, UserProfileRepository>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IRexceptionLimitRepository, RexceptionLimitRepository>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IUserAccountService, UserAccountService>();
builder.Services.AddScoped<IUserAccountRepository, UserAccountRepository>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<ITokenRepository, TokenRepository>();
builder.Services.AddScoped<IRexceptionLimitService, RexceptionLimitService>();


var app = builder.Build();

app.UseSwagger();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AppSupportDashboard1 v1");
    });
}
else
{
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/AppSupportDashboard1/swagger/v1/swagger.json", "AppSupportDashboard1 v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
