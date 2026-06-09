using Communication.Grpc.Protos.ProductService;
using Communication.Grpc.Protos.SupplierService;
using CatalogApi.Dtos;
using Grpc.Net.Client;

AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();
app.UseCors();

var productServiceUrl = builder.Configuration["Services:ProductService"] ?? "http://localhost:5101";
var supplierServiceUrl = builder.Configuration["Services:SupplierService"] ?? "http://localhost:5201";

GrpcChannel CreateProductChannel() => GrpcChannel.ForAddress(productServiceUrl,
    new GrpcChannelOptions
    {
        HttpHandler = new SocketsHttpHandler
        {
            EnableMultipleHttp2Connections = true
        }
    });

GrpcChannel CreateSupplierChannel() => GrpcChannel.ForAddress(supplierServiceUrl,
    new GrpcChannelOptions
    {
        HttpHandler = new SocketsHttpHandler
        {
            EnableMultipleHttp2Connections = true
        }
    });

// Products endpoints
app.MapGet("/api/products", async () =>
{
    using var channel = CreateProductChannel();
    var client = new ProductService.ProductServiceClient(channel);
    var response = await client.GetProductsAsync(new GetProductsRequest());
    return Results.Ok(response.Products);
});

app.MapGet("/api/products/{id}", async (int id) =>
{
    using var channel = CreateProductChannel();
    var client = new ProductService.ProductServiceClient(channel);
    var product = await client.GetProductByIdAsync(new GetProductByIdRequest { Id = id });
    return Results.Ok(product);
});

app.MapPost("/api/products", async (CreateProductDto dto) =>
{
    using var channel = CreateProductChannel();
    var client = new ProductService.ProductServiceClient(channel);
    var product = await client.CreateProductAsync(new CreateProductRequest
    {
        Name = dto.Name,
        Price = dto.Price,
        Category = dto.Category
    });
    return Results.Created($"/api/products/{product.Id}", product);
});

// Suppliers endpoints
app.MapGet("/api/suppliers", async () =>
{
    using var channel = CreateSupplierChannel();
    var client = new SupplierService.SupplierServiceClient(channel);
    var response = await client.GetSuppliersAsync(new GetSuppliersRequest());
    return Results.Ok(response.Suppliers);
});

app.MapGet("/api/suppliers/{id}", async (int id) =>
{
    using var channel = CreateSupplierChannel();
    var client = new SupplierService.SupplierServiceClient(channel);
    var supplier = await client.GetSupplierByIdAsync(new GetSupplierByIdRequest { Id = id });
    return Results.Ok(supplier);
});

app.MapPost("/api/suppliers", async (CreateSupplierDto dto) =>
{
    using var channel = CreateSupplierChannel();
    var client = new SupplierService.SupplierServiceClient(channel);
    var supplier = await client.CreateSupplierAsync(new CreateSupplierRequest
    {
        Name = dto.Name,
        Contact = dto.Contact,
        Country = dto.Country
    });
    return Results.Created($"/api/suppliers/{supplier.Id}", supplier);
});

app.Run();