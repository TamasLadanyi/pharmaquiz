namespace mySQL_admin
{
    partial class Lekerdezes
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
            dataGW_users = new DataGridView();
            btn_qry_users = new Button();
            btn_row_select = new Button();
            btn_admin_query = new Button();
            btn_add_admin = new Button();
            btn_qry_question = new Button();
            btn_del_admin = new Button();
            btn_query_user_answers = new Button();
            dtp_start_date = new DateTimePicker();
            dtp_end_date = new DateTimePicker();
            btn_quiz_date_sub = new Button();
            num_max_attempts = new NumericUpDown();
            lbl_attempt = new Label();
            btn_query_quiz_date = new Button();
            btn_delete_user = new Button();
            btn_undelete_user = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGW_users).BeginInit();
            ((System.ComponentModel.ISupportInitialize)num_max_attempts).BeginInit();
            SuspendLayout();
            // 
            // dataGW_users
            // 
            dataGW_users.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGW_users.BackgroundColor = Color.White;
            dataGW_users.BorderStyle = BorderStyle.None;
            dataGW_users.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGW_users.Location = new Point(12, 12);
            dataGW_users.MultiSelect = false;
            dataGW_users.Name = "dataGW_users";
            dataGW_users.ReadOnly = true;
            dataGW_users.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
            dataGW_users.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGW_users.Size = new Size(953, 397);
            dataGW_users.TabIndex = 0;
            dataGW_users.CellContentDoubleClick += dataGW_users_CellContentDoubleClick;
            // 
            // btn_qry_users
            // 
            btn_qry_users.Font = new Font("Tahoma", 9F);
            btn_qry_users.Location = new Point(971, 40);
            btn_qry_users.Name = "btn_qry_users";
            btn_qry_users.Size = new Size(161, 24);
            btn_qry_users.TabIndex = 1;
            btn_qry_users.Text = "Felhasználók lekérése";
            btn_qry_users.UseVisualStyleBackColor = true;
            btn_qry_users.Click += btn_qry_users_Click;
            // 
            // btn_row_select
            // 
            btn_row_select.Font = new Font("Tahoma", 9F);
            btn_row_select.Location = new Point(971, 385);
            btn_row_select.Name = "btn_row_select";
            btn_row_select.Size = new Size(161, 24);
            btn_row_select.TabIndex = 2;
            btn_row_select.Text = "Kijelölés";
            btn_row_select.UseVisualStyleBackColor = true;
            btn_row_select.Click += btn_row_select_Click;
            // 
            // btn_admin_query
            // 
            btn_admin_query.Font = new Font("Tahoma", 9F);
            btn_admin_query.Location = new Point(971, 11);
            btn_admin_query.Name = "btn_admin_query";
            btn_admin_query.Size = new Size(161, 24);
            btn_admin_query.TabIndex = 3;
            btn_admin_query.Text = "Adminok lekérése";
            btn_admin_query.UseVisualStyleBackColor = true;
            btn_admin_query.Click += btn_admin_query_Click;
            // 
            // btn_add_admin
            // 
            btn_add_admin.Font = new Font("Tahoma", 9F);
            btn_add_admin.Location = new Point(12, 415);
            btn_add_admin.Name = "btn_add_admin";
            btn_add_admin.Size = new Size(140, 23);
            btn_add_admin.TabIndex = 4;
            btn_add_admin.Text = "Admin létrehozás";
            btn_add_admin.UseVisualStyleBackColor = true;
            btn_add_admin.Click += btn_add_admin_Click;
            // 
            // btn_qry_question
            // 
            btn_qry_question.Font = new Font("Tahoma", 9F);
            btn_qry_question.Location = new Point(971, 69);
            btn_qry_question.Name = "btn_qry_question";
            btn_qry_question.Size = new Size(161, 28);
            btn_qry_question.TabIndex = 5;
            btn_qry_question.Text = "Az összes kérdés lekérése";
            btn_qry_question.UseVisualStyleBackColor = true;
            btn_qry_question.Click += btn_qry_question_Click;
            // 
            // btn_del_admin
            // 
            btn_del_admin.AccessibleName = "btn_del_admin";
            btn_del_admin.Font = new Font("Tahoma", 9F);
            btn_del_admin.Location = new Point(12, 444);
            btn_del_admin.Name = "btn_del_admin";
            btn_del_admin.Size = new Size(140, 23);
            btn_del_admin.TabIndex = 6;
            btn_del_admin.Text = "Admin törlése";
            btn_del_admin.UseVisualStyleBackColor = true;
            btn_del_admin.Click += btn_del_admin_Click;
            // 
            // btn_query_user_answers
            // 
            btn_query_user_answers.Font = new Font("Tahoma", 9F);
            btn_query_user_answers.Location = new Point(971, 524);
            btn_query_user_answers.Name = "btn_query_user_answers";
            btn_query_user_answers.Size = new Size(161, 40);
            btn_query_user_answers.TabIndex = 7;
            btn_query_user_answers.Text = "A kijelölt felhasználó válaszainak lekérése";
            btn_query_user_answers.UseVisualStyleBackColor = true;
            btn_query_user_answers.Click += btn_query_user_answers_Click;
            // 
            // dtp_start_date
            // 
            dtp_start_date.Location = new Point(302, 461);
            dtp_start_date.Name = "dtp_start_date";
            dtp_start_date.Size = new Size(129, 23);
            dtp_start_date.TabIndex = 8;
            // 
            // dtp_end_date
            // 
            dtp_end_date.Location = new Point(302, 490);
            dtp_end_date.Name = "dtp_end_date";
            dtp_end_date.Size = new Size(129, 23);
            dtp_end_date.TabIndex = 9;
            // 
            // btn_quiz_date_sub
            // 
            btn_quiz_date_sub.Location = new Point(588, 461);
            btn_quiz_date_sub.Name = "btn_quiz_date_sub";
            btn_quiz_date_sub.Size = new Size(164, 52);
            btn_quiz_date_sub.TabIndex = 10;
            btn_quiz_date_sub.Text = "Quiz dátum időszak beállítása";
            btn_quiz_date_sub.UseVisualStyleBackColor = true;
            btn_quiz_date_sub.Click += btn_quiz_date_sub_Click;
            // 
            // num_max_attempts
            // 
            num_max_attempts.Location = new Point(485, 490);
            num_max_attempts.Name = "num_max_attempts";
            num_max_attempts.Size = new Size(36, 23);
            num_max_attempts.TabIndex = 11;
            num_max_attempts.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lbl_attempt
            // 
            lbl_attempt.AutoSize = true;
            lbl_attempt.Location = new Point(437, 465);
            lbl_attempt.Name = "lbl_attempt";
            lbl_attempt.Size = new Size(145, 15);
            lbl_attempt.TabIndex = 12;
            lbl_attempt.Text = "Max száma a kisérleteknek";
            // 
            // btn_query_quiz_date
            // 
            btn_query_quiz_date.Location = new Point(971, 103);
            btn_query_quiz_date.Name = "btn_query_quiz_date";
            btn_query_quiz_date.Size = new Size(161, 23);
            btn_query_quiz_date.TabIndex = 13;
            btn_query_quiz_date.Text = "Quiz időszakok lekérdezése";
            btn_query_quiz_date.UseVisualStyleBackColor = true;
            btn_query_quiz_date.Click += btn_query_quiz_date_Click;
            // 
            // btn_delete_user
            // 
            btn_delete_user.Location = new Point(12, 473);
            btn_delete_user.Name = "btn_delete_user";
            btn_delete_user.Size = new Size(140, 38);
            btn_delete_user.TabIndex = 14;
            btn_delete_user.Text = "Kijelölt felhasználó törlése";
            btn_delete_user.UseVisualStyleBackColor = true;
            btn_delete_user.Click += btn_delete_user_Click;
            // 
            // btn_undelete_user
            // 
            btn_undelete_user.Location = new Point(12, 517);
            btn_undelete_user.Name = "btn_undelete_user";
            btn_undelete_user.Size = new Size(140, 45);
            btn_undelete_user.TabIndex = 15;
            btn_undelete_user.Text = "Felhasználó törlésémek viszavonása";
            btn_undelete_user.UseVisualStyleBackColor = true;
            btn_undelete_user.Click += btn_undelete_user_Click;
            // 
            // Lekerdezes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1140, 576);
            Controls.Add(btn_undelete_user);
            Controls.Add(btn_delete_user);
            Controls.Add(btn_query_quiz_date);
            Controls.Add(lbl_attempt);
            Controls.Add(num_max_attempts);
            Controls.Add(btn_quiz_date_sub);
            Controls.Add(dtp_end_date);
            Controls.Add(dtp_start_date);
            Controls.Add(btn_query_user_answers);
            Controls.Add(btn_del_admin);
            Controls.Add(btn_qry_question);
            Controls.Add(btn_add_admin);
            Controls.Add(btn_admin_query);
            Controls.Add(btn_row_select);
            Controls.Add(btn_qry_users);
            Controls.Add(dataGW_users);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Lekerdezes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin felület";
            ((System.ComponentModel.ISupportInitialize)dataGW_users).EndInit();
            ((System.ComponentModel.ISupportInitialize)num_max_attempts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGW_users;
        private Button btn_qry_users;
        private Button btn_row_select;
        private Button btn_admin_query;
        private Button btn_add_admin;
        private Button btn_qry_question;
        private Button btn_del_admin;
        private Button btn_query_user_answers;
        private DateTimePicker dtp_start_date;
        private DateTimePicker dtp_end_date;
        private Button btn_quiz_date_sub;
        private NumericUpDown num_max_attempts;
        private Label lbl_attempt;
        private Button btn_query_quiz_date;
        private Button btn_delete_user;
        private Button btn_undelete_user;
    }
}