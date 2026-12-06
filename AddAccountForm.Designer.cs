namespace PasswordManager
{
    partial class AddAccountForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            serviceLabel = new Label();
            usernameLabel = new Label();
            passwordLabel = new Label();
            serviceTextBox = new TextBox();
            usernameTextBox = new TextBox();
            passwordTextBox = new TextBox();
            saveAccountButton = new Button();
            SuspendLayout();
            // 
            // serviceLabel
            // 
            serviceLabel.AutoSize = true;
            serviceLabel.Location = new Point(174, 86);
            serviceLabel.Name = "serviceLabel";
            serviceLabel.Size = new Size(90, 32);
            serviceLabel.TabIndex = 0;
            serviceLabel.Text = "Service";
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.Location = new Point(174, 231);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(121, 32);
            usernameLabel.TabIndex = 1;
            usernameLabel.Text = "Username";
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Location = new Point(174, 376);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(111, 32);
            passwordLabel.TabIndex = 2;
            passwordLabel.Text = "Password";
            // 
            // serviceTextBox
            // 
            serviceTextBox.Location = new Point(174, 155);
            serviceTextBox.Name = "serviceTextBox";
            serviceTextBox.Size = new Size(408, 39);
            serviceTextBox.TabIndex = 3;
            // 
            // usernameTextBox
            // 
            usernameTextBox.Location = new Point(174, 300);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.Size = new Size(408, 39);
            usernameTextBox.TabIndex = 4;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(174, 445);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(408, 39);
            passwordTextBox.TabIndex = 5;
            passwordTextBox.UseSystemPasswordChar = true;
            // 
            // saveAccountButton
            // 
            saveAccountButton.Cursor = Cursors.Hand;
            saveAccountButton.Location = new Point(246, 561);
            saveAccountButton.Name = "saveAccountButton";
            saveAccountButton.Size = new Size(259, 77);
            saveAccountButton.TabIndex = 6;
            saveAccountButton.Text = "Save Account";
            saveAccountButton.UseVisualStyleBackColor = true;
            saveAccountButton.Click += saveAccountButton_Click;
            // 
            // AddAccountForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(777, 795);
            Controls.Add(saveAccountButton);
            Controls.Add(passwordTextBox);
            Controls.Add(usernameTextBox);
            Controls.Add(serviceTextBox);
            Controls.Add(passwordLabel);
            Controls.Add(usernameLabel);
            Controls.Add(serviceLabel);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddAccountForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Account";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label serviceLabel;
        private Label usernameLabel;
        private Label passwordLabel;
        private TextBox serviceTextBox;
        private TextBox usernameTextBox;
        private TextBox passwordTextBox;
        private Button saveAccountButton;
    }
}