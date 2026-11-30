using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<BancoContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("Padrao")!));

builder.Services.AddScoped<IContaService, ContaService>();
builder.Services.AddScoped<IContaRepository, ContaRepository>();
var app = builder.Build();

app.MapControllers();

app.Run();
