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
    public partial class PatientDashboardForm : MaterialForm
    {
        
        private int userId;
        SQLBaglanti bag = new SQLBaglanti();

        public PatientDashboardForm(int id)
        {
            InitializeComponent();
            //this.FormClosed += PatientDashboardForm_FormClosed;
            userId = id;
        }
        
        private void PatientDashboardForm_Load(object sender, EventArgs e)
        {
            //MessageBox.Show("userId: " + userId);
            TestGecmisiYukle();
        }

        private void TestGecmisiYukle()
        {
            using (SqlConnection con = bag.baglan())
            {
                
                SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT 
                    tt.name AS 'Test Türü',
                    t.test_date AS 'Tarih',
                    t.status AS 'Durum',
                    t.result AS 'Sonuç',
                    tt.min_value,
                    tt.max_value
                FROM Tests t
                JOIN Patients p ON t.patient_id = p.patient_id
                JOIN Users u ON p.user_id = u.user_id
                JOIN TestTypes tt ON t.test_type_id = tt.test_type_id
                WHERE p.patient_id = @patient_id", con);

                da.SelectCommand.Parameters.AddWithValue("@patient_id", userId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                //MessageBox.Show("Satır sayısı: " + dt.Rows.Count);
                dgvTestGecmisi.DataSource = dt;
               
            }

        }

        private void dgvTestGecmisi_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvTestGecmisi.Columns[e.ColumnIndex].HeaderText == "Sonuç")
            {
                double sonuc;
                if (e.Value != null && double.TryParse(e.Value.ToString(), out sonuc))
                {
                   
                    var row = dgvTestGecmisi.Rows[e.RowIndex];
                    double min = 0, max = 0;

                    if (double.TryParse(row.Cells["min_value"].Value?.ToString(), out double tempMin))
                        min = tempMin;
                    if (double.TryParse(row.Cells["max_value"].Value?.ToString(), out double tempMax))
                        max = tempMax;

                    if (sonuc >= min && sonuc <= max)
                    {
                        e.CellStyle.ForeColor = Color.Green;
                        e.CellStyle.Font = new Font(e.CellStyle.Font, FontStyle.Bold);
                    }
                    else
                    {
                        e.CellStyle.ForeColor = Color.Red;
                        e.CellStyle.Font = new Font(e.CellStyle.Font, FontStyle.Bold);
                    }
                }
            }
        }

        private void PatientDashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            /*LoginForm login = new LoginForm();
            login.Show();*/
        }
    }
}
