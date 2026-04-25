using PlanOps.Domain.PlanAggregate;
using HotChocolate.Subscriptions;
using PlanOps.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MediatR;
using PlanOps.Application.Exceptions;

namespace PlanOps.Application.Commands.AddStep
{
    public class AddStepHandler : IRequestHandler<AddStepCommand, PlanStep>
    {
        private readonly PlanDbContext _db;
        private readonly ITopicEventSender _sender;

        public AddStepHandler(PlanDbContext db, ITopicEventSender sender)
        {
            _db = db;
            _sender = sender;
        }

        public async Task<PlanStep> Handle(AddStepCommand cmd, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var planEntity = await _db.Plans.FindAsync(new object[] { cmd.PlanId }, cancellationToken);
            if (planEntity == null)
                throw new NotFoundException($"Plan with ID {cmd.PlanId} does not exist.");

            var step = new PlanStep { Id = Guid.NewGuid(), PlanId = cmd.PlanId, Title = cmd.Title, Description = cmd.Description, Order = cmd.Order, ModifiedAt = now };
            await _db.PlanSteps.AddAsync(step, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);

            // update plan modified timestamp
            planEntity.ModifiedAt = now;
            await _db.SaveChangesAsync(cancellationToken);

            var plan = await _db.Plans.FirstOrDefaultAsync(p => p.Id == cmd.PlanId, cancellationToken);
            if (plan != null)
            {
                var steps = await _db.PlanSteps
                    .Where(s => s.PlanId == cmd.PlanId)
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
            return step;
        }
    }
}
