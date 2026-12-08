using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;

using Microsoft.AspNetCore.Mvc;
using Relora.Auctions.Application.Commands;
using Relora.Identity.Infrastructure.Claims;
using Relora.Identity.Infrastructure.Constants;
using Relora.Shared.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Relora.Auctions.API.Controllers;

[ApiController]
[Route("api/auction")]
public sealed class EngineController : ControllerBase
{
    private readonly IMediator _mediator;

    public EngineController (IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Route("start/{auctionId}")]
    [Authorize]
    public async Task<IActionResult> StartAuction(Guid auctionId, AuctionDurationOption duration)
    {
        await _mediator.Send(
            new StartAuctionCommand(
                auctionId,
                duration,
                User.Claims.GetUserId(),
                User.IsInRole(Roles.Admin)));

        return Ok();
    }

    [HttpPost]
    [Route("stop/{auctionId}")]
    [Authorize]
    public async Task<IActionResult> StopAuction(Guid auctionId)
    {
        await _mediator.Send(
            new StopAuctionCommand(
                auctionId,
                User.Claims.GetUserId(),
                User.IsInRole(Roles.Admin)));

        return Ok();
    }
}
