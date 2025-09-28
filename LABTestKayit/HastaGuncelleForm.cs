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
    public partial class HastaGuncelleForm : MaterialForm
    {
        SQLBaglanti bag = new SQLBaglanti();
        private int userId;

        public HastaGuncelleForm(int userId, string ad, string soyad, string email)
        {
            InitializeComponent();
            this.userId = userId;

            txtAd.Text = ad;
            txtSoyad.Text = soyad;
            txtEmail.Text = email;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = bag.baglan())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Users SET first_name = @ad, last_name = @soyad, email = @mail WHERE user_id = @id", con);
                cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                cmd.Parameters.AddWithValue("@mail", txtEmail.Text);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Hasta bilgileri güncellendi.");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
    
}
