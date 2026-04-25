using PlanOps.Domain.PlanAggregate;
using MediatR;

namespace PlanOps.Application.Commands.UpdateStatus
{
    // Return boolean indicating whether the status update succeeded.
    public record UpdatePlanStatusCommand(Guid PlanId, PlanStatus Status) : IRequest<bool>;
}
