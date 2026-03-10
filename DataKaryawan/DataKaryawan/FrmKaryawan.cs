using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;

namespace DataKaryawan
{
    public partial class FrmKaryawan : Form
    {
        MySqlConnection koneksi;
        MySqlDataAdapter adapter;
        MySqlCommand perintah;
        DataSet ds = new DataSet();
        string alamat, query;
        public FrmKaryawan()
        {
            InitializeComponent();

            alamat = "server=localhost;database=db_karyawan;uid=root;pwd=;";
            koneksi = new MySqlConnection(alamat);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                query = "select * from data_karyawan where nik='" + txtNik.Text + "'";

                ds.Clear();
                koneksi.Open();

                perintah = new MySqlCommand(query, koneksi);
                adapter = new MySqlDataAdapter(perintah);
                adapter.Fill(ds);

                koneksi.Close();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    txtNama.Text = ds.Tables[0].Rows[0]["nama"].ToString();

                    string file = ds.Tables[0].Rows[0]["foto"].ToString();
                    string path = @"C:\foto_karyawan\" + file;

                    if (File.Exists(path))
                    {
                        pictureBox1.ImageLocation = path;
                        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    else
                    {
                        MessageBox.Show("Foto tidak ditemukan di: " + path);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FrmKaryawan_Load(object sender, EventArgs e)
        {
            try
            {
                query = "select * from data_karyawan";

                ds.Clear();
                koneksi.Open();

                perintah = new MySqlCommand(query, koneksi);
                adapter = new MySqlDataAdapter(perintah);
                adapter.Fill(ds);

                dataGridView1.DataSource = ds.Tables[0];

                koneksi.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
