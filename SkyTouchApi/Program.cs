using SkyTouchApi.DAL;
using SkyTouchApi.Interfaces;
using SkyTouchApi.Models;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy.WithOrigins("http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

// Read connection string
var connectionString = builder.Configuration.GetConnectionString("SchoolDbConnection");
builder.Services.AddScoped<IAcademicYearRepository, DAL_AcademicYear>();
builder.Services.AddScoped<IMenuRepository, DAL_Menu>();
builder.Services.AddScoped<DbHelper>();


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable CORS BEFORE MapControllers
app.UseCors("AllowAngular");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();