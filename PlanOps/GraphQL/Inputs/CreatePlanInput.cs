using System.ComponentModel.DataAnnotations;

namespace PlanOps.GraphQL.Inputs
{
    public class CreatePlanInput
    {
        [Required]
        [MinLength(1)]
        public string Name { get; set; } = string.Empty;
    }
}
