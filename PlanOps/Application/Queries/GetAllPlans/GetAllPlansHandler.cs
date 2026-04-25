using PlanOps.Infrastructure;
using PlanOps.Domain.PlanAggregate;
using Microsoft.EntityFrameworkCore;
using MediatR;
using PlanOps.Application.ReadModels;

namespace PlanOps.Application.Queries.GetAllPlans
{
    public class GetAllPlansHandler : IRequestHandler<GetAllPlansQuery, IEnumerable<PlanReadModel>>
    {
        private readonly PlanDbContext _db;

        public GetAllPlansHandler(PlanDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<PlanReadModel>> Handle(GetAllPlansQuery query, CancellationToken cancellationToken)
        {
            var plans = await _db.Plans.Include(p => p.Steps)
                .OrderBy(p => p.Name)
                .ToListAsync(cancellationToken);
            return plans.Select(plan => new PlanReadModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Status = plan.Status.ToString(),
                CreatedAt = plan.CreatedAt,
                Steps = plan.Steps
                    .OrderBy(s => s.Order)
                    .ThenBy(s => s.Title)
                    .Select(s => new PlanStepReadModel
                    {
                        Id = s.Id,
                        Title = s.Title,
                        Order = s.Order,
                        Description = s.Description,
                        Status = s.Status.ToString()
                    }).ToList()
            });
        }
    }
}
