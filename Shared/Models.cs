using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace Shared.Models;

public class WeatherForecast
{
    public DateOnly Date { get; set; }
    public int TemperatureC { get; set; }
    public string? Summary { get; set; }
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

public class Product
{
    /// <summary>
    /// Unique identifier for the product
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; set; }

    /// <summary>
    /// Product name
    /// </summary>
    [JsonPropertyName("name")]
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Product price in USD
    /// </summary>
    [JsonPropertyName("price")]
    [Range(0.01, 99999.99)]
    public double Price { get; set; }

    /// <summary>
    /// Available stock quantity
    /// </summary>
    [JsonPropertyName("stock")]
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    /// <summary>
    /// Product description (optional)
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Product category (optional)
    /// </summary>
    [JsonPropertyName("category")]
    public string? Category { get; set; }

    /// <summary>
    /// Indicates if the product is currently available
    /// </summary>
    [JsonPropertyName("isAvailable")]
    public bool IsAvailable => Stock > 0;

    /// <summary>
    /// Formatted price string for display
    /// </summary>
    [JsonIgnore]
    public string FormattedPrice => $"${Price:F2}";

    /// <summary>
    /// Stock status for display
    /// </summary>
    [JsonIgnore]
    public string StockStatus => Stock > 0 ? $"{Stock} in stock" : "Out of stock";

    /// <summary>
    /// Creates default sample products for testing
    /// </summary>
    public static Product[] GetSampleProducts()
    {
        return new Product[]
        {
            new Product 
            { 
                Id = 1, 
                Name = "Laptop", 
                Price = 1200.50, 
                Stock = 25,
                Description = "High-performance laptop for work and gaming",
                Category = "Electronics"
            },
            new Product 
            { 
                Id = 2, 
                Name = "Headphones", 
                Price = 50.00, 
                Stock = 100,
                Description = "Wireless noise-cancelling headphones",
                Category = "Audio"
            },
            new Product 
            { 
                Id = 3, 
                Name = "Mouse", 
                Price = 25.99, 
                Stock = 50,
                Description = "Ergonomic wireless mouse",
                Category = "Accessories"
            },
            new Product 
            { 
                Id = 4, 
                Name = "Keyboard", 
                Price = 75.00, 
                Stock = 30,
                Description = "Mechanical gaming keyboard with RGB lighting",
                Category = "Accessories"
            },
            new Product 
            { 
                Id = 5, 
                Name = "Monitor", 
                Price = 299.99, 
                Stock = 15,
                Description = "27-inch 4K monitor",
                Category = "Electronics"
            },
            new Product 
            { 
                Id = 6, 
                Name = "Webcam", 
                Price = 89.99, 
                Stock = 0,
                Description = "HD webcam for video conferencing",
                Category = "Electronics"
            }
        };
    }
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? ErrorMessage { get; set; }
}