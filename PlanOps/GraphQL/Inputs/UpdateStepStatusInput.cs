using System.ComponentModel.DataAnnotations;
using PlanOps.Domain.PlanAggregate;

namespace PlanOps.GraphQL.Inputs
{
    public class UpdateStepStatusInput
    {
        [Required]
        public Guid StepId { get; set; }

        [Required]
        public PlanStatus Status { get; set; }
    }
}
