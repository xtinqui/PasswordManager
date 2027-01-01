namespace PasswordManager
{
    partial class MainPasswordForm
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
            mainPasswordLabel = new Label();
            mainPasswordTextBox = new TextBox();
            unlockButton = new Button();
            cancelButton = new Button();
            SuspendLayout();
            // 
            // mainPasswordLabel
            // 
            mainPasswordLabel.AutoSize = true;
            mainPasswordLabel.Location = new Point(162, 45);
            mainPasswordLabel.Name = "mainPasswordLabel";
            mainPasswordLabel.Size = new Size(240, 32);
            mainPasswordLabel.TabIndex = 0;
            mainPasswordLabel.Text = "Enter main password:";
            // 
            // mainPasswordTextBox
            // 
            mainPasswordTextBox.Location = new Point(91, 116);
            mainPasswordTextBox.Name = "mainPasswordTextBox";
            mainPasswordTextBox.Size = new Size(382, 39);
            mainPasswordTextBox.TabIndex = 1;
            // 
            // unlockButton
            // 
            unlockButton.Location = new Point(91, 173);
            unlockButton.Name = "unlockButton";
            unlockButton.Size = new Size(178, 65);
            unlockButton.TabIndex = 2;
            unlockButton.Text = "Unlock";
            unlockButton.UseVisualStyleBackColor = true;
            unlockButton.Click += unlockButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(295, 173);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(178, 65);
            cancelButton.TabIndex = 3;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // MainPasswordForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(574, 279);
            Controls.Add(cancelButton);
            Controls.Add(unlockButton);
            Controls.Add(mainPasswordTextBox);
            Controls.Add(mainPasswordLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainPasswordForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Enter Main Password";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label mainPasswordLabel;
        private TextBox mainPasswordTextBox;
        private Button unlockButton;
        private Button cancelButton;
    }
}