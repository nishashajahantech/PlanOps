using System;
using System.Collections.Generic;

namespace PlanOps.Domain.PlanAggregate
{
    public class Plan
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public PlanStatus Status { get; set; } = PlanStatus.Draft;
        public List<PlanStep> Steps { get; set; } = new();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;
    }
}
