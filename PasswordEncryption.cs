using System;
using System.Collections.Generic;
using System.Text;

namespace PasswordManager
{
    internal class PasswordEncryption
    {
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