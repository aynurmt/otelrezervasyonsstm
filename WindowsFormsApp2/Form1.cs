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


namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        
        private void btnkaydet_TextChanged(object sender, EventArgs e)
        {
           


        }

        private void btnkaydet_Click(object sender, EventArgs e)
        {
            string baglantistr = "Server=.;Database=OtelRezervasyon;User Id:aynur";
            string strsorgu = "INSERT INTO Musteriler (Ad, Soyad, Email, Telefon) " +
            "VALUES (@vmusteriad, @vmusterisoyad, @vmusteriemail, @vmusteritelefon)";

            SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=OtelRezervasyonDB;Integrated Security=True;");

            conn.Open();
            SqlCommand komut = new SqlCommand(strsorgu, conn);


            komut.Parameters.AddWithValue("@vmusteriad", txtadgiriş.Text);
            komut.Parameters.AddWithValue("@vmusterisoyad", txtsoyadgiriş.Text);
            komut.Parameters.AddWithValue("@vmusteriemail", txtmailgiriş.Text);
            komut.Parameters.AddWithValue("@vmusteritelefon", txttelefongiriş.Text);
            komut.ExecuteNonQuery();
            conn.Close();
        }

        private void btnara_Click(object sender, EventArgs e)
        {
            string baglantistr = "Data Source=.;Initial Catalog=OtelRezervasyonDB;Integrated Security=True;";
            string strsorgu = "SELECT * FROM Musteriler WHERE Email = @vmusteriemail";
            SqlConnection conn = new SqlConnection(baglantistr);
            conn.Open();
            SqlCommand komut = new SqlCommand(strsorgu, conn);
            komut.Parameters.AddWithValue("@vmusteriemail", txtmailgiriş.Text);
            SqlDataReader reader = komut.ExecuteReader();
            reader.Read();
            txtadgiriş.Text = reader["Ad"].ToString();
            txtsoyadgiriş.Text = reader["Soyad"].ToString();
            txtmailgiriş.Text = reader["Email"].ToString();
            txttelefongiriş.Text = reader["Telefon"].ToString();
            conn.Close();
        }

        private void btngüncelle_Click(object sender, EventArgs e)
        {
            string baglantistr = "Data Source=.;Initial Catalog=OtelRezervasyonDB;Integrated Security=True;";
            string strsorgu = "UPDATE Musteriler SET Ad = @vmusteriad, Soyad = @vmusterisoyad, Email = @vmusteriemail, Telefon = @vmusteritelefon WHERE Email = @vmusteriemail";
            SqlConnection conn = new SqlConnection(baglantistr);
            conn.Open();
            SqlCommand komut = new SqlCommand(strsorgu, conn);
            komut.Parameters.AddWithValue("@vmusteriad", txtadgiriş.Text);
            komut.Parameters.AddWithValue("@vmusterisoyad", txtsoyadgiriş.Text);
            komut.Parameters.AddWithValue("@vmusteriemail", txtmailgiriş.Text);
            komut.Parameters.AddWithValue("@vmusteritelefon", txttelefongiriş.Text);
            komut.ExecuteNonQuery();
            conn.Close();
        }

        private void btnsil_Click(object sender, EventArgs e)
        {
            string baglantistr = "Data Source=.;Initial Catalog=OtelRezervasyonDB;Integrated Security=True;";
            string strsorgu = "DELETE FROM Musteriler WHERE Email = @vmusteriemail";
            SqlConnection conn = new SqlConnection(baglantistr);
            conn.Open();
            SqlCommand komut = new SqlCommand(strsorgu, conn);
            komut.Parameters.AddWithValue("@vmusteriemail", txtmailgiriş.Text);
            komut.ExecuteNonQuery();
            conn.Close();
        }
    }
}