using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using EquipmentRental.Constants;

namespace EquipmentRental.Data.Models
{
    public class RentalRequestItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RentalRequestId { get; set; }

        [ForeignKey("RentalRequestId")]
        public  RentalRequest RentalRequest { get; set; }

        [Required]
        public int EquipmentItemId { get; set; }

        [ForeignKey("EquipmentItemId")]
        public  EquipmentItem EquipmentItem { get; set; }

        [Required]
        [Range(ValidationConstants.RentalRequestItem.MinRequestedQuantity, ValidationConstants.RentalRequestItem.MaxRequestedQuantity)]
        public int RequestedQuantity { get; set; }
    }
}
