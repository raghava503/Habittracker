using HabitTracker.Api.Data;
using Microsoft.EntityFrameworkCore;
using HabitTracker.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDb>(o => o.UseSqlite("Data Source=habits.db"));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IHabitService, HabitService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    
    app.UseSwagger();   
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();




app.Run();

