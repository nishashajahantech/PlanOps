using System;
using MediatR;
using PlanOps.Domain.PlanAggregate;

namespace PlanOps.Application.Commands.AddStep
{
    public record AddStepCommand(Guid PlanId, string Title, string? Description, int Order) : IRequest<PlanStep>;
}
