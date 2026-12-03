using System.Drawing;
namespace ObjectOrientedPractics.View
{
    partial class AddDiscountForm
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
            OkButton = new Button();
            CancelButton = new Button();
            PercentDiscountLabel = new Label();
            CategoryComboBox = new ComboBox();
            CategoryLabel = new Label();
            SuspendLayout();
            // 
            // OkButton
            // 
            OkButton.Location = new Point(95, 83);
            OkButton.Name = "OkButton";
            OkButton.Size = new Size(90, 35);
            OkButton.TabIndex = 0;
            OkButton.Text = "Ok";
            OkButton.UseVisualStyleBackColor = true;
            OkButton.Click += this.OkButton_Click;
            // 
            // CancelButton
            // 
            CancelButton.Location = new Point(192, 83);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(90, 35);
            CancelButton.TabIndex = 1;
            CancelButton.Text = "Cancel";
            CancelButton.UseVisualStyleBackColor = true;
            CancelButton.Click += this.CancelButton_Click;
            // 
            // PercentDiscountLabel
            // 
            PercentDiscountLabel.AutoSize = true;
            PercentDiscountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            PercentDiscountLabel.Location = new Point(12, 9);
            PercentDiscountLabel.Name = "PercentDiscountLabel";
            PercentDiscountLabel.Size = new Size(106, 15);
            PercentDiscountLabel.TabIndex = 2;
            PercentDiscountLabel.Text = "Percent Discount:";
            // 
            // CategoryComboBox
            // 
            CategoryComboBox.FormattingEnabled = true;
            CategoryComboBox.Location = new Point(76, 27);
            CategoryComboBox.Name = "CategoryComboBox";
            CategoryComboBox.Size = new Size(207, 23);
            CategoryComboBox.TabIndex = 3;
            // 
            // CategoryLabel
            // 
            CategoryLabel.AutoSize = true;
            CategoryLabel.Location = new Point(12, 30);
            CategoryLabel.Name = "CategoryLabel";
            CategoryLabel.Size = new Size(58, 15);
            CategoryLabel.TabIndex = 4;
            CategoryLabel.Text = "Category:";
            // 
            // AddDiscountForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(295, 129);
            Controls.Add(CategoryLabel);
            Controls.Add(CategoryComboBox);
            Controls.Add(PercentDiscountLabel);
            Controls.Add(CancelButton);
            Controls.Add(OkButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddDiscountForm";
            Text = "Add Discount";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button OkButton;
        private Button CancelButton;
        private Label PercentDiscountLabel;
        private ComboBox CategoryComboBox;
        private Label CategoryLabel;
    }
}