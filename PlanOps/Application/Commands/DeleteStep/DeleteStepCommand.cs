using MediatR;

namespace PlanOps.Application.Commands.DeleteStep
{
    public record DeleteStepCommand(System.Guid StepId) : IRequest;
}
