using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace mySQL_admin
{
    public partial class Insert_admin : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Admin_data New_admin { get; set; }

        public Insert_admin()
        {
            InitializeComponent();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            string jogosultsagSzoveg = "";
            if (ckBx_admin.Checked == true)
            {
                jogosultsagSzoveg = "WITH ADMIN OPTION";
            }
            else
            {
                jogosultsagSzoveg = "";
            }

            New_admin = new Admin_data();
            New_admin.AdminNeve = txt_admin_name.Text;
            New_admin.CsatalakozásiHely = txt_to_host.Text;
            New_admin.AdminPass = txt_admin_password.Text;
            New_admin.AdminJogosultság = jogosultsagSzoveg;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void Insert_admin_Load(object sender, EventArgs e)
        {

        }
    }
}
