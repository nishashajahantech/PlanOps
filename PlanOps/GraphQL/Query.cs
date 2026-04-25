using MediatR;
using PlanOps.Application.Queries.GetPlan;
using PlanOps.Application.Queries.GetAllPlans;
using PlanOps.Application.ReadModels;

namespace PlanOps.GraphQL
{
    public class Query
    {
        private readonly IMediator _mediator;

        public Query(IMediator mediator)
        {
            _mediator = mediator;
        }

        public Task<PlanReadModel?> GetPlanAsync(Guid id, CancellationToken cancellationToken)
        {
            var q = new GetPlanQuery(id);
            return _mediator.Send(q, cancellationToken);
        }

        public Task<IEnumerable<PlanReadModel>> GetAllPlansAsync(CancellationToken cancellationToken)
        {
            var q = new GetAllPlansQuery();
            return _mediator.Send(q, cancellationToken);
        }
    }
}
