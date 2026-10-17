using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/suppliers")]
public class SuppliersController(ISupplierService supplierService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreatedResponseDto>> CreateSupplier(CreateSupplierRequestDto requestDto, CancellationToken cancellationToken)
    {
        var created = await supplierService.CreateSupplier(requestDto, cancellationToken);
        return CreatedAtAction(nameof(GetSupplierById), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<ActionResult<List<SupplierResponseDto>>> GetSuppliers(CancellationToken cancellationToken)
        => await supplierService.GetSuppliers(cancellationToken);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SupplierResponseDto>> GetSupplierById(Guid id, CancellationToken cancellationToken)
        => await supplierService.GetSupplierById(id, cancellationToken);

    [HttpPost("{id:guid}/products")]
    public async Task<ActionResult<CreatedResponseDto>> AddSupplierProduct(Guid id, CreateSupplierProductRequestDto requestDto,
        CancellationToken cancellationToken)
        => StatusCode(StatusCodes.Status201Created, await supplierService.AddSupplierProduct(id, requestDto, cancellationToken));

    [HttpGet("{id:guid}/products")]
    public async Task<ActionResult<List<SupplierProductResponseDto>>> GetSupplierProducts(Guid id, CancellationToken cancellationToken)
        => await supplierService.GetSupplierProducts(id, cancellationToken);
}
