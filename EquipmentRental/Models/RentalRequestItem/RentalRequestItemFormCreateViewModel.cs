using EquipmentRental.Constants;
using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.RentalRequestItem
{
    public class RentalRequestItemFormCreateViewModel
    {[Required]
        public int RentalRequestId { get; set; }

        [Required]
        public int EquipmentItemId { get; set; }

        [Required]
        [Range(ValidationConstants.RentalRequestItem.MinRequestedQuantity, ValidationConstants.RentalRequestItem.MaxRequestedQuantity)]
        public int RequestedQuantity { get; set; }
    }
}
