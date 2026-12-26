using System;
using System.Drawing;
using System.Windows.Forms;

namespace Cinematic.UI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            // Tiêu đề
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);

            // Nội dung phụ
            lblSub.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular);

            // Nhãn tài khoản và mật khẩu
            lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            // Ô nhập liệu
            txtUser.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            txtPass.Font = new Font("Segoe UI", 11F, FontStyle.Regular);

            // Checkbox
            chkShowPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // Thông báo
            lblMessage.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // Nút đăng nhập
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Nút đăng ký
            btnDangKy.Font = new Font("Segoe UI", 9F, FontStyle.Regular);


        }


        private void InitializeComponent()
        {
            leftPanel = new Panel();
            lblDemo = new Label();
            lblDesc = new Label();
            lblTag = new Label();
            lblLogo = new Label();
            rightPanel = new Panel();
            btnDangKy = new Button();
            btnLogin = new Button();
            lblMessage = new Label();
            chkShowPass = new CheckBox();
            txtPass = new TextBox();
            lblPass = new Label();
            txtUser = new TextBox();
            lblUser = new Label();
            lblSub = new Label();
            lblTitle = new Label();
            leftPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            SuspendLayout();
            // 
            // leftPanel
            // 
            leftPanel.BackColor = Color.FromArgb(20, 26, 40);
            leftPanel.Controls.Add(lblDemo);
            leftPanel.Controls.Add(lblDesc);
            leftPanel.Controls.Add(lblTag);
            leftPanel.Controls.Add(lblLogo);
            leftPanel.Dock = DockStyle.Left;
            leftPanel.ForeColor = Color.FromArgb(20, 26, 40);
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Padding = new Padding(32, 0, 0, 0);
            leftPanel.Size = new Size(340, 443);
            leftPanel.TabIndex = 0;
            // 
            // lblDemo
            // 
            lblDemo.Font = new Font("Segoe UI", 8.5F);
            lblDemo.ForeColor = Color.FromArgb(148, 163, 184);
            lblDemo.Location = new Point(12, 353);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(275, 90);
            lblDemo.TabIndex = 3;
            lblDemo.Text = "\tTài khoản mẫu";
            // 
            // lblDesc
            // 
            lblDesc.ForeColor = Color.FromArgb(180, 192, 212);
            lblDesc.Location = new Point(12, 288);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(275, 80);
            lblDesc.TabIndex = 2;
            lblDesc.Text = "\tMô tả hệ thống";
            // 
            // lblTag
            // 
            lblTag.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTag.ForeColor = Color.White;
            lblTag.Location = new Point(27, 103);
            lblTag.Name = "lblTag";
            lblTag.Size = new Size(280, 65);
            lblTag.TabIndex = 1;
            lblTag.Text = "\tHệ Thống Quản Lý & Đặt Vé Xem Phim Online";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(229, 57, 70);
            lblLogo.Location = new Point(8, 19);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(299, 60);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "\t🎬 CINEMAX";
            // 
            // rightPanel
            // 
            rightPanel.Controls.Add(btnDangKy);
            rightPanel.Controls.Add(btnLogin);
            rightPanel.Controls.Add(lblMessage);
            rightPanel.Controls.Add(chkShowPass);
            rightPanel.Controls.Add(txtPass);
            rightPanel.Controls.Add(lblPass);
            rightPanel.Controls.Add(txtUser);
            rightPanel.Controls.Add(lblUser);
            rightPanel.Controls.Add(lblSub);
            rightPanel.Controls.Add(lblTitle);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.ForeColor = Color.White;
            rightPanel.Location = new Point(340, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new Padding(44, 40, 44, 30);
            rightPanel.Size = new Size(462, 443);
            rightPanel.TabIndex = 1;
            // 
            // btnDangKy
            // 
            btnDangKy.ForeColor = Color.FromArgb(37, 99, 235);
            btnDangKy.Location = new Point(44, 382);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(94, 29);
            btnDangKy.TabIndex = 9;
            btnDangKy.Text = "Đăng ký";
            btnDangKy.UseVisualStyleBackColor = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(229, 57, 70);
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(44, 326);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(375, 42);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // lblMessage
            // 
            lblMessage.ForeColor = Color.FromArgb(220, 38, 38);
            lblMessage.Location = new Point(44, 286);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(375, 34);
            lblMessage.TabIndex = 7;
            lblMessage.Text = "Thông báo lỗi";
            // 
            // chkShowPass
            // 
            chkShowPass.AutoSize = true;
            chkShowPass.ForeColor = Color.FromArgb(100, 116, 139);
            chkShowPass.Location = new Point(44, 260);
            chkShowPass.Name = "chkShowPass";
            chkShowPass.Size = new Size(133, 25);
            chkShowPass.TabIndex = 6;
            chkShowPass.Text = "Hiện mật khẩu";
            chkShowPass.UseVisualStyleBackColor = true;
            // 
            // txtPass
            // 
            txtPass.Font = new Font("Segoe UI", 11F);
            txtPass.Location = new Point(44, 224);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(375, 32);
            txtPass.TabIndex = 5;
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.ForeColor = Color.FromArgb(24, 30, 44);
            lblPass.Location = new Point(44, 200);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(75, 21);
            lblPass.TabIndex = 4;
            lblPass.Text = "Mật khẩu";
            // 
            // txtUser
            // 
            txtUser.Font = new Font("Segoe UI", 11F);
            txtUser.Location = new Point(44, 156);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(375, 32);
            txtUser.TabIndex = 3;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.ForeColor = Color.FromArgb(24, 30, 44);
            lblUser.Location = new Point(44, 132);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(111, 21);
            lblUser.TabIndex = 2;
            lblUser.Text = "Tên đăng nhập";
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Font = new Font("Segoe UI Light", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblSub.Location = new Point(44, 84);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(307, 23);
            lblSub.TabIndex = 1;
            lblSub.Text = "\tĐăng nhập để tiếp tục sử dụng hệ thống";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(24, 30, 44);
            lblTitle.Location = new Point(44, 33);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(200, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "\tĐĂNG NHẬP";
            // 
            // LoginForm
            // 
            ClientSize = new Size(802, 443);
            Controls.Add(rightPanel);
            Controls.Add(leftPanel);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Đặt Vé Xem Phim — Đăng nhập hệ thống";
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            rightPanel.ResumeLayout(false);
            rightPanel.PerformLayout();
            ResumeLayout(false);

        }

        private Panel leftPanel;
        private Panel rightPanel;
        private Label lblTag;
        private Label lblLogo;
        private Label lblDemo;
        private Label lblDesc;
        private Label lblTitle;
        private Label lblSub;
        private TextBox txtUser;
        private Label lblUser;
        private CheckBox chkShowPass;
        private TextBox txtPass;
        private Label lblPass;
        private Button btnDangKy;
        private Button btnLogin;
        private Label lblMessage;
    }
}