using System;
using System.Windows.Forms;

namespace PasswordManager
{
    public partial class AddAccountForm : Form
    {
        public Account NewAccount { get; private set; } = new Account();

        public AddAccountForm()
        {
            InitializeComponent();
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
            NewAccount.Password = passwordTextBox.Text;

            DialogResult = DialogResult.OK;
            Close();
        }

        private bool AreInputsValid()
        {
            return !string.IsNullOrWhiteSpace(serviceTextBox.Text)
                && !string.IsNullOrWhiteSpace(usernameTextBox.Text)
                && !string.IsNullOrWhiteSpace(passwordTextBox.Text);
        }
    }
}
