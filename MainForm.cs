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
                    RefreshPlatforms();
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
        private void RefreshPlatforms()
        {
            platformsFlowLayoutPanel.Controls.Clear();

            foreach (string platform in accountManager.GetPlatforms())
            {
                Button platformButton = new Button();

                platformButton.Text = platform;
                platformButton.Size = allAccountsButton.Size;
                platformButton.Font = allAccountsButton.Font;
                platformButton.Cursor = allAccountsButton.Cursor;
                platformButton.UseVisualStyleBackColor = true;
                platformButton.Margin = new Padding(0, 0, 0, 10);

                platformsFlowLayoutPanel.Controls.Add(platformButton);
            }
        }
        private Account? GetSelectedAccount()
        {
            if (accountsDataGridView.SelectedRows.Count == 0)
            {
                return null;
            }

            return accountsDataGridView.SelectedRows[0].Tag as Account;
        }
        private void deleteAccountButton_Click(object sender, EventArgs e)
        {
            Account? selectedAccount = GetSelectedAccount();

            if (selectedAccount == null)
            {
                MessageBox.Show("Please select an account.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this account?",
                "Confirm deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                accountManager.DeleteAccount(selectedAccount);
                RefreshAccountsTable();
                RefreshPlatforms();
            }
        }
        private void editAccountButton_Click(object sender, EventArgs e)
        {
            Account? selectedAccount = GetSelectedAccount();

            if (selectedAccount == null)
            {
                MessageBox.Show("Please select an account.");
                return;
            }

            using (AddAccountForm editAccountForm = new AddAccountForm(selectedAccount))
            {
                if (editAccountForm.ShowDialog(this) == DialogResult.OK)
                {
                    accountManager.UpdateAccount(selectedAccount, editAccountForm.NewAccount);
                    RefreshPlatforms();
                    RefreshAccountsTable();
                }
            }
        }
    }
}