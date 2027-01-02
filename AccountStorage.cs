using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace PasswordManager
{
    internal class AccountStorage
    {
        private const string FilePath = "accounts.xml";
        private readonly PasswordEncryption passwordEncryption = new PasswordEncryption();

        public void SaveAccounts(List<Account> accounts)
        {
            // Šifrujeme kopie účtů, aby původní hesla v paměti zůstala nezměněná
            List<Account> encryptedAccounts = new List<Account>();

            foreach (Account account in accounts)
            {
                Account encryptedAccount = new Account();

                encryptedAccount.Service = account.Service;
                encryptedAccount.Username = account.Username;
                encryptedAccount.Password =
                    passwordEncryption.Encrypt(account.Password);

                encryptedAccounts.Add(encryptedAccount);
            }

            XmlSerializer serializer = new XmlSerializer(typeof(List<Account>));

            //Ošetření
            try
            {
                using (StreamWriter writer = new StreamWriter(FilePath))
                {
                    serializer.Serialize(writer, encryptedAccounts);
                }
            }
            catch (IOException ex)
            {
                throw new IOException("Unable to save accounts.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new IOException("Access to the file was denied.", ex);
            }
        }
        public List<Account> LoadAccounts()
        {
            // Při prvním spuštění soubor nemusí existovat
            if (!File.Exists(FilePath))
            {
                return new List<Account>();
            }

            XmlSerializer serializer = new XmlSerializer(typeof(List<Account>));

            using (StreamReader reader = new StreamReader(FilePath))
            {
                List<Account> loadedAccounts =
                    (List<Account>)serializer.Deserialize(reader)!;

                // Obnoví se podoba hesel
                foreach (Account account in loadedAccounts)
                {
                    account.Password = passwordEncryption.Decrypt(account.Password);
                }

                return loadedAccounts;
            }
        }
    }
}