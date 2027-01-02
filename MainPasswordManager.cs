namespace PasswordManager
{
    internal class MainPasswordManager
    {
        // Pevně nasatavené hlavní heslo - špatné zabezpečení
        private const string MainPassword = "1234";

        public bool VerifyPassword(string password)
        {
            return password == MainPassword;
        }
    }
}

