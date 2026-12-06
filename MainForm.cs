using System;
using System.Windows.Forms;

namespace PasswordManager
{
    public partial class MainForm : Form
    {
        private readonly AccountManager accountManager = new AccountManager();

        public MainForm()
        {
            InitializeComponent();
        }

        private void addAccountButton_Click(object sender, EventArgs e)
        {
            using (AddAccountForm addAccountForm = new AddAccountForm())
            {
                if (addAccountForm.ShowDialog(this) == DialogResult.OK)
                {
                    accountManager.AddAccount(addAccountForm.NewAccount);
                    RefreshAccountsTable();
                }
            }
        }
        private void RefreshAccountsTable()
        {
            accountsDataGridView.Rows.Clear();

            foreach (Account account in accountManager.GetAccounts())
            {
                int rowIndex = accountsDataGridView.Rows.Add(
                    account.Service,
                    account.Username,
                    "********"
                );
                accountsDataGridView.Rows[rowIndex].Tag = account;
            }
        }
    }
}