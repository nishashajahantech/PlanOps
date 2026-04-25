using PlanOps.Domain.PlanAggregate;
using HotChocolate.Subscriptions;
using PlanOps.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace PlanOps.Application.Commands.UpdateStatus
{
    public class UpdateStepStatusHandler : IRequestHandler<UpdateStepStatusCommand>
    {
        private readonly PlanDbContext _db;
        private readonly ITopicEventSender _sender;

        public UpdateStepStatusHandler(PlanDbContext db, ITopicEventSender sender)
        {
            _db = db;
            _sender = sender;
        }

        public async Task<Unit> Handle(UpdateStepStatusCommand cmd, CancellationToken cancellationToken)
        {
            var step = await _db.PlanSteps.FindAsync(new object[] { cmd.StepId }, cancellationToken);
            if (step == null)
                throw new PlanOps.Application.Exceptions.NotFoundException($"Step with ID {cmd.StepId} does not exist.");
            step.Status = cmd.Status;
            step.ModifiedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);

            var plan = await _db.Plans.FirstOrDefaultAsync(p => p.Id == step.PlanId, cancellationToken);

            if (cmd.Status == PlanStatus.InProgress)
            {
                if (plan != null)
                {
                    var planStatus = plan.Status;

                    if(planStatus != PlanStatus.InProgress)
                    {
                        plan.Status = PlanStatus.InProgress;
                        plan.ModifiedAt = DateTime.UtcNow;
                        await _db.SaveChangesAsync(cancellationToken);
                    }
                }
            }

           
            if (plan != null)
            {
                var steps = await _db.PlanSteps
                    .Where(s => s.PlanId == plan.Id)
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
