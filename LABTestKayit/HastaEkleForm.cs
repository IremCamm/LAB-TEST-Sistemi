using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace LABTestKayit
{
    public partial class HastaEkleForm : MaterialForm
    {
        SQLBaglanti bag = new SQLBaglanti();
        public HastaEkleForm()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string hashedPassword = HashPassword("123456");

            using (SqlConnection con = bag.baglan())
            {
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    
                    SqlCommand cmd = new SqlCommand(@"
                INSERT INTO Users (first_name, last_name, email, password_hash, role, created_at, updated_at)
                VALUES (@ad, @soyad, @email, @sifre, @rol, @created_at, @updated_at);
                SELECT SCOPE_IDENTITY();", con, tran);
                    cmd.Parameters.AddWithValue("@ad", tbAd.Text);
                    cmd.Parameters.AddWithValue("@soyad", tbSoyad.Text);
                    cmd.Parameters.AddWithValue("@email", tbEmail.Text);
                    cmd.Parameters.AddWithValue("@sifre", hashedPassword);
                    cmd.Parameters.AddWithValue("@rol", "patient");
                    cmd.Parameters.AddWithValue("@created_at", DateTime.Now);
                    cmd.Parameters.AddWithValue("@updated_at", DateTime.Now);

                    int userId = Convert.ToInt32(cmd.ExecuteScalar());

                   
                    SqlCommand cmdPatient = new SqlCommand(@"
                INSERT INTO Patients (user_id, date_of_birth, gender, phone, tc_no, created_at, updated_at)
                VALUES (@user_id, @dob, @gender, @phone, @tc_no, @created_at, @updated_at);", con, tran);
                    cmdPatient.Parameters.AddWithValue("@user_id", userId);
                    cmdPatient.Parameters.AddWithValue("@dob", dtDogumTarihi.Value);
                    cmdPatient.Parameters.AddWithValue("@gender", cbCinsiyet.SelectedItem.ToString());
                    cmdPatient.Parameters.AddWithValue("@phone", tbPhone.Text);
                    cmdPatient.Parameters.AddWithValue("@tc_no", tbTc.Text);
                    cmdPatient.Parameters.AddWithValue("@created_at", DateTime.Now);
                    cmdPatient.Parameters.AddWithValue("@updated_at", DateTime.Now);

                    cmdPatient.ExecuteNonQuery();

                    tran.Commit();

                    MessageBox.Show("Hasta başarıyla eklendi.");
                    this.Close();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}
