namespace Cinematic.UI
{
    partial class InvoiceDetailForm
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
            card = new Panel();
            panel1 = new Panel();
            txtReceipt = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            card.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // card
            // 
            card.Controls.Add(txtReceipt);
            card.Controls.Add(panel1);
            card.Dock = DockStyle.Fill;
            card.Location = new Point(0, 0);
            card.Name = "card";
            card.Padding = new Padding(14);
            card.Size = new Size(610, 602);
            card.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(14, 532);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(12);
            panel1.Size = new Size(582, 56);
            panel1.TabIndex = 0;
            // 
            // txtReceipt
            // 
            txtReceipt.Dock = DockStyle.Fill;
            txtReceipt.Font = new Font("Consolas", 10F);
            txtReceipt.ForeColor = Color.White;
            txtReceipt.Location = new Point(14, 14);
            txtReceipt.Multiline = true;
            txtReceipt.Name = "txtReceipt";
            txtReceipt.ReadOnly = true;
            txtReceipt.ScrollBars = ScrollBars.Vertical;
            txtReceipt.Size = new Size(582, 518);
            txtReceipt.TabIndex = 1;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(37, 99, 235);
            button1.Dock = DockStyle.Left;
            button1.ForeColor = Color.White;
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(150, 32);
            button1.TabIndex = 0;
            button1.Text = "\tSao chép nội dung";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(22, 163, 74);
            button2.ForeColor = Color.White;
            button2.Location = new Point(172, 11);
            button2.Name = "button2";
            button2.Size = new Size(150, 29);
            button2.TabIndex = 0;
            button2.Text = "In / Xem trước vé";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.Dock = DockStyle.Right;
            button3.Location = new Point(470, 12);
            button3.Name = "button3";
            button3.Size = new Size(100, 32);
            button3.TabIndex = 0;
            button3.Text = "Đóng";
            button3.UseVisualStyleBackColor = true;
            // 
            // InvoiceDetailForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(610, 602);
            Controls.Add(card);
            Font = new Font("Segoe UI", 9.5F);
            Name = "InvoiceDetailForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\tChi tiết hóa đơn hoặc Hóa đơn";
            card.ResumeLayout(false);
            card.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel card;
        private TextBox txtReceipt;
        private Panel panel1;
        private Button button3;
        private Button button2;
        private Button button1;
    }
}