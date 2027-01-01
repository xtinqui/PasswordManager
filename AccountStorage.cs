using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace PasswordManager
{
    internal class AccountStorage
    {
        private const string FilePath = "accounts.xml";

        public void SaveAccounts(List<Account> accounts)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Account>));

            using (StreamWriter writer = new StreamWriter(FilePath))
            {
                serializer.Serialize(writer, accounts);
            }
        }
        public List<Account> LoadAccounts()
        {
            if (!File.Exists(FilePath))
            {
                return new List<Account>();
            }

            XmlSerializer serializer = new XmlSerializer(typeof(List<Account>));

            using (StreamReader reader = new StreamReader(FilePath))
            {
                return (List<Account>)serializer.Deserialize(reader)!;
            }
        }
    }
}