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
    public partial class TestSonucForm : MaterialForm
    {
        private int staffId;
        private int testId;
        SQLBaglanti bag = new SQLBaglanti();

        public TestSonucForm(int staffId, int testId)
        {
            InitializeComponent();
            this.staffId = staffId;
            this.testId = testId;
        }
        
        private void TestSonucForm_Load(object sender, EventArgs e)
        {
            LoadTests();
            cbDurum.Items.Add(new ComboboxItem("Tamamlandı", "Tamamlandı"));
            cbDurum.Items.Add(new ComboboxItem("İptal Edildi", "İptal"));
            cbDurum.Items.Add(new ComboboxItem("Yapılıyor", "Yapılıyor"));
            cbDurum.Items.Add(new ComboboxItem("Beklemede", "Beklemede"));
        }

        private void LoadTests()
        {
            using (SqlConnection con = bag.baglan())
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT 
                    t.test_id, 
                    u.first_name + ' ' + u.last_name AS 'Hasta', 
                    tt.name AS 'Test Türü',
                    t.result AS 'Sonuç',
                    t.status AS 'Durum',
                    t.updated_at AS 'Güncellenme Tarihi'
                FROM Tests t
                JOIN Patients p ON t.patient_id = p.patient_id
                JOIN Users u ON p.user_id = u.user_id
                JOIN TestTypes tt ON t.test_type_id = tt.test_type_id", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }

            
            if (!dataGridView1.Columns.Contains("Durum")) return;

            var statusColumn = new DataGridViewComboBoxColumn
            {
                DataPropertyName = "Durum",
                HeaderText = "Durum",
                Name = "Durum",
                DataSource = new string[] { "Tamamlandı", "İptal", "Yapılıyor", "Beklemede" },
                DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
            };

            int index = dataGridView1.Columns["Durum"].Index;
            dataGridView1.Columns.Remove("Durum");
            dataGridView1.Columns.Insert(index, statusColumn);
        }


        private void btnKaydet_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int testId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["test_id"].Value);

               
                string yeniSonuc = txtSonuc.Text;
                string yeniDurum = (cbDurum.SelectedItem as ComboboxItem)?.Value.ToString();


                dataGridView1.CurrentRow.Cells["Sonuç"].Value = yeniSonuc;
                dataGridView1.CurrentRow.Cells["Durum"].Value = yeniDurum;

               
                using (SqlConnection con = bag.baglan())
                {
                    SqlCommand cmd = new SqlCommand(@"
                    UPDATE Tests 
                    SET result = @result, status = @status, updated_at = @updated_at
                    WHERE test_id = @test_id", con);

                    cmd.Parameters.AddWithValue("@result", yeniSonuc);
                    cmd.Parameters.AddWithValue("@status", yeniDurum);
                    cmd.Parameters.AddWithValue("@updated_at", DateTime.Now);
                    cmd.Parameters.AddWithValue("@test_id", testId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Test sonucu güncellendi.");
                }

               
                LoadTests();
            }
            else
            {
                MessageBox.Show("Lütfen güncellenecek bir test seçin.");
            }
        }
    }
}
