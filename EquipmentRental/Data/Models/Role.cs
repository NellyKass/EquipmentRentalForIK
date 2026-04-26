using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Data.Models
{
    public class Role
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } // "Admin" или "User"
        public  ICollection<User> Users { get; set; }
    }
}
