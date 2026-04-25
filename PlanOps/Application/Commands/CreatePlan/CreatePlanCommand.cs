using System;
using MediatR;
using PlanOps.Domain.PlanAggregate;

namespace PlanOps.Application.Commands.CreatePlan
{
    public record CreatePlanCommand(string Name) : IRequest<Plan>;
}
