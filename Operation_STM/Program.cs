
using Microsoft.EntityFrameworkCore;
using Operation_STM.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Add DbContext with SQL Server
builder.Services.AddDbContext<SmartTaskManagerDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SmartTaskManagerConnection")
        ?? "Server=.\\SQLEXPRESS;Database=SmartTaskManager;Integrated Security=True;TrustServerCertificate=True;"
    )
);

// Learn more about configuring Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

