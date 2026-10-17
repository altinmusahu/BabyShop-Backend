using BabyShop.Domain.Utils.Services;
using Microsoft.AspNetCore.Mvc;
using static BabyShop.Domain.Dto.RecordRequestDto;
using static BabyShop.Domain.Dto.RecordResponseDto;

namespace BabyShop.Api.Controllers;

[ApiController]
[Route("api/shipping-methods")]
public class ShippingMethodsController(IShippingMethodService shippingMethodService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreatedResponseDto>> CreateShippingMethod(CreateShippingMethodRequestDto requestDto, CancellationToken cancellationToken)
        => StatusCode(StatusCodes.Status201Created, await shippingMethodService.CreateShippingMethod(requestDto, cancellationToken));

    [HttpGet]
    public async Task<ActionResult<List<ShippingMethodResponseDto>>> GetShippingMethods([FromQuery] string language, CancellationToken cancellationToken)
        => await shippingMethodService.GetShippingMethods(language, cancellationToken);
}
