namespace OnlineDemo_PL.Security
{
    public static class AuthRoles
    {
        /// <summary>Role claim issued to accounts created through the owner sign-up flow.</summary>
        public const string Owner = "Owner";

        /// <summary>Role claim issued only to Platform Admin accounts.</summary>
        public const string Admin = "Admin";
    }
}
