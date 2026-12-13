namespace mySQL_admin
{
    partial class Insert_admin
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
            txt_admin_name = new TextBox();
            lbl_admin_name = new Label();
            txt_to_host = new TextBox();
            lbl_to_host = new Label();
            txt_admin_password = new TextBox();
            lbl_passworld = new Label();
            btn_save = new Button();
            btn_cancel = new Button();
            ckBx_admin = new CheckBox();
            SuspendLayout();
            // 
            // txt_admin_name
            // 
            txt_admin_name.Location = new Point(55, 50);
            txt_admin_name.Name = "txt_admin_name";
            txt_admin_name.Size = new Size(196, 23);
            txt_admin_name.TabIndex = 0;
            // 
            // lbl_admin_name
            // 
            lbl_admin_name.AutoSize = true;
            lbl_admin_name.Location = new Point(55, 32);
            lbl_admin_name.Name = "lbl_admin_name";
            lbl_admin_name.Size = new Size(71, 15);
            lbl_admin_name.TabIndex = 1;
            lbl_admin_name.Text = "Admin neve";
            // 
            // txt_to_host
            // 
            txt_to_host.Location = new Point(55, 102);
            txt_to_host.Name = "txt_to_host";
            txt_to_host.Size = new Size(196, 23);
            txt_to_host.TabIndex = 2;
            txt_to_host.Text = "%";
            // 
            // lbl_to_host
            // 
            lbl_to_host.AutoSize = true;
            lbl_to_host.Location = new Point(55, 84);
            lbl_to_host.Name = "lbl_to_host";
            lbl_to_host.Size = new Size(123, 15);
            lbl_to_host.TabIndex = 3;
            lbl_to_host.Text = "Honnan csatlakozhat?";
            // 
            // txt_admin_password
            // 
            txt_admin_password.Location = new Point(55, 152);
            txt_admin_password.Name = "txt_admin_password";
            txt_admin_password.Size = new Size(196, 23);
            txt_admin_password.TabIndex = 4;
            // 
            // lbl_passworld
            // 
            lbl_passworld.AutoSize = true;
            lbl_passworld.Location = new Point(55, 134);
            lbl_passworld.Name = "lbl_passworld";
            lbl_passworld.Size = new Size(86, 15);
            lbl_passworld.TabIndex = 5;
            lbl_passworld.Text = "Admin jelszava";
            // 
            // btn_save
            // 
            btn_save.Location = new Point(55, 206);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(75, 23);
            btn_save.TabIndex = 6;
            btn_save.Text = "Mentés";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // btn_cancel
            // 
            btn_cancel.Location = new Point(162, 206);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(75, 23);
            btn_cancel.TabIndex = 7;
            btn_cancel.Text = "Mégse";
            btn_cancel.UseVisualStyleBackColor = true;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // ckBx_admin
            // 
            ckBx_admin.AutoSize = true;
            ckBx_admin.Location = new Point(55, 181);
            ckBx_admin.Name = "ckBx_admin";
            ckBx_admin.Size = new Size(161, 19);
            ckBx_admin.TabIndex = 8;
            ckBx_admin.Text = "Teljes admin jogosultság?";
            ckBx_admin.UseVisualStyleBackColor = true;
            // 
            // Insert_admin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(330, 283);
            Controls.Add(ckBx_admin);
            Controls.Add(btn_cancel);
            Controls.Add(btn_save);
            Controls.Add(lbl_passworld);
            Controls.Add(txt_admin_password);
            Controls.Add(lbl_to_host);
            Controls.Add(txt_to_host);
            Controls.Add(lbl_admin_name);
            Controls.Add(txt_admin_name);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Insert_admin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form3";
            Load += Insert_admin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_admin_name;
        private Label lbl_admin_name;
        private TextBox txt_to_host;
        private Label lbl_to_host;
        private TextBox txt_admin_password;
        private Label lbl_passworld;
        private Button btn_save;
        private Button btn_cancel;
        private CheckBox ckBx_admin;
    }
}