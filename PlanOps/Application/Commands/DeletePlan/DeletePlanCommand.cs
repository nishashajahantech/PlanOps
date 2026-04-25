using MediatR;

namespace PlanOps.Application.Commands.DeletePlan
{
    public record DeletePlanCommand(System.Guid PlanId) : IRequest;
}
