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
    public partial class StaffPanelForm : MaterialForm
    {
        private int staffId;
        SQLBaglanti bag = new SQLBaglanti();

        public StaffPanelForm(int id)
        {
            InitializeComponent();
            //this.FormClosed += StaffPanelForm_FormClosed;
            staffId = id;
        }

        private void StaffPanelForm_Load(object sender, EventArgs e)
        {
            TestleriListele();
        }

        private void TestleriListele()
        {
            using (SqlConnection con = bag.baglan())
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT t.test_id, 
                       u.first_name + ' ' + u.last_name AS 'Hasta Adı',
                       tt.name AS 'Test Türü',
                       t.test_date AS 'Tarih',
                       t.status AS 'Durum',
                       t.result AS 'Sonuç'
                FROM Tests t
                JOIN Patients p ON t.patient_id = p.patient_id
                JOIN Users u ON p.user_id = u.user_id
                JOIN TestTypes tt ON t.test_type_id = tt.test_type_id
                WHERE t.staff_id = @staff_id", con);

                da.SelectCommand.Parameters.AddWithValue("@staff_id", staffId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTestler.DataSource = dt;

                if (dgvTestler.Columns.Contains("test_id"))
                    dgvTestler.Columns["test_id"].Visible = false;
            }
        }

        private void btnSonucGir_Click(object sender, EventArgs e)
        {
            if (dgvTestler.CurrentRow != null)
            {
                int testId = Convert.ToInt32(dgvTestler.CurrentRow.Cells["test_id"].Value);
                TestSonucForm sonucForm = new TestSonucForm(staffId, testId);
                sonucForm.ShowDialog();
                TestleriListele(); 
            }
            else
            {
                MessageBox.Show("Lütfen bir test seçin.");
            }
        }

        private void BtnHastaEkle_Click(object sender, EventArgs e)
        {
            HastaEkleForm hastaForm = new HastaEkleForm();
            hastaForm.ShowDialog();
            TestleriListele();
        }

        private void BtnTestEkle_Click(object sender, EventArgs e)
        {
            TestAtaForm form = new TestAtaForm(staffId);
            form.ShowDialog();
            TestleriListele();
        }

        private void StaffPanelForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            /*LoginForm login = new LoginForm();
            login.Show();*/
        }
    }
}
