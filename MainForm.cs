using System;
using System.Windows.Forms;
using System.Collections.Generic;

namespace PasswordManager
{
    public partial class MainForm : Form
    {
        private readonly AccountManager accountManager = new AccountManager();

        public MainForm()
        {
            InitializeComponent();
            RefreshAccountsTable();
            RefreshPlatforms();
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
            DisplayAccounts(accountManager.GetAccounts());
        }

        private void DisplayAccounts(List<Account> accountsToDisplay)
        {
            accountsDataGridView.Rows.Clear();

            foreach (Account account in accountsToDisplay)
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
                platformButton.Click += PlatformButton_Click;

                platformsFlowLayoutPanel.Controls.Add(platformButton);
            }
        }
        private void PlatformButton_Click(object sender, EventArgs e)
        {
            if (sender is Button clickedButton)
            {
                string platform = clickedButton.Text;

                DisplayAccounts(accountManager.GetAccountsByPlatform(platform));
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

        private void allAccountsButton_Click(object sender, EventArgs e)
        {
            RefreshAccountsTable();
        }
    }
}