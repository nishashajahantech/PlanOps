using System;

namespace PlanOps.Domain.PlanAggregate
{
    public class PlanStep
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Order { get; set; }
        public string? Description { get; set; }
        public Guid PlanId { get; set; }
        public PlanStatus Status { get; set; } = PlanStatus.Todo;
        public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;
    }
}
