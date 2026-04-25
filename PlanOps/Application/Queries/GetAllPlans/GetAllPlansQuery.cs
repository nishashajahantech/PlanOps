using MediatR;
using PlanOps.Domain.PlanAggregate;
using PlanOps.Application.ReadModels;

namespace PlanOps.Application.Queries.GetAllPlans
{
    public record GetAllPlansQuery() : IRequest<IEnumerable<PlanReadModel>>;
}
