namespace PasswordManager
{
    internal class PasswordEncryption
    {
        // Caserova šifra - nevhodná pro skutečné zabezpečení
        private const int Shift = 3;

        public string Encrypt(string text)
        {
            string result = string.Empty;

            foreach (char c in text)
            {
                result += (char)(c + Shift);
            }

            return result;
        }

        public string Decrypt(string text)
        {
            string result = string.Empty;

            foreach (char c in text)
            {
                result += (char)(c - Shift);
            }

            return result;
        }
    }
}