using System.ComponentModel.DataAnnotations;

namespace PlanOps.GraphQL.Inputs
{
    public class AddStepInput
    {
        [Required]
        public Guid PlanId { get; set; }

        [Required]
        [MinLength(1)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(0, int.MaxValue)]
        public int Order { get; set; }
    }
}
