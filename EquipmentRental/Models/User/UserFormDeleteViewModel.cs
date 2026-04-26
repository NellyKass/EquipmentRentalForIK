namespace EquipmentRental.Models.User
{
    public class UserFormDeleteViewModel
    {

        public int Id { get; set; }
        public string UserName { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
