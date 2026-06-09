using Communication.Grpc.Protos.SupplierService;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using SupplierService.Data;

namespace SupplierService.Services;

using SupplierGrpcService = Communication.Grpc.Protos.SupplierService.SupplierService;

public class SupplierServiceGrpc : SupplierGrpcService.SupplierServiceBase
{
    private readonly AppDbContext _dbContext;

    public SupplierServiceGrpc(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public override async Task<GetSuppliersResponse> GetSuppliers(GetSuppliersRequest request, ServerCallContext context)
    {
        var suppliers = await _dbContext.Suppliers
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync(context.CancellationToken);

        var response = new GetSuppliersResponse();
        response.Suppliers.AddRange(suppliers.Select(s => new SupplierItem
        {
            Id = s.Id,
            Name = s.Name,
            Contact = s.Contact,
            Country = s.Country
        }));
        return response;
    }

    public override async Task<SupplierItem> GetSupplierById(GetSupplierByIdRequest request, ServerCallContext context)
    {
        var supplier = await _dbContext.Suppliers.FindAsync(request.Id);
        if (supplier == null)
            throw new RpcException(new Status(StatusCode.NotFound, $"Supplier {request.Id} not found"));

        return new SupplierItem
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Contact = supplier.Contact,
            Country = supplier.Country
        };
    }

    public override async Task<SupplierItem> CreateSupplier(CreateSupplierRequest request, ServerCallContext context)
    {
        var supplier = new Supplier
        {
            Name = request.Name,
            Contact = request.Contact,
            Country = request.Country
        };

        _dbContext.Suppliers.Add(supplier);
        await _dbContext.SaveChangesAsync(context.CancellationToken);

        return new SupplierItem
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Contact = supplier.Contact,
            Country = supplier.Country
        };
    }
}