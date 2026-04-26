using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models.Role
{
    public class RoleFormEditViewModel
    {
            public int Id { get; set; }

        [Required(ErrorMessage = "Името на ролята е задължително")]
        public string Name { get; set; }
    }
}
