namespace EquipmentRental.Models.User
{
 
        public class UserFormIndexViewModel
        {
            // Използваме пълния път до Data модела, за да няма объркване
            public IEnumerable<EquipmentRental.Data.Models.User> Users { get; set; } = new List<EquipmentRental.Data.Models.User>();
        }
    }


