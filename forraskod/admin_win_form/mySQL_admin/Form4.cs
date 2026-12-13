using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace mySQL_admin
{
    public partial class frm_ask_value : Form
    {
        public DataForForm4 New_submitted_data { get; set; }
        public frm_ask_value()
        {
            InitializeComponent();
        }

        private void frm_ask_value_Load(object sender, EventArgs e)
        {
            date_value.Checked = false;
        }
        private void ValueChanged(object sender, EventArgs e)
        {
            Control[] bekeroMezok = { txtBox_value, date_value, chckBox_boolean };

            // Csak a megfelelő vezérlőtípusra a saját feltételét vizsgáljuk!
            Control aktivMezo = bekeroMezok.FirstOrDefault(c =>
                (c is TextBox tb && !string.IsNullOrWhiteSpace(tb.Text)) ||
                (c is DateTimePicker dtp && dtp.Checked) ||
                (c is CheckBox cb && cb.CheckState != CheckState.Indeterminate)
            );

            foreach (Control mezo in bekeroMezok)
            {
                mezo.Enabled = (aktivMezo == null || mezo == aktivMezo);
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            bool hasText = !string.IsNullOrWhiteSpace(txtBox_value.Text);
            bool hasDate = date_value.Checked;

            New_submitted_data = new DataForForm4();
            /*New_submitted_data.TextValue = txtBox_value.Text;
            New_submitted_data.DateValue = date_value.Value;*/

            New_submitted_data.TextValue = hasText ? txtBox_value.Text : null;

            New_submitted_data.DateValue = hasDate ? date_value.Value : null;
            if (chckBox_boolean.CheckState == CheckState.Checked)
            {
                New_submitted_data.BoolValue = true;
            }
            else if (chckBox_boolean.CheckState == CheckState.Unchecked)
            {
                New_submitted_data.BoolValue = false;
            }
            else
            {
                New_submitted_data.BoolValue = null; // Ehhez a BoolValue tulajdonságnak 'bool?' típusúnak kell lennie
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

    }
}
