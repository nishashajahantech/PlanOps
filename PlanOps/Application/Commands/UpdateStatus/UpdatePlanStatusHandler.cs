using PlanOps.Domain.PlanAggregate;
using HotChocolate.Subscriptions;
using PlanOps.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MediatR;
using PlanOps.Application.Exceptions;

namespace PlanOps.Application.Commands.UpdateStatus
{
    public class UpdatePlanStatusHandler : IRequestHandler<UpdatePlanStatusCommand, bool>
    {
        private readonly PlanDbContext _db;
        private readonly ITopicEventSender _sender;

        public UpdatePlanStatusHandler(PlanDbContext db, ITopicEventSender sender)
        {
            _db = db;
            _sender = sender;
        }

        public async Task<bool> Handle(UpdatePlanStatusCommand cmd, CancellationToken cancellationToken)
        {
            var plan = await _db.Plans.Include(p => p.Steps).FirstOrDefaultAsync(p => p.Id == cmd.PlanId, cancellationToken);
            if (plan == null)
                throw new PlanOps.Application.Exceptions.NotFoundException($"Plan with ID {cmd.PlanId} does not exist.");

            // If marking as Done, ensure all steps are Done or Cancelled
            if (cmd.Status == PlanStatus.Done)
            {
                var invalidStep = plan.Steps.FirstOrDefault(s => s.Status != PlanStatus.Done && s.Status != PlanStatus.Cancelled);
                if (invalidStep != null)
                {
                    throw new ValidationException("All steps must be marked as Done or Cancelled before completing the plan.");
                }
            }

            plan.Status = cmd.Status;
            plan.ModifiedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);
            var updated = await _db.Plans.FirstOrDefaultAsync(p => p.Id == cmd.PlanId, cancellationToken);
            if (updated != null)
            {
                var steps = await _db.PlanSteps
                    .Where(s => s.PlanId == updated.Id)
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
                    Id = updated.Id,
                    Name = updated.Name,
                    Status = updated.Status.ToString(),
                    CreatedAt = updated.CreatedAt,
                    Steps = steps
                };

                await _sender.SendAsync($"PlanUpdated_{updated.Id}", readModel, cancellationToken);
            }
            return true;
        }
    }
}
