using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin.Controls;
using LiveCharts;
using LiveCharts.Wpf;
using System.Windows.Media;
using System.Data.SqlClient;

namespace LABTestKayit
{
    public partial class AdminDashboardForm : MaterialForm
    {
        public AdminDashboardForm()
        {
            InitializeComponent();
            //this.FormClosed += AdminDashboardForm_FormClosed;
        }

        private void btnTestTuruYonetimi_Click_1(object sender, EventArgs e)
        {
            TestTuruForm testForm = new TestTuruForm();
            testForm.ShowDialog();
        }

        private void btnStaffYonetimi_Click(object sender, EventArgs e)
        {
            StaffYonetimiForm staffForm = new StaffYonetimiForm();
            staffForm.ShowDialog();
        }

        private void btnHastaListesi_Click(object sender, EventArgs e)
        {
            HastaListesiForm hastaForm = new HastaListesiForm();
            hastaForm.ShowDialog();
        }

        private void btnTestSonuclari_Click(object sender, EventArgs e)
        {
            TestSonucForm form = new TestSonucForm(0, 0); 
            form.ShowDialog();
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            GrafikYukle();
            AylikTestGrafikYukle();
        }
        private void GrafikYukle()
        {
            Dictionary<string, int> durumlar = new Dictionary<string, int>
            {
                { "Beklemede", 0 },
                { "Yapılıyor", 0 },
                { "Tamamlandı", 0 },
                { "İptal", 0 }
            };

            using (SqlConnection con = new SQLBaglanti().baglan())
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT status, COUNT(*) AS adet
            FROM Tests
            GROUP BY status", con);

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    string durum = dr["status"].ToString();
                    int adet = Convert.ToInt32(dr["adet"]);
                    if (durumlar.ContainsKey(durum))
                        durumlar[durum] = adet;
                }
            }

            pieChart1.Series = new SeriesCollection();

            foreach (var kvp in durumlar)
            {
                pieChart1.Series.Add(new PieSeries
                {
                    Title = kvp.Key,
                    Values = new ChartValues<int> { kvp.Value },
                    DataLabels = true
                });
            }

            pieChart1.LegendLocation = LegendLocation.Right;
        }
        private void AylikTestGrafikYukle()
        {
            Dictionary<string, int> aylikVeri = new Dictionary<string, int>();

            using (SqlConnection con = new SQLBaglanti().baglan())
            {
                SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    FORMAT(test_date, 'yyyy-MM') AS Ay, 
                    COUNT(*) AS Adet
                FROM Tests
                GROUP BY FORMAT(test_date, 'yyyy-MM')
                ORDER BY Ay", con);

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    string ay = dr["Ay"].ToString(); 
                    int adet = Convert.ToInt32(dr["Adet"]);
                    aylikVeri[ay] = adet;
                }
            }

                    cartesianChart1.Series = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Test Sayısı",
                    Values = new ChartValues<int>(aylikVeri.Values)
                }
            };

            cartesianChart1.AxisX.Clear();
            cartesianChart1.AxisX.Add(new Axis
            {
                Title = "Ay",
                Labels = aylikVeri.Keys.ToList()
            });

            cartesianChart1.AxisY.Clear();
            cartesianChart1.AxisY.Add(new Axis
            {
                Title = "Test Adedi"
            });
        }

        private void AdminDashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            /*LoginForm login = new LoginForm();
            login.Show();*/
        }
    }
}
