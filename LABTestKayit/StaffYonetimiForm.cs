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
    public partial class StaffYonetimiForm : MaterialForm
    {
        SQLBaglanti bag = new SQLBaglanti();
        public StaffYonetimiForm()
        {
            InitializeComponent();
        }

        private void StaffYonetimiForm_Load(object sender, EventArgs e)
        {
            StaffListele();
        }

        

        private void StaffListele()
        {
            using (SqlConnection con = bag.baglan())
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT u.user_id, u.first_name AS Ad, u.last_name AS Soyad, u.email AS Email, s.department AS Departman, s.phone AS Telefon
            FROM Users u
            JOIN Staff s ON u.user_id = s.user_id
            WHERE u.role = 'staff'", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvStaffList.DataSource = dt;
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

        private void btnEkle_Click_1(object sender, EventArgs e)
        {
            string hashedPassword = HashPassword(tbSifre.Text);

            using (SqlConnection con = bag.baglan())
            {
                
                SqlCommand cmd = new SqlCommand("INSERT INTO Users (first_name, last_name, email, password_hash, role) OUTPUT INSERTED.user_id VALUES (@ad, @soyad, @email, @sifre, @rol)", con);
                cmd.Parameters.AddWithValue("@ad", tbAd.Text);
                cmd.Parameters.AddWithValue("@soyad", tbSoyad.Text);
                cmd.Parameters.AddWithValue("@email", tbEmail.Text);
                cmd.Parameters.AddWithValue("@sifre", hashedPassword);
                cmd.Parameters.AddWithValue("@rol", "staff");

                try
                {
                    
                    int user_id = (int)cmd.ExecuteScalar();

                    
                    SqlCommand cmdStaff = new SqlCommand("INSERT INTO Staff (user_id, department, hire_date, phone, created_at, updated_at) VALUES (@user_id, @department, @hire_date, @phone, @created_at, @updated_at)", con);
                    cmdStaff.Parameters.AddWithValue("@user_id", user_id);
                    cmdStaff.Parameters.AddWithValue("@department", tbDepartment.Text); 
                    cmdStaff.Parameters.AddWithValue("@hire_date", DateTime.Now); 
                    cmdStaff.Parameters.AddWithValue("@phone", tbPhone.Text); 
                    cmdStaff.Parameters.AddWithValue("@created_at", DateTime.Now); 
                    cmdStaff.Parameters.AddWithValue("@updated_at", DateTime.Now); 

                    cmdStaff.ExecuteNonQuery();

                    
                    SqlCommand deletePatient = new SqlCommand("DELETE FROM Patients WHERE user_id = @user_id", con);
                    deletePatient.Parameters.AddWithValue("@user_id", user_id);
                    deletePatient.ExecuteNonQuery();

                    MessageBox.Show("Staff başarıyla eklendi!");
                    StaffListele();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void btnSil_Click_1(object sender, EventArgs e)
        {
            if (dgvStaffList.SelectedRows.Count > 0)
            {
                int user_id = Convert.ToInt32(dgvStaffList.SelectedRows[0].Cells["user_id"].Value);
                using (SqlConnection con = bag.baglan())
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE user_id=@user_id", con);
                    cmd.Parameters.AddWithValue("@user_id", user_id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Staff silindi.");
                StaffListele();
            }
            else
            {
                MessageBox.Show("Lütfen bir kayıt seçin.");
            }
        }
    }
}
