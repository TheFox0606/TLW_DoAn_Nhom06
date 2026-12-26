namespace Cinematic.UI
{
    partial class ConnectionSettingsForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtServer = new TextBox();
            txtDatabase = new TextBox();
            txtUser = new TextBox();
            txtPass = new TextBox();
            chkWin = new CheckBox();
            lblStatus = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(24, 30, 44);
            label1.Location = new Point(24, 18);
            label1.Name = "label1";
            label1.Size = new Size(249, 28);
            label1.TabIndex = 0;
            label1.Text = "\tCẤU HÌNH KẾT NỐI CSDL";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8.5F);
            label2.ForeColor = Color.FromArgb(100, 116, 139);
            label2.Location = new Point(24, 46);
            label2.Name = "label2";
            label2.Size = new Size(565, 20);
            label2.TabIndex = 1;
            label2.Text = "Máy cài SQL Server Express thường dùng .\\SQLEXPRESS hoặc localhost\\SQLEXPRESS";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 78);
            label3.Name = "label3";
            label3.Size = new Size(85, 21);
            label3.TabIndex = 2;
            label3.Text = "Tên Server:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(24, 116);
            label4.Name = "label4";
            label4.Size = new Size(104, 21);
            label4.TabIndex = 3;
            label4.Text = "\tTên Database:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(24, 154);
            label5.Name = "label5";
            label5.Size = new Size(117, 21);
            label5.TabIndex = 3;
            label5.Text = "SQL Username:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(24, 192);
            label6.Name = "label6";
            label6.Size = new Size(112, 21);
            label6.TabIndex = 3;
            label6.Text = "SQL Password:";
            // 
            // txtServer
            // 
            txtServer.Location = new Point(150, 75);
            txtServer.Name = "txtServer";
            txtServer.Size = new Size(439, 29);
            txtServer.TabIndex = 4;
            // 
            // txtDatabase
            // 
            txtDatabase.Location = new Point(150, 113);
            txtDatabase.Name = "txtDatabase";
            txtDatabase.Size = new Size(439, 29);
            txtDatabase.TabIndex = 4;
            // 
            // txtUser
            // 
            txtUser.Location = new Point(150, 151);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(439, 29);
            txtUser.TabIndex = 4;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(150, 189);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(439, 29);
            txtPass.TabIndex = 4;
            // 
            // chkWin
            // 
            chkWin.AutoSize = true;
            chkWin.Location = new Point(12, 243);
            chkWin.Name = "chkWin";
            chkWin.Size = new Size(349, 25);
            chkWin.TabIndex = 5;
            chkWin.Text = "Dùng Windows Authentication (khuyên dùng)";
            chkWin.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Segoe UI", 8.5F);
            lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatus.Location = new Point(12, 291);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(414, 40);
            lblStatus.TabIndex = 6;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(37, 99, 235);
            button1.ForeColor = Color.White;
            button1.Location = new Point(12, 350);
            button1.Name = "button1";
            button1.Size = new Size(170, 36);
            button1.TabIndex = 7;
            button1.Text = "\tKiểm tra kết nối";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(22, 163, 74);
            button2.ForeColor = Color.White;
            button2.Location = new Point(198, 350);
            button2.Name = "button2";
            button2.Size = new Size(195, 36);
            button2.TabIndex = 7;
            button2.Text = "Lưu cấu hình";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.Location = new Point(408, 350);
            button3.Name = "button3";
            button3.Size = new Size(181, 36);
            button3.TabIndex = 7;
            button3.Text = "\tĐóng";
            button3.UseVisualStyleBackColor = true;
            // 
            // ConnectionSettingsForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(615, 405);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(lblStatus);
            Controls.Add(chkWin);
            Controls.Add(txtPass);
            Controls.Add(txtUser);
            Controls.Add(txtDatabase);
            Controls.Add(txtServer);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ConnectionSettingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cấu hình kết nối SQL Server";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtServer;
        private TextBox txtDatabase;
        private TextBox txtUser;
        private TextBox txtPass;
        private CheckBox chkWin;
        private Label lblStatus;
        private Button button1;
        private Button button2;
        private Button button3;
    }
}