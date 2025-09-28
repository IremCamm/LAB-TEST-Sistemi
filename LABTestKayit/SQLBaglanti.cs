using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABTestKayit
{
    internal class SQLBaglanti
    {
        public SqlConnection baglan()
        {
            SqlConnection baglanti = new SqlConnection("Server=LENOVOIDEAPAD\\SQLEXPRESS; Database=labTestKayit; Uid=sa; Pwd=123456");
            baglanti.Open();
            SqlConnection.ClearPool(baglanti);
            return baglanti;


        }
    }
}
