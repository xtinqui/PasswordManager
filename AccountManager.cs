using System.Collections.Generic;

namespace PasswordManager
{
    public class AccountManager
    {
        private readonly List<Account> accounts = new List<Account>();
        private readonly AccountStorage accountStorage = new AccountStorage();
        public AccountManager()
        {
            accounts = accountStorage.LoadAccounts();
        }
        public void AddAccount(Account account)
        {
            accounts.Add(account);
            accountStorage.SaveAccounts(accounts);
        }

        public List<Account> GetAccounts()
        {
            return new List<Account>(accounts);
        }

        public List<string> GetPlatforms()
        {
            List<string> platforms = new List<string>();

            foreach (Account account in accounts)
            {
                if (!platforms.Contains(account.Service))
                {
                    platforms.Add(account.Service);
                }
            }

            return platforms;
        }
        public List<Account> GetAccountsByPlatform(string platform)
        {
            List<Account> filteredAccounts = new List<Account>();

            foreach (Account account in accounts)
            {
                if (account.Service == platform)
                {
                    filteredAccounts.Add(account);
                }
            }

            return filteredAccounts;
        }

        public void DeleteAccount(Account account)
        {
            accounts.Remove(account);
            accountStorage.SaveAccounts(accounts);
        }
        public void UpdateAccount(Account originalAccount, Account updatedAccount)
        {
            originalAccount.Service = updatedAccount.Service;
            originalAccount.Username = updatedAccount.Username;
            originalAccount.Password = updatedAccount.Password;
            accountStorage.SaveAccounts(accounts);
        }
    }
}