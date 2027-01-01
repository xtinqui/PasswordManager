using System;
using System.Collections.Generic;
using System.Text;

namespace PasswordManager
{
    internal class MainPasswordManager
    {
        private const string MainPassword = "1234";

        public bool VerifyPassword(string password)
        {
            return password == MainPassword;
        }
    }
}
