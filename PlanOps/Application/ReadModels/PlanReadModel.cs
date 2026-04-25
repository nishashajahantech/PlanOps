using System;
using System.Collections.Generic;

namespace PlanOps.Application.ReadModels
{
    public class PlanReadModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<PlanStepReadModel> Steps { get; set; } = new();
    }
}
