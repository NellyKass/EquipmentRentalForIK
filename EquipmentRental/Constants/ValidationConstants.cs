namespace EquipmentRental.Constants
{
    public class ValidationConstants
    {
        public static class User
        {
            public const int FirstNameMaxLength = 50;
            public const int LastNameMaxLength = 50;

            public const int UserNameMinLength = 3;
            public const int UserNameMaxLength = 50;

            public const int PasswordMinLength = 6;
        }

        public static class Equipment
        {
            public const int NameMinLength = 2;
            public const int NameMaxLength = 64;

            public const int DescriptionMaxLength = 255;

            public const int MinQuantity = 0;
            public const int MaxQuantity = 10000;

            public const int ConditionMaxLength = 50;
        }

        public static class RentalRequest
        {
            public const int CommentMaxLength = 500;

            public const string StatusPending = "В изчакване";
            public const string StatusApproved = "Одобрена";
            public const string StatusRejected = "Отказана";
        }

        public static class RentalRequestItem
        {
            public const int MinRequestedQuantity = 1;
            public const int MaxRequestedQuantity = 1000;
        }
    }
}
