using Blogers.Application;
using Blogers.Persistense;
using Blogers.Persistense.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connStr = "Data Source=BlogersAPI.db";
var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlite(connStr)
    .Options;

builder.Services
    .AddApplication()
    .AddPersistence(options);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();

    if (!context.Blogers.Any())
    {
        var p = new Blogers.Domain.Entities.Person("API Тест", DateTime.Now.AddYears(-20));
        var b = new Blogers.Domain.Entities.Bloger(p, "api_user", 100);
        context.Blogers.Add(b);
        context.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();