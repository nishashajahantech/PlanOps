using System.ComponentModel.DataAnnotations;

namespace PlanOps.GraphQL.Inputs
{
    public class DeleteStepInput
    {
        [Required]
        public System.Guid StepId { get; set; }
    }
}
