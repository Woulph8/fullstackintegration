using Shared.Models;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Configure JSON serialization options
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.WriteIndented = true;
});

// Add CORS for Blazor client
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()  
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
// Remove HTTPS redirection for development since we're using HTTP
// app.UseHttpsRedirection();
app.UseCors("AllowBlazorClient");

// API endpoint for products - returns proper Product objects with default sample data
app.MapGet("/api/products", (ILogger<Program> logger) =>
{
    logger.LogInformation("API /api/products called");
    
    // Use the default sample products from the Product class
    var products = Product.GetSampleProducts();
    
    logger.LogInformation("Returning {ProductCount} products with enhanced JSON structure", products.Length);
    return Results.Ok(products);
});

// Test endpoint to verify JSON formatting
app.MapGet("/api/test", () =>
{
    return Results.Ok(new { 
        message = "API is working!", 
        timestamp = DateTime.Now,
        version = "1.0"
    });
});

app.Run();
