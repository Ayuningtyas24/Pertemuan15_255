using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CRUDMahasiswaADO
{
    public partial class Dashboard : Form
    {
        DAL dbLogic = new DAL();
        bool isInitializing = true;
        DataTable dt;
        int button = 0;

        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            try
            {
                dtpTanggalMasuk.MinDate = new DateTime(2000, 1, 1);
                dtpTanggalMasuk.Format = DateTimePickerFormat.Custom;
                dtpTanggalMasuk.CustomFormat = "yyyy";
                dtpTanggalMasuk.ShowUpDown = true;
                dtpTanggalMasuk.MaxDate = DateTime.Now;

                cmbTipe.DropDownStyle = ComboBoxStyle.DropDownList;
                var items = new List<KeyValuePair<string, SeriesChartType>>
                {
                    new KeyValuePair<string, SeriesChartType>("Kolom", SeriesChartType.Column),
                    new KeyValuePair<string, SeriesChartType>("Pie", SeriesChartType.Pie)
                };

                isInitializing = true;
                cmbTipe.DataSource = items;
                cmbTipe.DisplayMember = "Key";
                cmbTipe.ValueMember = "Value";
                cmbTipe.SelectedIndex = 0;
                isInitializing = false;

                loadDataChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat memuat form: " + ex.Message);
            }
        }
    }
}