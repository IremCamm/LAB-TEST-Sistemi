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
    public partial class TestTuruForm : MaterialForm
    {
        SQLBaglanti bag = new SQLBaglanti();
        public TestTuruForm()
        {
            InitializeComponent();
        }

        private void TestTuruForm_Load(object sender, EventArgs e)
        {
            TestTurleriListele();
        }


        private void TestTurleriListele()
        {
            using (SqlConnection con = bag.baglan())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TestTypes", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTestTurleri.DataSource = dt;
            }
        }

        private void btnEkle_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbTestAdi.Text))
            {
                MessageBox.Show("Test adı boş olamaz.");
                return;
            }

            if (!double.TryParse(tbMinDeger.Text, out double minValue) ||
                !double.TryParse(tbMaxDeger.Text, out double maxValue))
            {
                MessageBox.Show("Lütfen geçerli bir min ve max değer girin.");
                return;
            }

            using (SqlConnection con = bag.baglan())
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO TestTypes (name, description, min_value, max_value) VALUES (@adi, @aciklama, @min, @max)", con);
                cmd.Parameters.AddWithValue("@adi", tbTestAdi.Text);
                cmd.Parameters.AddWithValue("@aciklama", tbAciklama.Text);
                cmd.Parameters.AddWithValue("@min", minValue);
                cmd.Parameters.AddWithValue("@max", maxValue);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Test türü eklendi.");
                    TestTurleriListele();
                    tbTestAdi.Clear();
                    tbAciklama.Clear();
                    tbMinDeger.Clear();
                    tbMaxDeger.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void btnSil_Click_1(object sender, EventArgs e)
        {
            if (dgvTestTurleri.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvTestTurleri.SelectedRows[0].Cells["test_type_id"].Value);

                using (SqlConnection con = bag.baglan())
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM TestTypes WHERE id = @id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Test türü silindi.");
                TestTurleriListele();
            }
            else
            {
                MessageBox.Show("Lütfen silinecek bir test seçin.");
            }
        }
    }
}
