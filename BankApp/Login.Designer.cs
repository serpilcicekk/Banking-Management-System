namespace BankApp
{
    partial class Login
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panel1 = new Panel();
            label1 = new Label();
            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(components);
            guna2Elipse2 = new Guna.UI2.WinForms.Guna2Elipse(components);
            labelTitle = new Label();
            pictureBoxLogo = new PictureBox();
            UnameTb = new Guna.UI2.WinForms.Guna2TextBox();
            PasswordTb = new Guna.UI2.WinForms.Guna2TextBox();
            LoginBtn = new Guna.UI2.WinForms.Guna2Button();
            RoleCb = new Guna.UI2.WinForms.Guna2ComboBox();
            MessageLbl = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(9, 107, 104);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 370);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(53, 121);
            label1.Name = "label1";
            label1.Size = new Size(90, 22);
            label1.TabIndex = 0;
            label1.Text = "SoftBank";
            // 
            // guna2Elipse1
            // 
            guna2Elipse1.BorderRadius = 30;
            guna2Elipse1.TargetControl = panel1;
            // 
            // guna2Elipse2
            // 
            guna2Elipse2.BorderRadius = 30;
            guna2Elipse2.TargetControl = this;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(3, 167, 145);
            labelTitle.Location = new Point(222, 24);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(279, 18);
            labelTitle.TabIndex = 4;
            labelTitle.Text = "MyCodeSpace Bank Account MS 2.0";
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.Image = (Image)resources.GetObject("pictureBoxLogo.Image");
            pictureBoxLogo.Location = new Point(311, 72);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(121, 55);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 5;
            pictureBoxLogo.TabStop = false;
            // 
            // UnameTb
            // 
            UnameTb.CustomizableEdges = customizableEdges9;
            UnameTb.DefaultText = "User Name";
            UnameTb.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            UnameTb.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            UnameTb.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            UnameTb.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            UnameTb.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            UnameTb.Font = new Font("Century Gothic", 12F);
            UnameTb.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            UnameTb.Location = new Point(222, 187);
            UnameTb.Margin = new Padding(4);
            UnameTb.Name = "UnameTb";
            UnameTb.PlaceholderText = "";
            UnameTb.SelectedText = "";
            UnameTb.ShadowDecoration.CustomizableEdges = customizableEdges10;
            UnameTb.Size = new Size(307, 31);
            UnameTb.TabIndex = 6;
            // 
            // PasswordTb
            // 
            PasswordTb.CustomizableEdges = customizableEdges11;
            PasswordTb.DefaultText = "Password";
            PasswordTb.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            PasswordTb.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            PasswordTb.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            PasswordTb.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            PasswordTb.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            PasswordTb.Font = new Font("Century Gothic", 12F);
            PasswordTb.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            PasswordTb.Location = new Point(222, 237);
            PasswordTb.Margin = new Padding(4);
            PasswordTb.Name = "PasswordTb";
            PasswordTb.PlaceholderText = "";
            PasswordTb.SelectedText = "";
            PasswordTb.ShadowDecoration.CustomizableEdges = customizableEdges12;
            PasswordTb.Size = new Size(307, 31);
            PasswordTb.TabIndex = 7;
            // 
            // LoginBtn
            // 
            LoginBtn.BorderRadius = 10;
            LoginBtn.CustomizableEdges = customizableEdges13;
            LoginBtn.DisabledState.BorderColor = Color.DarkGray;
            LoginBtn.DisabledState.CustomBorderColor = Color.DarkGray;
            LoginBtn.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            LoginBtn.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            LoginBtn.FillColor = Color.Teal;
            LoginBtn.Font = new Font("Century Gothic", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            LoginBtn.ForeColor = Color.White;
            LoginBtn.Location = new Point(257, 287);
            LoginBtn.Name = "LoginBtn";
            LoginBtn.ShadowDecoration.CustomizableEdges = customizableEdges14;
            LoginBtn.Size = new Size(224, 45);
            LoginBtn.TabIndex = 8;
            LoginBtn.Text = "Login";
            LoginBtn.Click += LoginBtn_Click;
            // 
            // RoleCb
            // 
            RoleCb.BackColor = Color.FromArgb(9, 107, 104);
            RoleCb.CustomizableEdges = customizableEdges15;
            RoleCb.DrawMode = DrawMode.OwnerDrawFixed;
            RoleCb.DropDownStyle = ComboBoxStyle.DropDownList;
            RoleCb.FocusedColor = Color.FromArgb(94, 148, 255);
            RoleCb.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            RoleCb.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            RoleCb.ForeColor = Color.FromArgb(9, 107, 104);
            RoleCb.ItemHeight = 30;
            RoleCb.Items.AddRange(new object[] { "Admin", "Client" });
            RoleCb.Location = new Point(292, 133);
            RoleCb.Name = "RoleCb";
            RoleCb.ShadowDecoration.CustomizableEdges = customizableEdges16;
            RoleCb.Size = new Size(159, 36);
            RoleCb.TabIndex = 9;
            // 
            // MessageLbl
            // 
            MessageLbl.AutoSize = true;
            MessageLbl.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            MessageLbl.ForeColor = Color.Crimson;
            MessageLbl.Location = new Point(305, 346);
            MessageLbl.Name = "MessageLbl";
            MessageLbl.Size = new Size(127, 16);
            MessageLbl.TabIndex = 10;
            MessageLbl.Text = "Welcome SoftBank";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(542, 385);
            Controls.Add(MessageLbl);
            Controls.Add(RoleCb);
            Controls.Add(LoginBtn);
            Controls.Add(PasswordTb);
            Controls.Add(UnameTb);
            Controls.Add(pictureBoxLogo);
            Controls.Add(labelTitle);
            Controls.Add(panel1);
            Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse2;
        private Label labelTitle;
        private Guna.UI2.WinForms.Guna2Button LoginBtn;
        private Guna.UI2.WinForms.Guna2TextBox PasswordTb;
        private Guna.UI2.WinForms.Guna2TextBox UnameTb;
        private PictureBox pictureBoxLogo;
        private Guna.UI2.WinForms.Guna2ComboBox RoleCb;
        private Label label1;
        private Label MessageLbl;
    }
}