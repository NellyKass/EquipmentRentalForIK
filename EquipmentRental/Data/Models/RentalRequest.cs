using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using EquipmentRental.Constants;

namespace EquipmentRental.Data.Models
{
    public class RentalRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [MaxLength(ValidationConstants.RentalRequest.CommentMaxLength)]
        public string Comment { get; set; }

        [Required]
        public string Status { get; set; } = ValidationConstants.RentalRequest.StatusPending;

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public  User User { get; set; }

        public  ICollection<RentalRequestItem> RentalRequestItems { get; set; } = new List<RentalRequestItem>();
    }
}
