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
    public partial class LoginForm : MaterialForm
    {
        public Form AcilacakForm { get; private set; }
        SQLBaglanti bag = new SQLBaglanti();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string email = tbEmail.Text;
            string passwordHash = HashPassword(tbSifre.Text);

            using (SqlConnection con = bag.baglan())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE email=@email AND password_hash=@password", con);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@password", passwordHash);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    int userId = Convert.ToInt32(dr["user_id"]);
                    string role = dr["role"].ToString();

                    dr.Close();

                    if (role == "admin")
                    {
                        AcilacakForm = new AdminDashboardForm();

                    }
                    else if (role == "staff")
                    {
                      
                        dr.Close();
                        SqlCommand staffCmd = new SqlCommand("SELECT staff_id FROM Staff WHERE user_id = @userId", con);
                        staffCmd.Parameters.AddWithValue("@userId", userId);
                        int staffId = Convert.ToInt32(staffCmd.ExecuteScalar());

                        AcilacakForm = new StaffPanelForm(staffId);

                    }
                    else if (role == "patient")
                    {
                        dr.Close();
                        SqlCommand patientCmd = new SqlCommand("SELECT patient_id FROM Patients WHERE user_id = @userId", con);
                        patientCmd.Parameters.AddWithValue("@userId", userId);
                        int patientId = Convert.ToInt32(patientCmd.ExecuteScalar());

                        AcilacakForm = new PatientDashboardForm(patientId);
                    }
                    this.Hide(); 
                    AcilacakForm.FormClosed += (s, args) => this.Show(); 
                    AcilacakForm.Show();
                }
                else
                {
                     MessageBox.Show("E-posta veya şifre yanlış!");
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

        private void llKayitOl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm register = new RegisterForm();
            register.Show();
            this.Hide();
        }

        

    }
    
}
