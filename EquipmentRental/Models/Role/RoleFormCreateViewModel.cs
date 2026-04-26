using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.Role
{
    public class RoleFormCreateViewModel
    {
        [Required(ErrorMessage = "Името на ролята е задължително")]
        public string Name { get; set; }

    }
}
