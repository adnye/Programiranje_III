using Microsoft.Reporting.WinForms;
using System.Data;

namespace Studentska.WinApp.Izvjestaji
{
    public partial class frmIzvjestaji : Form
    {
        // KORAK 1: Naša ladica
        private DataTable? _podaci;

        // KORAK 2: Konstruktor koji sada prima tabelu u zagradi
        public frmIzvjestaji(DataTable podaci = null)
        {
            InitializeComponent();

            // Ako su podaci stigli sa forme za pretragu, uzmi njih
            if (podaci != null)
            {
                _podaci = podaci;
            }
            else
            {
                // Ako se otvara sa početne forme (null), pravimo tabelu sa definisanim kolonama
                _podaci = new DataTable();
                _podaci.Columns.Add("Rb");
                _podaci.Columns.Add("Student");
                _podaci.Columns.Add("Kompanija");
                _podaci.Columns.Add("Status");
                _podaci.Columns.Add("DatumPromjene");
            }

            reportViewer1.LocalReport.ReportEmbeddedResource =
                "Studentska.WinApp.Izvjestaji.rptStudentiUplate.rdlc";
        }

        // KORAK 3: Load metoda koja povezuje i crta
        private void frmIzvjestaji_Load(object sender, EventArgs e)
        {
            reportViewer1.LocalReport.DataSources.Clear();

            // Spajamo podatke sa imenom "DataSet1" sa papira
            ReportDataSource rds = new ReportDataSource("DataSet1", _podaci);
            reportViewer1.LocalReport.DataSources.Add(rds);

            reportViewer1.RefreshReport();
        }
    }
}
