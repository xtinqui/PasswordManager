using System;
using System.Windows.Forms;

namespace PasswordManager
{
    public partial class AddAccountForm : Form
    {
        public Account NewAccount { get; private set; } = new Account();
        private readonly bool isEditMode = false;

        public AddAccountForm()
        {
            InitializeComponent();
        }

        // Předvyplní se údaje při úpravě existujícího účtu
        public AddAccountForm(Account account) : this()
        {
            isEditMode = true;
            Text = "Edit Account";
            saveAccountButton.Text = "Save Changes";
            passwordLabel.Text = "New Password (optional)";

            serviceTextBox.Text = account.Service;
            usernameTextBox.Text = account.Username;
            NewAccount.Password = account.Password;
        }

        private void saveAccountButton_Click(object sender, EventArgs e)
        {
            if (!AreInputsValid())
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            NewAccount.Service = serviceTextBox.Text.Trim();
            NewAccount.Username = usernameTextBox.Text.Trim();
            // Prázdné pole ponechá půchodní heslo
            if (!string.IsNullOrEmpty(passwordTextBox.Text))
            {
                NewAccount.Password = passwordTextBox.Text;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        // Heslo je povinné při přidávání účtu a nepovinné při úpravě
        private bool AreInputsValid()
        {
            return !string.IsNullOrWhiteSpace(serviceTextBox.Text)
                && !string.IsNullOrWhiteSpace(usernameTextBox.Text)
                && (isEditMode || !string.IsNullOrWhiteSpace(passwordTextBox.Text));
        }
    }
}
