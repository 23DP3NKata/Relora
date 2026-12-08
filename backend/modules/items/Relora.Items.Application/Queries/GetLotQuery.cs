using Relora.Items.Application.Models;
using MediatR;

namespace Relora.Items.Application.Queries;

public record GetLotQuery(
    Guid lotId,
    Guid? ViewerUserId = null,
    bool ViewerIsAdmin = false) : IRequest<LotDto>;
