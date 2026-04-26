using EquipmentRental.Constants;
using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.RentalRequest
{
    public class RentalRequestFormCreateViewModel
    {[Required(ErrorMessage = "Началната дата е задължителна")]
        public DateTime StartDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Крайната дата е задължителна")]
        public DateTime EndDate { get; set; } = DateTime.Now.AddDays(1);

        [MaxLength(ValidationConstants.RentalRequest.CommentMaxLength)]
        public string Comment { get; set; }

        // Списък за избор на техника (зарежда се от EquipmentItems)
        public List<int> SelectedEquipmentIds { get; set; } = new List<int>();
    }
}
