using System.Collections.Generic;

namespace PasswordManager
{
    public class AccountManager
    {
        private readonly List<Account> accounts = new List<Account>();

        public void AddAccount(Account account)
        {
            accounts.Add(account);
        }

        public List<Account> GetAccounts()
        {
            return new List<Account>(accounts);
        }

        public void DeleteAccount(Account account)
        {
            accounts.Remove(account);
        }
        public void UpdateAccount(Account originalAccount, Account updatedAccount)
        {
            originalAccount.Service = updatedAccount.Service;
            originalAccount.Username = updatedAccount.Username;
            originalAccount.Password = updatedAccount.Password;
        }
    }
}