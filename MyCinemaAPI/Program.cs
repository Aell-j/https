using Microsoft.AspNetCore.Cors;
using MyCinemaAPI.Data; 

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();

builder.Services.AddSingleton<DataBase>();

var app = builder.Build();

app.UseCors("AllowAll");
app.MapControllers();

var db = app.Services.GetRequiredService<DataBase>();
db.CreateTableIfNotExists();

app.Run();