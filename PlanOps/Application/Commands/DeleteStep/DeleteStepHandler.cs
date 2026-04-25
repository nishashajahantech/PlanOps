using HotChocolate.Subscriptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PlanOps.Infrastructure;
using PlanOps.Domain.PlanAggregate;

namespace PlanOps.Application.Commands.DeleteStep
{
    public class DeleteStepHandler : IRequestHandler<DeleteStepCommand>
    {
        private readonly PlanDbContext _db;
        private readonly ITopicEventSender _sender;

        public DeleteStepHandler(PlanDbContext db, ITopicEventSender sender)
        {
            _db = db;
            _sender = sender;
        }

        public async Task<Unit> Handle(DeleteStepCommand cmd, CancellationToken cancellationToken)
        {
            var step = await _db.PlanSteps.FindAsync(new object[] { cmd.StepId }, cancellationToken);
            if (step == null)
                throw new PlanOps.Application.Exceptions.NotFoundException($"Step with ID {cmd.StepId} does not exist.");

            var planId = step.PlanId;
            _db.PlanSteps.Remove(step);
            await _db.SaveChangesAsync(cancellationToken);

            // Fetch plan and steps for notification (project only needed fields)
            var plan = await _db.Plans.FirstOrDefaultAsync(p => p.Id == planId, cancellationToken);
            if (plan != null)
            {
                var steps = await _db.PlanSteps
                    .Where(s => s.PlanId == planId)
                    .Select(s => new PlanOps.Application.ReadModels.PlanStepReadModel
                    {
                        Id = s.Id,
                        Title = s.Title,
                        Order = s.Order,
                        Description = s.Description,
                        Status = s.Status.ToString()
                    })
                    .ToListAsync(cancellationToken);

                var readModel = new PlanOps.Application.ReadModels.PlanReadModel
                {
                    Id = plan.Id,
                    Name = plan.Name,
                    Status = plan.Status.ToString(),
                    CreatedAt = plan.CreatedAt,
                    Steps = steps
                };

                await _sender.SendAsync($"PlanUpdated_{plan.Id}", readModel, cancellationToken);
            }

            return Unit.Value;
        }
    }
}
