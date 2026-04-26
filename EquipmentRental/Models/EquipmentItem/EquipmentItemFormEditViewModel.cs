using EquipmentRental.Constants;
using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.EquipmentItem
{
    public class EquipmentItemFormEditViewModel
    {  public int Id { get; set; }

        [Required]
        [StringLength(ValidationConstants.Equipment.NameMaxLength, MinimumLength = ValidationConstants.Equipment.NameMinLength)]
        public string Name { get; set; }

        [Required]
        [MaxLength(ValidationConstants.Equipment.DescriptionMaxLength)]
        public string Description { get; set; }

        [Required]
        [Range(ValidationConstants.Equipment.MinQuantity, ValidationConstants.Equipment.MaxQuantity)]
        public int Quantity { get; set; }

        public string ImageUrl { get; set; }

        [Required]
        [MaxLength(ValidationConstants.Equipment.ConditionMaxLength)]
        public string Condition { get; set; }
    }
}
