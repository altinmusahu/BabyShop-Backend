using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
public class ProductReviewsController(IProductReviewService productReviewService) : ControllerBase
{
    [HttpPost("api/products/{productId:guid}/reviews")]
    public async Task<ActionResult<CreatedResponseDto>> CreateReview(Guid productId, CreateProductReviewRequestDto requestDto,
        CancellationToken cancellationToken)
        => StatusCode(StatusCodes.Status201Created, await productReviewService.CreateReview(productId, requestDto, cancellationToken));

    /// <summary>
    /// Gets the approved Reviews of a Product (what the shop shows)
    /// </summary>
    [HttpGet("api/products/{productId:guid}/reviews")]
    public async Task<ActionResult<List<ProductReviewResponseDto>>> GetProductReviews(Guid productId, CancellationToken cancellationToken)
        => await productReviewService.GetReviews(productId, ReviewStatus.Approved, cancellationToken);

    /// <summary>
    /// Gets Reviews for moderation, e.g. ?status=Pending
    /// </summary>
    [HttpGet("api/reviews")]
    public async Task<ActionResult<List<ProductReviewResponseDto>>> GetReviews([FromQuery] ReviewStatus? status, CancellationToken cancellationToken)
        => await productReviewService.GetReviews(null, status, cancellationToken);

    [HttpPut("api/reviews/{id:guid}/status")]
    public async Task<IActionResult> ModerateReview(Guid id, ModerateProductReviewRequestDto requestDto, CancellationToken cancellationToken)
    {
        await productReviewService.ModerateReview(id, requestDto, cancellationToken);
        return NoContent();
    }
}
