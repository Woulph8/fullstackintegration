using System.Net.Http.Json;
using Shared.Models;

namespace Client.Services;

public interface IProductService
{
    Task<Product[]?> GetProductsAsync(bool forceRefresh = false);
    Task<Product?> GetProductByIdAsync(int id, bool forceRefresh = false);
    void ClearCache();
}

public class ProductService : IProductService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProductService> _logger;
    
    // Cache to prevent redundant API calls
    private Product[]? _cachedProducts;
    private DateTime? _lastFetchTime;
    private readonly TimeSpan _cacheExpiry = TimeSpan.FromMinutes(5); // Cache for 5 minutes
    
    // Prevent multiple simultaneous calls to same endpoint
    private Task<Product[]?>? _ongoingProductsRequest;

    public ProductService(HttpClient httpClient, ILogger<ProductService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<Product[]?> GetProductsAsync(bool forceRefresh = false)
    {
        // Return cached data if valid and not forced refresh
        if (!forceRefresh && IsCacheValid())
        {
            _logger.LogInformation("Returning cached products ({ProductCount} items)", _cachedProducts?.Length ?? 0);
            return _cachedProducts;
        }

        // Prevent duplicate simultaneous calls
        if (_ongoingProductsRequest != null)
        {
            _logger.LogInformation("Waiting for ongoing products request to complete");
            return await _ongoingProductsRequest;
        }

        try
        {
            _logger.LogInformation("Fetching products from API (forceRefresh: {ForceRefresh})", forceRefresh);
            
            // Create single request task
            _ongoingProductsRequest = FetchProductsFromApi();
            var products = await _ongoingProductsRequest;

            // Update cache
            if (products != null)
            {
                _cachedProducts = products;
                _lastFetchTime = DateTime.Now;
                _logger.LogInformation("Products cached successfully ({ProductCount} items)", products.Length);
            }

            return products;
        }
        finally
        {
            _ongoingProductsRequest = null;
        }
    }

    public async Task<Product?> GetProductByIdAsync(int id, bool forceRefresh = false)
    {
        // Try to get from cached products first
        if (!forceRefresh && IsCacheValid() && _cachedProducts != null)
        {
            var cachedProduct = _cachedProducts.FirstOrDefault(p => p.Id == id);
            if (cachedProduct != null)
            {
                _logger.LogInformation("Returning cached product with ID {ProductId}", id);
                return cachedProduct;
            }
        }

        try
        {
            _logger.LogInformation("Fetching product {ProductId} from API", id);
            return await _httpClient.GetFromJsonAsync<Product>($"api/products/{id}");
        }
        catch (HttpRequestException httpEx)
        {
            _logger.LogError(httpEx, "Network error occurred while fetching product {ProductId}", id);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching product {ProductId}", id);
            return null;
        }
    }

    public void ClearCache()
    {
        _logger.LogInformation("Clearing products cache");
        _cachedProducts = null;
        _lastFetchTime = null;
    }

    private bool IsCacheValid()
    {
        return _cachedProducts != null && 
               _lastFetchTime.HasValue && 
               DateTime.Now - _lastFetchTime.Value < _cacheExpiry;
    }

    private async Task<Product[]?> FetchProductsFromApi()
    {
        try
        {
            // Single optimized API call
            var products = await _httpClient.GetFromJsonAsync<Product[]>("api/products");
            
            if (products != null && products.Length > 0)
            {
                _logger.LogInformation("Successfully fetched {ProductCount} products from API", products.Length);
                return products;
            }
            else
            {
                _logger.LogWarning("API returned empty or null product list");
                return Array.Empty<Product>();
            }
        }
        catch (HttpRequestException httpEx)
        {
            _logger.LogError(httpEx, "Network error occurred while fetching products");
            throw;
        }
        catch (System.Text.Json.JsonException jsonEx)
        {
            _logger.LogError(jsonEx, "JSON deserialization error occurred");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while fetching products");
            throw;
        }
    }
}