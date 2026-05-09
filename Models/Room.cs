using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TrainingCenter.Models
{
    public class Room : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "BuildingCode is required.")]
        public string BuildingCode { get; set; } = string.Empty;

        public int Floor { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than 0.")]
        public int Capacity { get; set; }

        public bool HasProjector { get; set; }

        public bool IsActive { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            yield break;
        }
    }
}
