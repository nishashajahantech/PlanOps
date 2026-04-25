using System.ComponentModel.DataAnnotations;

namespace PlanOps.GraphQL.Inputs
{
    public class DeletePlanInput
    {
        [Required]
        public System.Guid PlanId { get; set; }
    }
}
