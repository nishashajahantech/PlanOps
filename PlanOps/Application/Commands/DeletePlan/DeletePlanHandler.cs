using HotChocolate.Subscriptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PlanOps.Infrastructure;
using PlanOps.Domain.PlanAggregate;

namespace PlanOps.Application.Commands.DeletePlan
{
    public class DeletePlanHandler : IRequestHandler<DeletePlanCommand>
    {
        private readonly PlanDbContext _db;
        private readonly ITopicEventSender _sender;

        public DeletePlanHandler(PlanDbContext db, ITopicEventSender sender)
        {
            _db = db;
            _sender = sender;
        }

        public async Task<Unit> Handle(DeletePlanCommand cmd, CancellationToken cancellationToken)
        {
            var plan = await _db.Plans.FirstOrDefaultAsync(p => p.Id == cmd.PlanId, cancellationToken);
            if (plan == null)
                throw new PlanOps.Application.Exceptions.NotFoundException($"Plan with ID {cmd.PlanId} does not exist.");

            // Cascade delete is configured in EF Core model, so removing the plan will delete steps
            _db.Plans.Remove(plan);
            await _db.SaveChangesAsync(cancellationToken);

            // After deletion, steps will be empty
            var readModel = new PlanOps.Application.ReadModels.PlanReadModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Status = plan.Status.ToString(),
                CreatedAt = plan.CreatedAt,
                Steps = new List<PlanOps.Application.ReadModels.PlanStepReadModel>()
            };

            await _sender.SendAsync($"PlanUpdated_{plan.Id}", readModel, cancellationToken);

            return Unit.Value;
        }
    }
}
