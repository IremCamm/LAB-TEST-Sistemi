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
    public partial class HastaTestForm : MaterialForm
    {
        private int hastaId;
        private string hastaAdi;

        public HastaTestForm(int hastaID, string adSoyad)
        {
            InitializeComponent();
            hastaId = hastaID;
            hastaAdi = adSoyad;
        }

        SQLBaglanti bag = new SQLBaglanti();
        
        private void btnTestEkle_Click(object sender, EventArgs e)
        {
            if (cbTestler.SelectedItem is ComboboxItem selectedTest)
            {
                using (SqlConnection con = bag.baglan())
                {
                    SqlCommand cmd = new SqlCommand(@"INSERT INTO Tests 
                (patient_id, test_type_id, test_date, status) 
                VALUES (@patient_id, @test_type_id, @date, @status)", con);

                    cmd.Parameters.AddWithValue("@patient_id", hastaId);
                    cmd.Parameters.AddWithValue("@test_type_id", selectedTest.Value);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now);
                    cmd.Parameters.AddWithValue("@status", "Beklemede");

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Test başarıyla atandı.");
                HastaninTestleriniListele();
            }
        }

        private void TestTurleriniGetir()
        {
            using (SqlConnection con = bag.baglan())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM TestTypes", con);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    cbTestler.Items.Add(new ComboboxItem(dr["name"].ToString(), dr["test_type_id"]));
                }
            }
        }

        private void HastaninTestleriniListele()
        {
            using (SqlConnection con = bag.baglan())
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT t.test_id, tt.name AS 'Test Türü', 
                   t.test_date AS 'Tarih', 
                   t.status AS 'Durum', 
                   t.result AS 'Sonuç'
            FROM Tests t
            JOIN TestTypes tt ON t.test_type_id = tt.test_type_id
            WHERE t.patient_id = @id", con);

                da.SelectCommand.Parameters.AddWithValue("@id", hastaId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTestler.DataSource = dt;
            }
        }

        private void HastaTestForm_Load(object sender, EventArgs e)
        {
            lblHastaAdi.Text = $"Hasta: {hastaAdi}";
            TestTurleriniGetir();   
            HastaninTestleriniListele();
        }

        private void btnSonucGir_Click(object sender, EventArgs e)
        {
            if (dgvTestler.SelectedRows.Count > 0)
            {
              
                int testId = Convert.ToInt32(dgvTestler.SelectedRows[0].Cells["test_id"].Value);

                string girilenSonuc = txtSonuc.Text.Trim();
                if (string.IsNullOrEmpty(girilenSonuc))
                {
                    MessageBox.Show("Lütfen bir sonuç girin.");
                    return;
                }

                using (SqlConnection con = bag.baglan())
                {
                    SqlCommand cmd = new SqlCommand("UPDATE Tests SET result = @result, status = @status WHERE test_id = @id", con);
                    cmd.Parameters.AddWithValue("@result", girilenSonuc);
                    cmd.Parameters.AddWithValue("@status", "Tamamlandı");
                    cmd.Parameters.AddWithValue("@id", testId);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sonuç başarıyla girildi.");
                HastaninTestleriniListele(); 
                txtSonuc.Clear(); 
            }
            else
            {
                MessageBox.Show("Lütfen bir test seçin.");
            }
        }
    }
}
