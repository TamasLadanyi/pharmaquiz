namespace mySQL_admin
{
    partial class frm_login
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
            txtbox_user_login = new TextBox();
            txtbox_passworld = new TextBox();
            btn_login = new Button();
            lbl_user_login = new Label();
            lbl_passworld = new Label();
            btn_close = new Button();
            lbl_server_address = new Label();
            txt_box_server_address = new TextBox();
            SuspendLayout();
            // 
            // txtbox_user_login
            // 
            txtbox_user_login.BackColor = SystemColors.MenuBar;
            txtbox_user_login.BorderStyle = BorderStyle.FixedSingle;
            txtbox_user_login.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
            txtbox_user_login.ForeColor = SystemColors.ActiveCaptionText;
            txtbox_user_login.Location = new Point(12, 78);
            txtbox_user_login.Name = "txtbox_user_login";
            txtbox_user_login.Size = new Size(276, 22);
            txtbox_user_login.TabIndex = 0;
            // 
            // txtbox_passworld
            // 
            txtbox_passworld.BackColor = SystemColors.MenuBar;
            txtbox_passworld.BorderStyle = BorderStyle.FixedSingle;
            txtbox_passworld.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
            txtbox_passworld.ForeColor = SystemColors.ActiveCaptionText;
            txtbox_passworld.Location = new Point(12, 120);
            txtbox_passworld.Name = "txtbox_passworld";
            txtbox_passworld.Size = new Size(276, 22);
            txtbox_passworld.TabIndex = 1;
            txtbox_passworld.UseSystemPasswordChar = true;
            // 
            // btn_login
            // 
            btn_login.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
            btn_login.ForeColor = SystemColors.ActiveCaptionText;
            btn_login.Location = new Point(12, 148);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(107, 29);
            btn_login.TabIndex = 2;
            btn_login.Text = "Bejelenkezés";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // lbl_user_login
            // 
            lbl_user_login.AutoSize = true;
            lbl_user_login.BackColor = SystemColors.ControlLightLight;
            lbl_user_login.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lbl_user_login.ForeColor = SystemColors.ActiveCaptionText;
            lbl_user_login.Location = new Point(12, 61);
            lbl_user_login.Name = "lbl_user_login";
            lbl_user_login.Size = new Size(154, 14);
            lbl_user_login.TabIndex = 3;
            lbl_user_login.Text = "Kérem a felhasználó nevet:";
            // 
            // lbl_passworld
            // 
            lbl_passworld.AutoSize = true;
            lbl_passworld.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lbl_passworld.ForeColor = SystemColors.ActiveCaptionText;
            lbl_passworld.Location = new Point(12, 103);
            lbl_passworld.Name = "lbl_passworld";
            lbl_passworld.Size = new Size(94, 14);
            lbl_passworld.TabIndex = 4;
            lbl_passworld.Text = "Kérem a jelszót:";
            // 
            // btn_close
            // 
            btn_close.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
            btn_close.ForeColor = SystemColors.ActiveCaptionText;
            btn_close.Location = new Point(181, 148);
            btn_close.Name = "btn_close";
            btn_close.Size = new Size(107, 29);
            btn_close.TabIndex = 5;
            btn_close.Text = "Kilépés";
            btn_close.UseVisualStyleBackColor = true;
            btn_close.Click += btn_close_Click;
            // 
            // lbl_server_address
            // 
            lbl_server_address.AutoSize = true;
            lbl_server_address.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lbl_server_address.ForeColor = SystemColors.ActiveCaptionText;
            lbl_server_address.Location = new Point(12, 9);
            lbl_server_address.Name = "lbl_server_address";
            lbl_server_address.Size = new Size(132, 14);
            lbl_server_address.TabIndex = 6;
            lbl_server_address.Text = "Kérem a szerver címét:";
            // 
            // txt_box_server_address
            // 
            txt_box_server_address.AutoCompleteCustomSource.AddRange(new string[] { "127.0.0.1", "localhost", "pharmaquiz.duckdns.org" });
            txt_box_server_address.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txt_box_server_address.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txt_box_server_address.BackColor = SystemColors.MenuBar;
            txt_box_server_address.BorderStyle = BorderStyle.FixedSingle;
            txt_box_server_address.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 238);
            txt_box_server_address.ForeColor = SystemColors.ActiveCaptionText;
            txt_box_server_address.Location = new Point(12, 27);
            txt_box_server_address.Name = "txt_box_server_address";
            txt_box_server_address.Size = new Size(276, 22);
            txt_box_server_address.TabIndex = 7;
            txt_box_server_address.Text = "localhost";
            // 
            // frm_login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            CancelButton = btn_close;
            ClientSize = new Size(300, 200);
            Controls.Add(txt_box_server_address);
            Controls.Add(lbl_server_address);
            Controls.Add(btn_close);
            Controls.Add(lbl_passworld);
            Controls.Add(lbl_user_login);
            Controls.Add(btn_login);
            Controls.Add(txtbox_passworld);
            Controls.Add(txtbox_user_login);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frm_login";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login form";
            Load += frm_login_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtbox_user_login;
        private TextBox txtbox_passworld;
        private Button btn_login;
        private Label lbl_user_login;
        private Label lbl_passworld;
        private Button btn_close;
        private Label lbl_server_address;
        private TextBox txt_box_server_address;
    }
}
