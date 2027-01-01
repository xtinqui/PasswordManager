namespace PasswordManager
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            platformPanel = new Panel();
            platformsFlowLayoutPanel = new FlowLayoutPanel();
            allAccountsButton = new Button();
            platformsLabel = new Label();
            accountsDataGridView = new DataGridView();
            serviceColumn = new DataGridViewTextBoxColumn();
            usernameColumn = new DataGridViewTextBoxColumn();
            passwordColumn = new DataGridViewTextBoxColumn();
            savedAccountsLabel = new Label();
            addAccountButton = new Button();
            editAccountButton = new Button();
            deleteAccountButton = new Button();
            showPasswordButton = new Button();
            platformPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)accountsDataGridView).BeginInit();
            SuspendLayout();
            // 
            // platformPanel
            // 
            platformPanel.BackColor = Color.Gainsboro;
            platformPanel.Controls.Add(platformsFlowLayoutPanel);
            platformPanel.Controls.Add(allAccountsButton);
            platformPanel.Controls.Add(platformsLabel);
            platformPanel.Dock = DockStyle.Left;
            platformPanel.Location = new Point(0, 0);
            platformPanel.Name = "platformPanel";
            platformPanel.Size = new Size(400, 881);
            platformPanel.TabIndex = 0;
            // 
            // platformsFlowLayoutPanel
            // 
            platformsFlowLayoutPanel.AutoScroll = true;
            platformsFlowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            platformsFlowLayoutPanel.Location = new Point(37, 244);
            platformsFlowLayoutPanel.Name = "platformsFlowLayoutPanel";
            platformsFlowLayoutPanel.Size = new Size(323, 580);
            platformsFlowLayoutPanel.TabIndex = 0;
            platformsFlowLayoutPanel.WrapContents = false;
            // 
            // allAccountsButton
            // 
            allAccountsButton.Cursor = Cursors.Hand;
            allAccountsButton.Font = new Font("Segoe UI", 11F);
            allAccountsButton.Location = new Point(37, 129);
            allAccountsButton.Name = "allAccountsButton";
            allAccountsButton.Size = new Size(323, 82);
            allAccountsButton.TabIndex = 1;
            allAccountsButton.Text = "All Accounts";
            allAccountsButton.UseVisualStyleBackColor = true;
            allAccountsButton.Click += allAccountsButton_Click;
            // 
            // platformsLabel
            // 
            platformsLabel.AutoSize = true;
            platformsLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            platformsLabel.Location = new Point(96, 38);
            platformsLabel.Name = "platformsLabel";
            platformsLabel.Size = new Size(220, 59);
            platformsLabel.TabIndex = 0;
            platformsLabel.Text = "Platforms";
            // 
            // accountsDataGridView
            // 
            accountsDataGridView.AllowUserToAddRows = false;
            accountsDataGridView.AllowUserToDeleteRows = false;
            accountsDataGridView.AllowUserToResizeRows = false;
            accountsDataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            accountsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            accountsDataGridView.BackgroundColor = Color.White;
            accountsDataGridView.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            accountsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            accountsDataGridView.ColumnHeadersHeight = 70;
            accountsDataGridView.Columns.AddRange(new DataGridViewColumn[] { serviceColumn, usernameColumn, passwordColumn });
            accountsDataGridView.Location = new Point(437, 144);
            accountsDataGridView.MultiSelect = false;
            accountsDataGridView.Name = "accountsDataGridView";
            accountsDataGridView.ReadOnly = true;
            accountsDataGridView.RowHeadersVisible = false;
            accountsDataGridView.RowHeadersWidth = 82;
            accountsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            accountsDataGridView.Size = new Size(1094, 554);
            accountsDataGridView.TabIndex = 1;
            accountsDataGridView.SelectionChanged += accountsDataGridView_SelectionChanged;
            // 
            // serviceColumn
            // 
            serviceColumn.HeaderText = "Service";
            serviceColumn.MinimumWidth = 10;
            serviceColumn.Name = "serviceColumn";
            serviceColumn.ReadOnly = true;
            // 
            // usernameColumn
            // 
            usernameColumn.HeaderText = "Username";
            usernameColumn.MinimumWidth = 10;
            usernameColumn.Name = "usernameColumn";
            usernameColumn.ReadOnly = true;
            // 
            // passwordColumn
            // 
            passwordColumn.HeaderText = "Password";
            passwordColumn.MinimumWidth = 10;
            passwordColumn.Name = "passwordColumn";
            passwordColumn.ReadOnly = true;
            // 
            // savedAccountsLabel
            // 
            savedAccountsLabel.AutoSize = true;
            savedAccountsLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            savedAccountsLabel.Location = new Point(437, 49);
            savedAccountsLabel.Name = "savedAccountsLabel";
            savedAccountsLabel.Size = new Size(255, 45);
            savedAccountsLabel.TabIndex = 2;
            savedAccountsLabel.Text = "Saved Accounts";
            // 
            // addAccountButton
            // 
            addAccountButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            addAccountButton.Cursor = Cursors.Hand;
            addAccountButton.Location = new Point(449, 740);
            addAccountButton.Name = "addAccountButton";
            addAccountButton.Size = new Size(232, 95);
            addAccountButton.TabIndex = 2;
            addAccountButton.Text = "Add Account";
            addAccountButton.UseVisualStyleBackColor = true;
            addAccountButton.Click += addAccountButton_Click;
            // 
            // editAccountButton
            // 
            editAccountButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            editAccountButton.Cursor = Cursors.Hand;
            editAccountButton.Location = new Point(742, 740);
            editAccountButton.Name = "editAccountButton";
            editAccountButton.Size = new Size(232, 95);
            editAccountButton.TabIndex = 3;
            editAccountButton.Text = "Edit";
            editAccountButton.UseVisualStyleBackColor = true;
            editAccountButton.Click += editAccountButton_Click;
            // 
            // deleteAccountButton
            // 
            deleteAccountButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            deleteAccountButton.Cursor = Cursors.Hand;
            deleteAccountButton.Location = new Point(1019, 740);
            deleteAccountButton.Name = "deleteAccountButton";
            deleteAccountButton.Size = new Size(232, 95);
            deleteAccountButton.TabIndex = 4;
            deleteAccountButton.Text = "Delete";
            deleteAccountButton.UseVisualStyleBackColor = true;
            deleteAccountButton.Click += deleteAccountButton_Click;
            // 
            // showPasswordButton
            // 
            showPasswordButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            showPasswordButton.Cursor = Cursors.Hand;
            showPasswordButton.Location = new Point(1277, 740);
            showPasswordButton.Name = "showPasswordButton";
            showPasswordButton.Size = new Size(232, 95);
            showPasswordButton.TabIndex = 5;
            showPasswordButton.Text = "Show Password";
            showPasswordButton.UseVisualStyleBackColor = true;
            showPasswordButton.Click += showPasswordButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1563, 881);
            Controls.Add(showPasswordButton);
            Controls.Add(deleteAccountButton);
            Controls.Add(editAccountButton);
            Controls.Add(addAccountButton);
            Controls.Add(savedAccountsLabel);
            Controls.Add(accountsDataGridView);
            Controls.Add(platformPanel);
            Name = "MainForm";
            Text = "Password Manager";
            platformPanel.ResumeLayout(false);
            platformPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)accountsDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel platformPanel;
        private Label platformsLabel;
        private Button allAccountsButton;
        private DataGridView accountsDataGridView;
        private Label savedAccountsLabel;
        private DataGridViewTextBoxColumn serviceColumn;
        private DataGridViewTextBoxColumn usernameColumn;
        private DataGridViewTextBoxColumn passwordColumn;
        private Button addAccountButton;
        private Button editAccountButton;
        private Button deleteAccountButton;
        private Button showPasswordButton;
        private FlowLayoutPanel platformsFlowLayoutPanel;
    }
}
