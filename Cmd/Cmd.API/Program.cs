using System.Reflection.Metadata;
using Cmd.Application.Dashbaord;
using Cmd.Application.Shared.Interfaces;
using Cmd.Infrastructure;
using Cmd.Persestence.Data;
using Doraemon.Application;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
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