using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

using MediatR;

using Relora.Bids.Application.Models;
using Relora.Bids.Application.Queries;
using Relora.Bids.Application.Commands;
using Microsoft.AspNetCore.RateLimiting;
using Relora.Identity.Infrastructure.Claims;
using Relora.Identity.Infrastructure.Constants;

namespace Relora.Bids.API.Controllers;

[ApiController]
[Route("api/bids")]
public sealed class BidsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BidsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Route("{auctionId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<BidsByAuctionDto>>> GetBidsByAuction(Guid auctionId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetBidsByAuctionQuery(
                auctionId,
                User.Claims.TryGetUserId(),
                User.IsInRole(Roles.Admin)),
            cancellationToken);

        return Ok(result);
    }

    [HttpPost]
    [Route("place/{auctionId}")]
    [Authorize]
    [EnableRateLimiting("BidsPolicy")]
    public async Task<IActionResult> PlaceBid([FromRoute] Guid auctionId, [FromBody] PlaceBidRequest request, CancellationToken cancellationToken)
    {
        var bidderId = User.Claims.GetUserId();

        await _mediator.Send(new PlaceBidCommand(auctionId, bidderId, request.Amount, request.Currency), cancellationToken);

        return Ok();
    }
}

public sealed record PlaceBidRequest(decimal Amount, string Currency);
