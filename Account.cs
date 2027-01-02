namespace PasswordManager
{
    // Datový model uloženého účtu
    public class Account
    {
        public string Service { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}