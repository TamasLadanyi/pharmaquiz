using MySqlConnector;
using System;
using System.Windows.Forms;

namespace mySQL_admin
{
    public partial class frm_login : Form
    {
        public frm_login()
        {
            InitializeComponent();
        }

        public static string AdminName = "";

        private void btn_login_Click(object sender, EventArgs e)
        {

            string connectionString = $"Server={txt_box_server_address.Text};Port=3307;Database=db_final;User ID={txtbox_user_login.Text};Password={txtbox_passworld.Text};";

            AdminName = txtbox_user_login.Text;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Form2 megnyitása 
                    Lekerdezes queryForm = new Lekerdezes(connectionString);
                    queryForm.FormClosed += (s, args) => this.Close();

                    this.Hide();
                    queryForm.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sikertelen bejelentkezés!\nHiba: " + ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frm_login_Load(object sender, EventArgs e)
        {

        }
    }
}