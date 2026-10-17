using BabyShop.Domain.Pagination;
using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreatedResponseDto>> CreateProduct(CreateProductRequestDto requestDto, CancellationToken cancellationToken)
    {
        var created = await productService.CreateProduct(requestDto, cancellationToken);
        return CreatedAtAction(nameof(GetProductById), new { id = created.Id, language = requestDto.Translations[0].Language }, created);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<ProductListItemResponseDto>>> GetProducts([FromQuery] string language, [FromQuery] Guid? categoryId,
        CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => await productService.GetProducts(language, categoryId, page, pageSize, cancellationToken);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDetailsResponseDto>> GetProductById(Guid id, [FromQuery] string language, CancellationToken cancellationToken)
        => await productService.GetProductById(id, language, cancellationToken);

    [HttpPost("{id:guid}/variants")]
    public async Task<ActionResult<CreatedResponseDto>> AddVariant(Guid id, CreateProductVariantRequestDto requestDto, CancellationToken cancellationToken)
        => StatusCode(StatusCodes.Status201Created, await productService.AddVariant(id, requestDto, cancellationToken));

    [HttpPost("{id:guid}/images")]
    public async Task<ActionResult<CreatedResponseDto>> AddImage(Guid id, CreateProductImageRequestDto requestDto, CancellationToken cancellationToken)
        => StatusCode(StatusCodes.Status201Created, await productService.AddImage(id, requestDto, cancellationToken));
}
