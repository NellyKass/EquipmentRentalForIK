using EquipmentRental.Constants;
using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Data.Models
{
    public class EquipmentItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(ValidationConstants.Equipment.NameMaxLength)]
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
        public virtual ICollection<RentalRequestItem> RentalRequestItems { get; set; } = new List<RentalRequestItem>();
    }
}
