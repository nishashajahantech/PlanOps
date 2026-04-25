using PlanOps.Domain.PlanAggregate;
using PlanOps.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MediatR;
using PlanOps.Application.ReadModels;

namespace PlanOps.Application.Queries.GetPlan
{
    public class GetPlanHandler : IRequestHandler<GetPlanQuery, PlanReadModel?>
    {
        private readonly PlanDbContext _db;

        public GetPlanHandler(PlanDbContext db)
        {
            _db = db;
        }

        public async Task<PlanReadModel?> Handle(GetPlanQuery query, CancellationToken cancellationToken)
        {
            var plan = await _db.Plans.Include(p => p.Steps).FirstOrDefaultAsync(p => p.Id == query.PlanId, cancellationToken);
            if (plan == null) return null;

            return new PlanReadModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Status = plan.Status.ToString(),
                CreatedAt = plan.CreatedAt,
                Steps = plan.Steps.Select(s => new PlanStepReadModel
                {
                    Id = s.Id,
                    Title = s.Title,
                    Order = s.Order,
                    Description = s.Description,
                    Status = s.Status.ToString()
                }).ToList()
            };
        }
    }
}
