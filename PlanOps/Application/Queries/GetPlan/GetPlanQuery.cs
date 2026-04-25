using PlanOps.Domain.PlanAggregate;
using MediatR;
using PlanOps.Application.ReadModels;

namespace PlanOps.Application.Queries.GetPlan
{
    public record GetPlanQuery(Guid PlanId) : IRequest<PlanReadModel?>;
}
