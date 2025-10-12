using System.Reflection.Metadata;
using Cmd.Application.Dashbaord;
using Cmd.Application.Shared.Interfaces;
using Cmd.Infrastructure;
using Cmd.Persestence.Data;
using Doraemon.Application;
using Doraemon.Domain.Identity.Jwt;
using Doraemon.Domain.Primitives.Entity.Identity;
using Doraemon.Web.Identity.Jwt.Option;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddIdentity<DoraemonUser<Guid>, DoraemonRole<Guid>>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<CmdDbContext>()
.AddDefaultTokenProviders();
var jwtOptions = builder.Configuration.GetSection("JwtOptions").Get<JwtOptions>();
builder.Services.AddJwtBearerAuthentication(jwtOptions!);
builder.Services.AddDbContext<CmdDbContext>(d =>
    d.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure();
builder.Services.AddDoRequestHandlers(typeof(Cmd.Application.TenantDashbaord.AssemblyReference).Assembly,
    typeof(Cmd.Application.Dashboard.AssemblyReference).Assembly);
var app = builder.Build();
app.MapControllers();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.Run();