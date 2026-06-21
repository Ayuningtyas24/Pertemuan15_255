using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CRUDMahasiswaADO
{
    public partial class Form2 : Form
    {
        DAL dbLogic = new DAL();

        private static string connectionString =
            @"Data Source=AYUNINGTYAS\AYUNINGTYAS;Initial Catalog=DBAkademikADO;Integrated Security=True";

        private SqlConnection conn;
        private SqlDataAdapter da;
        private DataTable dtMahasiswa;
        private DataTable dtProdi;

        string prodi { get; set; }
        DateTime tglmasuk { get; set; }

        public Form2()
        {
            InitializeComponent();
            conn = new SqlConnection(connectionString);
        }

        public Form2(string Prodi, DateTime TglMasuk)
        {
            InitializeComponent();
            conn = new SqlConnection(connectionString);

            this.prodi = Prodi;
            this.tglmasuk = TglMasuk;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "yyyy";
            dateTimePicker1.ShowUpDown = true;
            dateTimePicker1.MinDate = new DateTime(2000, 1, 1);
            dateTimePicker1.MaxDate = DateTime.Now;

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            button2.Enabled = false;

            LoadProdi();
        }

        private void LoadProdi()
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT namaprodi FROM programstudi",
                    conn);

                dtProdi = new DataTable();

                da = new SqlDataAdapter(cmd);
                da.Fill(dtProdi);

                comboBox1.DataSource = dtProdi;
                comboBox1.DisplayMember = "namaprodi";
                comboBox1.ValueMember = "namaprodi";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal load data prodi : " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "sp_Report",
                    conn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(
                    "@inProdi",
                    SqlDbType.VarChar,
                    50).Value = comboBox1.SelectedValue.ToString();

                cmd.Parameters.Add(
                    "@inTglMasuk",
                    SqlDbType.Int).Value = dateTimePicker1.Value.Year;

                da = new SqlDataAdapter(cmd);

                dtMahasiswa = new DataTable();

                da.Fill(dtMahasiswa);

                dataGridView1.DataSource = dtMahasiswa;

                if (dtMahasiswa.Rows.Count > 0)
                {
                    button2.Enabled = true;

                    MessageBox.Show(
                        "Data berhasil ditemukan",
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    button2.Enabled = false;

                    MessageBox.Show(
                        "Data tidak ditemukan",
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal load data : " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void btnCetak_Click(object sender, EventArgs e)
        {
            try
            {
                string prodiTerpilih =
                    comboBox1.SelectedValue != null
                    ? comboBox1.SelectedValue.ToString()
                    : "";

                DateTime tanggalTerpilih =
                    dateTimePicker1.Value;

                Report frm3 = new Report(
                    prodiTerpilih,
                    tanggalTerpilih);

                frm3.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                string detail = ex.Message;
                Exception inner = ex.InnerException;
                while (inner != null)
                {
                    detail += "\n\n--INNER--\n" + inner.Message;
                    inner = inner.InnerException;
                }
                MessageBox.Show(detail);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender,
            DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            btnCetak_Click(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            btnCari_Click(sender, e);
        }
    }
}
