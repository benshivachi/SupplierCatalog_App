using Communication.Grpc.Protos.ProductService;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;

namespace ProductService.Services;

using ProductGrpcService = Communication.Grpc.Protos.ProductService.ProductService;

public class ProductServiceGrpc : ProductGrpcService.ProductServiceBase
{
    private readonly AppDbContext _dbContext;

    public ProductServiceGrpc(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public override async Task<GetProductsResponse> GetProducts(GetProductsRequest request, ServerCallContext context)
    {
        var products = await _dbContext.Products
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .ToListAsync(context.CancellationToken);

        var response = new GetProductsResponse();
        response.Products.AddRange(products.Select(p => new ProductItem
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Category = p.Category
        }));
        return response;
    }

    public override async Task<ProductItem> GetProductById(GetProductByIdRequest request, ServerCallContext context)
    {
        var product = await _dbContext.Products.FindAsync(request.Id);
        if (product == null)
            throw new RpcException(new Status(StatusCode.NotFound, $"Product {request.Id} not found"));

        return new ProductItem
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Category = product.Category
        };
    }

    public override async Task<ProductItem> CreateProduct(CreateProductRequest request, ServerCallContext context)
    {
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            Category = request.Category
        };

        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync(context.CancellationToken);

        return new ProductItem
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Category = product.Category
        };
    }
}