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
    public partial class TestAtaForm : MaterialForm
    {
        private int staffId;
        SQLBaglanti bag = new SQLBaglanti();

        public TestAtaForm(int staffId)
        {
            InitializeComponent();
            this.staffId = staffId;
        }

        private void TestAtaForm_Load(object sender, EventArgs e)
        {
            HastalariYukle();
            TestTurleriniYukle();
            DurumlariYukle();
            dtpTarih.Value = DateTime.Now;
        }
        private void HastalariYukle()
        {
            using (SqlConnection con = bag.baglan())
            {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT p.patient_id, u.first_name + ' ' + u.last_name AS full_name
                    FROM Patients p
                    JOIN Users u ON p.user_id = u.user_id", con);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cbHasta.DisplayMember = "full_name";
                cbHasta.ValueMember = "patient_id";
                cbHasta.DataSource = dt;
            }
        }

        private void TestTurleriniYukle()
        {
            using (SqlConnection con = bag.baglan())
            {
                SqlCommand cmd = new SqlCommand("SELECT test_type_id, name FROM TestTypes", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cbTestTuru.DisplayMember = "name";
                cbTestTuru.ValueMember = "test_type_id";
                cbTestTuru.DataSource = dt;
            }
        }

        private void DurumlariYukle()
        {
            cbDurum.Items.Clear();
            cbDurum.Items.Add("Beklemede");
            cbDurum.Items.Add("Yapılıyor");
            cbDurum.Items.Add("Tamamlandı");
            cbDurum.Items.Add("İptal");
            cbDurum.SelectedIndex = 0;
        }

       
        private void btnEkle_Click_1(object sender, EventArgs e)
        {
            if (cbHasta.SelectedValue == null || cbTestTuru.SelectedValue == null || cbDurum.SelectedItem == null)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            int patientId = Convert.ToInt32(cbHasta.SelectedValue);
            int testTypeId = Convert.ToInt32(cbTestTuru.SelectedValue);
            string durum = cbDurum.SelectedItem.ToString();
            DateTime tarih = dtpTarih.Value;
            string sonuc = tbSonuc.Text;

            using (SqlConnection con = bag.baglan())
            {
                SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO Tests (patient_id, test_type_id, staff_id, test_date, status, result)
                    VALUES (@pid, @tid, @sid, @date, @status, @result)", con);

                cmd.Parameters.AddWithValue("@pid", patientId);
                cmd.Parameters.AddWithValue("@tid", testTypeId);
                cmd.Parameters.AddWithValue("@sid", staffId);
                cmd.Parameters.AddWithValue("@date", tarih);
                cmd.Parameters.AddWithValue("@status", durum);
                cmd.Parameters.AddWithValue("@result", string.IsNullOrWhiteSpace(sonuc) ? DBNull.Value : (object)sonuc);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Test başarıyla atandı.");
                this.Close();
            }
        }
    }
}
