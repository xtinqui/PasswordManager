using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PasswordManager
{
    public partial class MainPasswordForm : Form
    {
        private readonly MainPasswordManager mainPasswordManager = new MainPasswordManager();
        public MainPasswordForm()
        {
            InitializeComponent();
        }

        private void unlockButton_Click(object sender, EventArgs e)
        {
            if (mainPasswordManager.VerifyPassword(mainPasswordTextBox.Text))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Incorrect main password.");
                mainPasswordTextBox.Clear();
                mainPasswordTextBox.Focus();
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
