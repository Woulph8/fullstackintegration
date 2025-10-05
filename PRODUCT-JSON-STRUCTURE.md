# Product Class JSON Structure

## Default JSON Response Format

The Product class now returns enhanced JSON with the following structure:

```json
[
  {
    "id": 1,
    "name": "Laptop",
    "price": 1200.50,
    "stock": 25,
    "description": "High-performance laptop for work and gaming",
    "category": "Electronics",
    "isAvailable": true
  },
  {
    "id": 2,
    "name": "Headphones",
    "price": 50.00,
    "stock": 100,
    "description": "Wireless noise-cancelling headphones",
    "category": "Audio",
    "isAvailable": true
  },
  {
    "id": 3,
    "name": "Mouse",
    "price": 25.99,
    "stock": 50,
    "description": "Ergonomic wireless mouse",
    "category": "Accessories",
    "isAvailable": true
  },
  {
    "id": 4,
    "name": "Keyboard",
    "price": 75.00,
    "stock": 30,
    "description": "Mechanical gaming keyboard with RGB lighting",
    "category": "Accessories",
    "isAvailable": true
  },
  {
    "id": 5,
    "name": "Monitor",
    "price": 299.99,
    "stock": 15,
    "description": "27-inch 4K monitor",
    "category": "Electronics",
    "isAvailable": true
  },
  {
    "id": 6,
    "name": "Webcam",
    "price": 89.99,
    "stock": 0,
    "description": "HD webcam for video conferencing",
    "category": "Electronics",
    "isAvailable": false
  }
]
```

## Product Class Features

### Core Properties
- **id**: Unique product identifier
- **name**: Product name (required, 1-100 characters)
- **price**: Price in USD (0.01 - 99999.99)
- **stock**: Available quantity (0 or positive)
- **description**: Optional product description
- **category**: Optional product category

### Computed Properties
- **isAvailable**: Automatically calculated based on stock > 0
- **formattedPrice**: Display-friendly price string ($XX.XX) - excluded from JSON
- **stockStatus**: Human-readable stock status - excluded from JSON

### JSON Serialization
- Uses camelCase naming (id, name, price, etc.)
- Pretty-printed JSON for development
- Proper type validation with data annotations
- JsonIgnore for computed display properties

### Default Sample Data
- 6 sample products with varied categories
- Mix of in-stock and out-of-stock items
- Realistic pricing and descriptions
- Available via `Product.GetSampleProducts()` method

## Usage

### Server-side
```csharp
var products = Product.GetSampleProducts();
return Results.Ok(products);
```

### Client-side
```csharp
var products = await Http.GetFromJsonAsync<Product[]>("api/products");
```

The JSON structure supports all application requirements with proper validation, serialization, and default sample data.