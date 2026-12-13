namespace mySQL_admin
{
    partial class frm_ask_value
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
            lbl_value = new Label();
            txtBox_value = new TextBox();
            date_value = new DateTimePicker();
            btn_save = new Button();
            btn_cancel = new Button();
            lbl_desc = new Label();
            chckBox_boolean = new CheckBox();
            SuspendLayout();
            // 
            // lbl_value
            // 
            lbl_value.AutoSize = true;
            lbl_value.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lbl_value.Location = new Point(57, 9);
            lbl_value.Name = "lbl_value";
            lbl_value.Size = new Size(191, 20);
            lbl_value.TabIndex = 0;
            lbl_value.Text = "Általános adatbekérő form";
            lbl_value.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtBox_value
            // 
            txtBox_value.Location = new Point(59, 104);
            txtBox_value.Name = "txtBox_value";
            txtBox_value.PlaceholderText = "Szöveg bevitel";
            txtBox_value.Size = new Size(189, 23);
            txtBox_value.TabIndex = 1;
            txtBox_value.Tag = "";
            txtBox_value.TextChanged += ValueChanged;
            // 
            // date_value
            // 
            date_value.Checked = false;
            date_value.Location = new Point(59, 133);
            date_value.Name = "date_value";
            date_value.ShowCheckBox = true;
            date_value.Size = new Size(189, 23);
            date_value.TabIndex = 3;
            date_value.Value = new DateTime(2026, 11, 6, 0, 0, 0, 0);
            date_value.ValueChanged += ValueChanged;
            // 
            // btn_save
            // 
            btn_save.Location = new Point(12, 210);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(118, 23);
            btn_save.TabIndex = 5;
            btn_save.Text = "Mentés";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // btn_cancel
            // 
            btn_cancel.Location = new Point(191, 210);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(111, 23);
            btn_cancel.TabIndex = 0;
            btn_cancel.Text = "Kilépés";
            btn_cancel.UseVisualStyleBackColor = true;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // lbl_desc
            // 
            lbl_desc.AutoSize = true;
            lbl_desc.Location = new Point(61, 46);
            lbl_desc.Name = "lbl_desc";
            lbl_desc.Size = new Size(199, 45);
            lbl_desc.TabIndex = 7;
            lbl_desc.Text = "Egyedi értékmódosítás miatt \r\negyszerre csak egy mező tölthető ki. \r\nA típusát értelemszerűen használd";
            lbl_desc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chckBox_boolean
            // 
            chckBox_boolean.AutoSize = true;
            chckBox_boolean.Checked = true;
            chckBox_boolean.CheckState = CheckState.Indeterminate;
            chckBox_boolean.Location = new Point(89, 172);
            chckBox_boolean.Name = "chckBox_boolean";
            chckBox_boolean.Size = new Size(130, 19);
            chckBox_boolean.TabIndex = 9;
            chckBox_boolean.Text = "Igen/Nem kapcsoló";
            chckBox_boolean.ThreeState = true;
            chckBox_boolean.UseVisualStyleBackColor = true;
            chckBox_boolean.CheckedChanged += ValueChanged;
            // 
            // frm_ask_value
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(337, 252);
            Controls.Add(chckBox_boolean);
            Controls.Add(lbl_desc);
            Controls.Add(btn_cancel);
            Controls.Add(btn_save);
            Controls.Add(date_value);
            Controls.Add(txtBox_value);
            Controls.Add(lbl_value);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frm_ask_value";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frm_ask_value";
            Load += frm_ask_value_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_value;
        private TextBox txtBox_value;
        private DateTimePicker date_value;
        private Button btn_save;
        private Button btn_cancel;
        private Label lbl_desc;
        private CheckBox chckBox_boolean;
    }
}