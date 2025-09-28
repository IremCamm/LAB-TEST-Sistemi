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
    public partial class RegisterForm : MaterialForm
    {
        SQLBaglanti bag = new SQLBaglanti();
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbAd.Text) ||
                string.IsNullOrWhiteSpace(tbSoyad.Text) ||
                string.IsNullOrWhiteSpace(tbEmail.Text) ||
                string.IsNullOrWhiteSpace(tbSifre.Text) ||
                string.IsNullOrWhiteSpace(tbSifreTekrar.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz!");
                return;
            }

            if (tbSifre.Text != tbSifreTekrar.Text)
            {
                MessageBox.Show("Şifreler uyuşmuyor!");
                return;
            }

            string hashedPassword = HashPassword(tbSifre.Text);

            using (SqlConnection con = bag.baglan())
            {
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    
                    SqlCommand cmd = new SqlCommand(@"
                INSERT INTO Users (first_name, last_name, email, password_hash, role)
                VALUES (@ad, @soyad, @email, @sifre, @rol);
                SELECT SCOPE_IDENTITY();", con, tran);
                    cmd.Parameters.AddWithValue("@ad", tbAd.Text);
                    cmd.Parameters.AddWithValue("@soyad", tbSoyad.Text);
                    cmd.Parameters.AddWithValue("@email", tbEmail.Text);
                    cmd.Parameters.AddWithValue("@sifre", hashedPassword);
                    cmd.Parameters.AddWithValue("@rol", "patient");

                    
                    int userId = Convert.ToInt32(cmd.ExecuteScalar());

                    SqlCommand cmdPatient = new SqlCommand(@"
                    INSERT INTO Patients (user_id, gender, created_at, updated_at)
                    VALUES (@user_id, @gender, @created_at, @updated_at);", con, tran);
                    cmdPatient.Parameters.AddWithValue("@user_id", userId);
                    cmdPatient.Parameters.AddWithValue("@gender", cbGender.SelectedItem.ToString());
                    cmdPatient.Parameters.AddWithValue("@created_at", DateTime.Now);
                    cmdPatient.Parameters.AddWithValue("@updated_at", DateTime.Now);
                    cmdPatient.ExecuteNonQuery();
                    

                    tran.Commit();

                    MessageBox.Show("Kayıt başarıyla tamamlandı!");
                    LoginForm login = new LoginForm();
                    login.Show();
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

        private void llGirisYap_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();

        }
    }
    
}
