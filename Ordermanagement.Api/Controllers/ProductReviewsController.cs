using System.Security.Claims;
using BabyShop.CommonApi.Authorization;
using BabyShop.Domain.Enums;
using BabyShop.Domain.Utils.Services;
using static BabyShop.Domain.Dto.RecordRequestDto;

namespace BabyShop.Api.Controllers;

public static class ProductReviewsController
{
    public static void MapProductReviewsController(this WebApplication app)
    {
        var productReviews = app.MapGroup("/api/products/{productId:guid}/reviews").WithTags("Product Reviews");

        productReviews.MapGet("/", async (Guid productId, IProductReviewService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetReviews(productId, ReviewStatus.Approved, cancellationToken);

            return Results.Ok(result);
        }).AllowAnonymous();

        // The review is always written as the logged in user
        productReviews.MapPost("/", async (Guid productId, CreateProductReviewRequestDto requestDto, ClaimsPrincipal user,
            IProductReviewService service, CancellationToken cancellationToken) =>
        {
            var result = await service.CreateReview(productId, requestDto with { UserId = user.GetRequiredUserId() }, cancellationToken);

            return Results.Created($"/api/products/{productId}/reviews", result);
        });

        var moderation = app.MapGroup("/api/reviews").WithTags("Product Reviews").RequireAuthorization(Policies.ShopTeam);

        moderation.MapGet("/", async (ReviewStatus? status, IProductReviewService service, CancellationToken cancellationToken) =>
        {
            var result = await service.GetReviews(null, status, cancellationToken);

            return Results.Ok(result);
        });

        moderation.MapPut("/{id:guid}/status", async (Guid id, ModerateProductReviewRequestDto requestDto, IProductReviewService service,
            CancellationToken cancellationToken) =>
        {
            await service.ModerateReview(id, requestDto, cancellationToken);

            return Results.NoContent();
        });
    }
}
