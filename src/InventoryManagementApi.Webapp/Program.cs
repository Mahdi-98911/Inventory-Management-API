using InventoryManagementApi.Data;
using InventoryManagementApi.Models;
using InventoryManagementApi.Repositories;
using InventoryManagementApi.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();


app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        var exceptionHandlerFeature = context.Features.Get<IExceptionHandlerFeature>();
        var exception = exceptionHandlerFeature?.Error;

        var (statusCode, title) = exception switch
        {
            ArgumentException => (StatusCodes.Status400BadRequest, exception.Message),
            KeyNotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            InvalidOperationException => (StatusCodes.Status409Conflict, exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title
        };

        await context.Response.WriteAsJsonAsync(problemDetails);
    });
});
app.MapGet("/categories", async (ICategoryService categoryservice) =>
{
    var categories = await categoryservice.GetAllCategoriesAsync();
    return Results.Ok(categories);


});

app.MapGet("/categories/{id}", async (int id, ICategoryService categoryService) =>
{
    var category = await categoryService.GetCategoryByIdAsync(id);
    return category is null ? Results.NotFound() : Results.Ok(category);
});

app.MapPost("/categories", async (Category category, ICategoryService categoryService) =>
{
    var createdCategory = await categoryService.AddCategoryAsync(category);
    return Results.Created($"/categories/{createdCategory.Id}", createdCategory);
});

app.MapPut("/categories/{id}", async (int id, Category category, ICategoryService categoryservice) =>
{
    category.Id = id;
    await categoryservice.UpdateCategoryAsync(id , category);
    return Results.NoContent();
});

app.MapDelete("/categories/{id}", async (int id, ICategoryService categoryService) =>
{
    await categoryService.DeleteCategoryAsync(id);
    return Results.NoContent();
});

app.MapGet("/products", async (IProductService productservice) =>
{
    var products = await productservice.GetAllProductsAsync();
    return Results.Ok(products);
});

app.MapGet("/products/{id}", async (int id, IProductService productservice) =>
{
    var product = await productservice.GetByProductIdAsync(id);
    return product is null ? Results.NotFound() : Results.Ok(product);
});
app.MapPost("/products", async (Product product, IProductService productservice) =>
{
    var product1 = await productservice.AddProductAsync(product.Name, product.SKU, product.Price, product.StockQuantity, product.CategoryId);
    return Results.Created($"/products/{product1.Id}", product1);
});
app.MapPut("/products/{id}", async (int id, Product product, IProductService productservice) =>
{
    await productservice.UpdateProductAsync(id, product.Name , product.SKU , product.Price , product.StockQuantity , product.CategoryId);
    return Results.NoContent();
});
app.MapDelete("/products/{id}", async (int id, IProductService productservice) =>
{
    await productservice.DeleteProductAsync(id);
    return Results.NoContent();
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();

