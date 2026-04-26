using EquipmentRental.Constants;
using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.User
{
    public class UserFormEditViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(ValidationConstants.User.UserNameMaxLength, MinimumLength = ValidationConstants.User.UserNameMinLength)]
        public string UserName { get; set; }

        [Required]
        [MaxLength(ValidationConstants.User.FirstNameMaxLength)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(ValidationConstants.User.LastNameMaxLength)]
        public string LastName { get; set; }

        [Required]
        public int RoleId { get; set; }
    }
}
