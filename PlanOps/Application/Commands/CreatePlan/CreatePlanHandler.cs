using PlanOps.Domain.PlanAggregate;
using HotChocolate.Subscriptions;
using PlanOps.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace PlanOps.Application.Commands.CreatePlan
{
    public class CreatePlanHandler : IRequestHandler<CreatePlanCommand, Plan>
    {
        private readonly PlanDbContext _db;
        private readonly ITopicEventSender _sender;

        public CreatePlanHandler(PlanDbContext db, ITopicEventSender sender)
        {
            _db = db;
            _sender = sender;
        }

        public async Task<Plan> Handle(CreatePlanCommand cmd, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var plan = new Plan { Id = Guid.NewGuid(), Name = cmd.Name, CreatedAt = now, ModifiedAt = now };
            await _db.Plans.AddAsync(plan, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);

            var readModel = new PlanOps.Application.ReadModels.PlanReadModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Status = plan.Status.ToString(),
                CreatedAt = plan.CreatedAt,
                Steps = new List<PlanOps.Application.ReadModels.PlanStepReadModel>()
            };

            await _sender.SendAsync($"PlanUpdated_{plan.Id}", readModel, cancellationToken);
            return plan;
        }
    }
}
