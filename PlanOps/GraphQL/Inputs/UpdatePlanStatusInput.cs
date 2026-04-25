using System.ComponentModel.DataAnnotations;
using PlanOps.Domain.PlanAggregate;

namespace PlanOps.GraphQL.Inputs
{
    public class UpdatePlanStatusInput
    {
        [Required]
        public Guid PlanId { get; set; }

        [Required]
        public PlanStatus Status { get; set; }
    }
}
