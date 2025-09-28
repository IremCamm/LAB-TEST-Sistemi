using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace LABTestKayit
{
    public partial class HastaListesiForm : MaterialForm
    {
        SQLBaglanti bag = new SQLBaglanti();
        public HastaListesiForm()
        {
            InitializeComponent();
        }

        private void HastaListesiForm_Load(object sender, EventArgs e)
        {
            HastalariListele();
        }

        private void HastalariListele()
        {
            using (SqlConnection con = bag.baglan())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT user_id, first_name AS 'Ad', last_name AS 'Soyad', email AS 'E-posta' FROM Users WHERE role = 'patient'", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvHastalar.DataSource = dt;
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvHastalar.SelectedRows.Count > 0)
            {
                int user_id = Convert.ToInt32(dgvHastalar.SelectedRows[0].Cells["user_id"].Value);

                using (SqlConnection con = bag.baglan())
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE user_id = @user_id", con);
                    cmd.Parameters.AddWithValue("@user_id", user_id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Hasta silindi.");
                HastalariListele();
            }
        }

        private void btnTestler_Click(object sender, EventArgs e)
        {
            if (dgvHastalar.SelectedRows.Count > 0)
            {
                int user_id = Convert.ToInt32(dgvHastalar.SelectedRows[0].Cells["user_id"].Value);
                string ad = dgvHastalar.SelectedRows[0].Cells["Ad"].Value.ToString();
                string soyad = dgvHastalar.SelectedRows[0].Cells["Soyad"].Value.ToString();
                string adSoyad = ad + " " + soyad;

                HastaTestForm form = new HastaTestForm(user_id, adSoyad); 
                form.Show();
            }
            else
            {
                MessageBox.Show("Lütfen bir test seçin.");
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvHastalar.SelectedRows.Count > 0)
            {
                int user_id = Convert.ToInt32(dgvHastalar.SelectedRows[0].Cells["user_id"].Value);
                string ad = dgvHastalar.SelectedRows[0].Cells["Ad"].Value.ToString();
                string soyad = dgvHastalar.SelectedRows[0].Cells["Soyad"].Value.ToString();
                string email = dgvHastalar.SelectedRows[0].Cells["E-posta"].Value.ToString();

                HastaGuncelleForm form = new HastaGuncelleForm(user_id, ad, soyad, email);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    HastalariListele(); 
                }
            }
            else
            {
                MessageBox.Show("Lütfen güncellenecek hastayı seçin.");
            }
        }
    }
}
