using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Client;
using Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient to point to the API server
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5226") });

// Register optimized services with caching
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IWeatherService, WeatherService>();

await builder.Build().RunAsync();
