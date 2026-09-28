namespace ObjectOrientedPractics.View.Tabs
{
    partial class CustomerTab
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            CustomeTabPanel = new Panel();
            panel4 = new Panel();
            SelectedCustomerPanel = new Panel();
            AddressTextBox = new TextBox();
            FullNameTextBox = new TextBox();
            IdTextBox = new TextBox();
            AddressLabel = new Label();
            FullNameLabel = new Label();
            IdLabel = new Label();
            SelectedCustomerLabel = new Label();
            CustomersPanel = new Panel();
            ButtonTableLayoutPanel = new TableLayoutPanel();
            AddButton = new Button();
            RemoveButton = new Button();
            CustomersListBox = new ListBox();
            CustomeresLabel = new Label();
            CustomeTabPanel.SuspendLayout();
            SelectedCustomerPanel.SuspendLayout();
            CustomersPanel.SuspendLayout();
            ButtonTableLayoutPanel.SuspendLayout();
            SuspendLayout();
            // 
            // CustomeTabPanel
            // 
            CustomeTabPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CustomeTabPanel.Controls.Add(panel4);
            CustomeTabPanel.Controls.Add(SelectedCustomerPanel);
            CustomeTabPanel.Controls.Add(CustomersPanel);
            CustomeTabPanel.Location = new Point(0, 0);
            CustomeTabPanel.Name = "CustomeTabPanel";
            CustomeTabPanel.Size = new Size(800, 600);
            CustomeTabPanel.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel4.Location = new Point(329, 243);
            panel4.Name = "panel4";
            panel4.Size = new Size(468, 354);
            panel4.TabIndex = 2;
            // 
            // SelectedCustomerPanel
            // 
            SelectedCustomerPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            SelectedCustomerPanel.Controls.Add(AddressTextBox);
            SelectedCustomerPanel.Controls.Add(FullNameTextBox);
            SelectedCustomerPanel.Controls.Add(IdTextBox);
            SelectedCustomerPanel.Controls.Add(AddressLabel);
            SelectedCustomerPanel.Controls.Add(FullNameLabel);
            SelectedCustomerPanel.Controls.Add(IdLabel);
            SelectedCustomerPanel.Controls.Add(SelectedCustomerLabel);
            SelectedCustomerPanel.Location = new Point(329, 3);
            SelectedCustomerPanel.Name = "SelectedCustomerPanel";
            SelectedCustomerPanel.Size = new Size(468, 234);
            SelectedCustomerPanel.TabIndex = 1;
            // 
            // AddressTextBox
            // 
            AddressTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            AddressTextBox.Location = new Point(73, 85);
            AddressTextBox.MaximumSize = new Size(800, 146);
            AddressTextBox.Multiline = true;
            AddressTextBox.Name = "AddressTextBox";
            AddressTextBox.Size = new Size(392, 146);
            AddressTextBox.TabIndex = 6;
            AddressTextBox.TextChanged += AddressTextBox_TextChanged;
            // 
            // FullNameTextBox
            // 
            FullNameTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            FullNameTextBox.Location = new Point(73, 56);
            FullNameTextBox.MaximumSize = new Size(800, 23);
            FullNameTextBox.Name = "FullNameTextBox";
            FullNameTextBox.Size = new Size(392, 23);
            FullNameTextBox.TabIndex = 5;
            FullNameTextBox.TextChanged += FullNameTextBox_TextChanged;
            FullNameTextBox.Leave += FullNameTextBox_Leave;
            // 
            // IdTextBox
            // 
            IdTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            IdTextBox.Location = new Point(73, 27);
            IdTextBox.MaximumSize = new Size(600, 23);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.Size = new Size(200, 23);
            IdTextBox.TabIndex = 4;
            // 
            // AddressLabel
            // 
            AddressLabel.AutoSize = true;
            AddressLabel.Location = new Point(3, 88);
            AddressLabel.Name = "AddressLabel";
            AddressLabel.Size = new Size(52, 15);
            AddressLabel.TabIndex = 3;
            AddressLabel.Text = "Address:";
            // 
            // FullNameLabel
            // 
            FullNameLabel.AutoSize = true;
            FullNameLabel.Location = new Point(3, 59);
            FullNameLabel.Name = "FullNameLabel";
            FullNameLabel.Size = new Size(64, 15);
            FullNameLabel.TabIndex = 2;
            FullNameLabel.Text = "Full Name:";
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(3, 30);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(21, 15);
            IdLabel.TabIndex = 1;
            IdLabel.Text = "ID:";
            // 
            // SelectedCustomerLabel
            // 
            SelectedCustomerLabel.AutoSize = true;
            SelectedCustomerLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            SelectedCustomerLabel.Location = new Point(3, 7);
            SelectedCustomerLabel.Name = "SelectedCustomerLabel";
            SelectedCustomerLabel.Size = new Size(113, 15);
            SelectedCustomerLabel.TabIndex = 0;
            SelectedCustomerLabel.Text = "Selected Customer";
            // 
            // CustomersPanel
            // 
            CustomersPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            CustomersPanel.Controls.Add(ButtonTableLayoutPanel);
            CustomersPanel.Controls.Add(CustomersListBox);
            CustomersPanel.Controls.Add(CustomeresLabel);
            CustomersPanel.Location = new Point(3, 3);
            CustomersPanel.Name = "CustomersPanel";
            CustomersPanel.Size = new Size(320, 594);
            CustomersPanel.TabIndex = 0;
            // 
            // ButtonTableLayoutPanel
            // 
            ButtonTableLayoutPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ButtonTableLayoutPanel.ColumnCount = 3;
            ButtonTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ButtonTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ButtonTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            ButtonTableLayoutPanel.Controls.Add(AddButton, 0, 0);
            ButtonTableLayoutPanel.Controls.Add(RemoveButton, 1, 0);
            ButtonTableLayoutPanel.Location = new Point(3, 541);
            ButtonTableLayoutPanel.Name = "ButtonTableLayoutPanel";
            ButtonTableLayoutPanel.RowCount = 1;
            ButtonTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            ButtonTableLayoutPanel.Size = new Size(314, 50);
            ButtonTableLayoutPanel.TabIndex = 2;
            // 
            // AddButton
            // 
            AddButton.Dock = DockStyle.Fill;
            AddButton.Location = new Point(3, 3);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(98, 44);
            AddButton.TabIndex = 0;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // RemoveButton
            // 
            RemoveButton.Dock = DockStyle.Fill;
            RemoveButton.Location = new Point(107, 3);
            RemoveButton.Name = "RemoveButton";
            RemoveButton.Size = new Size(98, 44);
            RemoveButton.TabIndex = 1;
            RemoveButton.Text = "Remove";
            RemoveButton.UseVisualStyleBackColor = true;
            RemoveButton.Click += RemoveButton_Click;
            // 
            // CustomersListBox
            // 
            CustomersListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CustomersListBox.FormattingEnabled = true;
            CustomersListBox.IntegralHeight = false;
            CustomersListBox.Location = new Point(3, 27);
            CustomersListBox.Name = "CustomersListBox";
            CustomersListBox.Size = new Size(314, 508);
            CustomersListBox.TabIndex = 1;
            CustomersListBox.SelectedIndexChanged += CustomersListBox_SelectedIndexChanged;
            // 
            // CustomeresLabel
            // 
            CustomeresLabel.AutoSize = true;
            CustomeresLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CustomeresLabel.Location = new Point(3, 7);
            CustomeresLabel.Name = "CustomeresLabel";
            CustomeresLabel.Size = new Size(66, 15);
            CustomeresLabel.TabIndex = 0;
            CustomeresLabel.Text = "Customers";
            // 
            // CustomerTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(CustomeTabPanel);
            Name = "CustomerTab";
            Size = new Size(800, 600);
            CustomeTabPanel.ResumeLayout(false);
            SelectedCustomerPanel.ResumeLayout(false);
            SelectedCustomerPanel.PerformLayout();
            CustomersPanel.ResumeLayout(false);
            CustomersPanel.PerformLayout();
            ButtonTableLayoutPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel CustomeTabPanel;
        private Panel panel4;
        private Panel SelectedCustomerPanel;
        private Panel CustomersPanel;
        private Label CustomeresLabel;
        private TableLayoutPanel ButtonTableLayoutPanel;
        private Button AddButton;
        private Button RemoveButton;
        private ListBox CustomersListBox;
        private TextBox AddressTextBox;
        private TextBox FullNameTextBox;
        private TextBox IdTextBox;
        private Label AddressLabel;
        private Label FullNameLabel;
        private Label IdLabel;
        private Label SelectedCustomerLabel;
    }
}
