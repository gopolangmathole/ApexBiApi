using ApexBiApi.Data;
using ApexBiApi.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Entity Framework with SQL Server (or In-Memory for testing)
builder.Services.AddDbContext<SIMContext>(options =>
{
    // Use In-Memory database for development/testing
    options.UseInMemoryDatabase("SIMDatabase");
});

builder.Services.AddScoped<ISIMService, SIMService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); 
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
