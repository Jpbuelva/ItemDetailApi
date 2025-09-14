using ItemDetailApi.Application.Interfaces;
using ItemDetailApi.Application.Profiles;
using ItemDetailApi.Application.Services;
using ItemDetailApi.Domain.Interfaces.Repositories;
using ItemDetailApi.Infrastructure.Data.JsonRepositories;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register repositories
var dataPath = Path.Combine(
    builder.Environment.ContentRootPath, // => ...\ItemDetailApi\src\ItemDetailApi.Api
    "..",                               // => sube a ...\ItemDetailApi\src
    "ItemDetailApi.Infrastructure",
    "Data"
);

// Normaliza la ruta absoluta
dataPath = Path.GetFullPath(dataPath);
builder.Services.AddScoped<IProductRepository>(_ =>
    new JsonProductRepository(Path.Combine(dataPath, "products.json"))); 
builder.Services.AddScoped<ISellerRepository>(_ =>
    new JsonSellerRepository(Path.Combine(dataPath, "sellers.json")));
builder.Services.AddScoped<ICategoryRepository>(_ =>
    new JsonCategoryRepository(Path.Combine(dataPath, "categories.json")));

// Register services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile(new MappingProfile());
});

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