using System;
using System.Windows.Forms;
using System.Collections.Generic;

namespace PasswordManager
{
    public partial class MainForm : Form
    {
        private readonly AccountManager accountManager = new AccountManager();
        // Magické konstanty
        private const string HiddenPassword = "********";
        private const int PasswordColumnIndex = 2;
        private const int PlatformButtonSpacing = 10;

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
                    // Ošetření
                    try
                    {
                        accountManager.AddAccount(addAccountForm.NewAccount);
                        RefreshAccountsTable();
                        RefreshPlatforms();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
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
                    HiddenPassword
                );
                // Tag uchovává odkaz na účet pro pozdější úpravu nebo smazání
                accountsDataGridView.Rows[rowIndex].Tag = account;
            }
        }
        private void HidePasswords()
        {
            foreach (DataGridViewRow row in accountsDataGridView.Rows)
            {
                row.Cells[PasswordColumnIndex].Value = HiddenPassword;
            }
        }
        // Vytvoří tlačítka podle uložených platforem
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
                platformButton.Margin = new Padding(0, 0, 0, PlatformButtonSpacing);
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
                try
                {
                    accountManager.DeleteAccount(selectedAccount);
                    RefreshAccountsTable();
                    RefreshPlatforms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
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
                    // Ošetření
                    try
                    {
                        accountManager.UpdateAccount(selectedAccount, editAccountForm.NewAccount);
                        RefreshPlatforms();
                        RefreshAccountsTable();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void allAccountsButton_Click(object sender, EventArgs e)
        {
            RefreshAccountsTable();
        }

        private void showPasswordButton_Click(object sender, EventArgs e)
        {
            Account? selectedAccount = GetSelectedAccount();

            if (selectedAccount == null)
            {
                MessageBox.Show("Please select an account.");
                return;
            }

            using (MainPasswordForm mainPasswordForm = new MainPasswordForm())
            {
                // Heslo zobrazeno po ověření hlavního hesla
                if (mainPasswordForm.ShowDialog(this) == DialogResult.OK)
                {
                    accountsDataGridView.SelectedRows[0].Cells[PasswordColumnIndex].Value =
                        selectedAccount.Password;
                }
            }
        }

        private void accountsDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            // Při vybrání jiného účtu se heslo skryje
            HidePasswords();
        }
    }
}