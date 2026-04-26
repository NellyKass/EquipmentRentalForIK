using EquipmentRental.Constants;
using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.User
{
    public class UserFormCreateViewModel
    {[Required(ErrorMessage = "Потребителското име е задължително")]
        [StringLength(ValidationConstants.User.UserNameMaxLength, MinimumLength = ValidationConstants.User.UserNameMinLength)]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Имейлът е задължителен")]
        [EmailAddress(ErrorMessage = "Невалиден имейл формат")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Паролата е задължителна")]
        [MinLength(ValidationConstants.User.PasswordMinLength)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Името е задължително")]
        [MaxLength(ValidationConstants.User.FirstNameMaxLength)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Фамилията е задължителна")]
        [MaxLength(ValidationConstants.User.LastNameMaxLength)]
        public string LastName { get; set; }

        [Required]
        public int RoleId { get; set; }
    }
}
