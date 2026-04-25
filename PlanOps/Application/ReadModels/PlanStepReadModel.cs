using System;

namespace PlanOps.Application.ReadModels
{
    public class PlanStepReadModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Order { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
