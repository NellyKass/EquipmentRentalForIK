using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using EquipmentRental.Constants;

namespace EquipmentRental.Data.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(ValidationConstants.User.UserNameMaxLength, MinimumLength = ValidationConstants.User.UserNameMinLength)]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        [Required]
        public string Password { get; set; }

        [Required]
        [MaxLength(ValidationConstants.User.FirstNameMaxLength)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(ValidationConstants.User.LastNameMaxLength)]
        public string LastName { get; set; }

        [Required]
        public int RoleId { get; set; }

        [ForeignKey("RoleId")]
        public  Role Role { get; set; }
        public  ICollection<RentalRequest> RentalRequests { get; set; } = new List<RentalRequest>();
    }
}
