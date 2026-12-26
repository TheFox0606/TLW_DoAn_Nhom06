namespace Cinematic.UI
{
    partial class RegisterForm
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
            lblTitle = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtUser = new TextBox();
            txtHoTen = new TextBox();
            txtEmail = new TextBox();
            txtSDT = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            btnDangKy = new Button();
            btnHuy = new Button();
            lblMessage = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTitle.Location = new Point(28, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(265, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐĂNG KÝ TÀI KHOẢN MỚI";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(28, 65);
            label1.Name = "label1";
            label1.Size = new Size(141, 23);
            label1.TabIndex = 1;
            label1.Text = "Tên đăng nhập *";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(28, 107);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 2;
            label2.Text = "Họ và tên *";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(28, 149);
            label3.Name = "label3";
            label3.Size = new Size(67, 23);
            label3.TabIndex = 3;
            label3.Text = "Email *";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(28, 191);
            label4.Name = "label4";
            label4.Size = new Size(116, 23);
            label4.TabIndex = 3;
            label4.Text = "Số điện thoại";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(28, 233);
            label5.Name = "label5";
            label5.Size = new Size(99, 23);
            label5.TabIndex = 3;
            label5.Text = "Mật khẩu *";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(28, 275);
            label6.Name = "label6";
            label6.Size = new Size(158, 23);
            label6.TabIndex = 3;
            label6.Text = "Nhập lại mật khẩu";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(192, 59);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(248, 29);
            txtUser.TabIndex = 4;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(192, 101);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(248, 29);
            txtHoTen.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(192, 147);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(248, 29);
            txtEmail.TabIndex = 4;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(192, 183);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(248, 29);
            txtSDT.TabIndex = 4;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(192, 227);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(248, 29);
            textBox5.TabIndex = 4;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(192, 273);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(248, 29);
            textBox6.TabIndex = 4;
            // 
            // btnDangKy
            // 
            btnDangKy.BackColor = Color.FromArgb(229, 57, 70);
            btnDangKy.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangKy.ForeColor = Color.White;
            btnDangKy.Location = new Point(168, 352);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(130, 38);
            btnDangKy.TabIndex = 5;
            btnDangKy.Text = "Đăng ký";
            btnDangKy.UseVisualStyleBackColor = false;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.FromArgb(180, 192, 212);
            btnHuy.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuy.ForeColor = Color.FromArgb(24, 30, 44);
            btnHuy.Location = new Point(308, 352);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(108, 38);
            btnHuy.TabIndex = 5;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            // 
            // lblMessage
            // 
            lblMessage.Location = new Point(28, 314);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(388, 32);
            lblMessage.TabIndex = 6;
            lblMessage.Text = "Thông báo";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(497, 413);
            Controls.Add(lblMessage);
            Controls.Add(btnHuy);
            Controls.Add(btnDangKy);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(txtSDT);
            Controls.Add(txtEmail);
            Controls.Add(txtHoTen);
            Controls.Add(txtUser);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\tĐăng ký tài khoản khách hàng";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtUser;
        private TextBox txtHoTen;
        private TextBox txtEmail;
        private TextBox txtSDT;
        private TextBox textBox5;
        private TextBox textBox6;
        private Button btnDangKy;
        private Button button1;
        private Button btnHuy;
        private Label lblMessage;
    }
}