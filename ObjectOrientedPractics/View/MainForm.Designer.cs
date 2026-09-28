namespace ObjectOrientedPractics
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
            ItemPage = new TabPage();
            itemsTab1 = new ObjectOrientedPractics.View.Tabs.ItemsTab();
            TabControl = new TabControl();
            CustomerPage = new TabPage();
            customerTab1 = new ObjectOrientedPractics.View.Tabs.CustomerTab();
            ItemPage.SuspendLayout();
            TabControl.SuspendLayout();
            CustomerPage.SuspendLayout();
            SuspendLayout();
            // 
            // ItemPage
            // 
            ItemPage.Controls.Add(itemsTab1);
            ItemPage.Location = new Point(4, 24);
            ItemPage.Name = "ItemPage";
            ItemPage.Padding = new Padding(3);
            ItemPage.Size = new Size(913, 638);
            ItemPage.TabIndex = 0;
            ItemPage.Text = "Items";
            ItemPage.UseVisualStyleBackColor = true;
            // 
            // itemsTab1
            // 
            itemsTab1.BackColor = Color.White;
            itemsTab1.Dock = DockStyle.Fill;
            itemsTab1.Location = new Point(3, 3);
            itemsTab1.Name = "itemsTab1";
            itemsTab1.Size = new Size(907, 632);
            itemsTab1.TabIndex = 0;
            // 
            // TabControl
            // 
            TabControl.Controls.Add(ItemPage);
            TabControl.Controls.Add(CustomerPage);
            TabControl.Dock = DockStyle.Fill;
            TabControl.Location = new Point(0, 0);
            TabControl.Name = "TabControl";
            TabControl.SelectedIndex = 0;
            TabControl.Size = new Size(921, 666);
            TabControl.TabIndex = 0;
            // 
            // CustomerPage
            // 
            CustomerPage.Controls.Add(customerTab1);
            CustomerPage.Location = new Point(4, 24);
            CustomerPage.Name = "CustomerPage";
            CustomerPage.Padding = new Padding(3);
            CustomerPage.Size = new Size(913, 638);
            CustomerPage.TabIndex = 1;
            CustomerPage.Text = "Customer";
            CustomerPage.UseVisualStyleBackColor = true;
            // 
            // customerTab1
            // 
            customerTab1.Dock = DockStyle.Fill;
            customerTab1.Location = new Point(3, 3);
            customerTab1.Name = "customerTab1";
            customerTab1.Size = new Size(907, 632);
            customerTab1.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(921, 666);
            Controls.Add(TabControl);
            Name = "MainForm";
            Text = "Object Oriented Practics";
            ItemPage.ResumeLayout(false);
            TabControl.ResumeLayout(false);
            CustomerPage.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabPage ItemPage;
        private View.Tabs.ItemsTab itemsTab1;
        private TabControl TabControl;
        private TabPage CustomerPage;
        private View.Tabs.CustomerTab customerTab1;
    }
}
