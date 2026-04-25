using PlanOps.Domain.PlanAggregate;
using MediatR;

namespace PlanOps.Application.Commands.UpdateStatus
{
    public record UpdateStepStatusCommand(Guid StepId, PlanStatus Status) : IRequest;
}
