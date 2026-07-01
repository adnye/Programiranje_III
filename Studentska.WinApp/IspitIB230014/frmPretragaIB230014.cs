using Studentska.Data.IspitIB230014;
using Studentska.Servis.IspitIB230014;
using Studentska.WinApp.Izvjestaji;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Studentska.WinApp.IspitIB230014
{
    public partial class frmPretragaIB230014 : Form
    {
        StatusIB230014Servis _statusServis = new();
        StudentiPraksaIB230014Servis _studentPraksaServis = new();
        public frmPretragaIB230014()
        {
            InitializeComponent();
        }

        private void frmPretragaIB230014_Load(object sender, EventArgs e)
        {
            ucitajPodatke_cmbStatusZahtjeva();
            ucitajPodatke_dgvPodaci();
        }

        private void ucitajPodatke_dgvPodaci()
        {
            var sviPodaci = _studentPraksaServis.getAllStudentiPrakse();
            setPodatkeUdgvPodaci();
        }

        private void setPodatkeUdgvPodaci(List<StudentiPraksaIB230014> podaci = null)
        {
            if (podaci != null)
            {
                dgvPodaci.DataSource = podaci.Select(x => new
                {
                    ID = x.Id,
                    Student = x.Student.ToString(),
                    Kompanija = x.Kompanija.Naziv,
                    Grad = x.Kompanija.Grad.Naziv,
                    StatusZahtjeva = x.Status.Naziv,
                    DatumPromjene = x.DatumPromjeneStatusa?.ToString("dd-MM-yyyy")
                }).ToList();
            }
        }

        private void ucitajPodatke_cmbStatusZahtjeva()
        {
            var statusi = _statusServis.getAllStatuse();

            var dummyStavka = new StatusIB230014
            {
                Id = 0,
                Naziv = "Odaberite status zahtjeva"
            };

            statusi.Insert(0, dummyStavka);

            cmbStatusZahtjeva.DataSource = statusi;
            cmbStatusZahtjeva.SelectedIndex = 0;
        }
        private void filtrirajPodatke()
        {
            var filtriraniPodaci = _studentPraksaServis.getFiltriranePodatke(txtPretraga.Text, cmbStatusZahtjeva.SelectedIndex);
            setPodatkeUdgvPodaci(filtriraniPodaci);
        }
        private void txtPretraga_TextChanged(object sender, EventArgs e)
        {
            filtrirajPodatke();
        }

        private void cmbStatusZahtjeva_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtrirajPodatke();
        }

        private void dgvPodaci_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPodaci.Columns[e.ColumnIndex].Name == "Obrisi")
            {
                var zapisId = (int)dgvPodaci.Rows[e.RowIndex].Cells["ID"].Value;

                try
                {
                    _studentPraksaServis.ObisiZapis(zapisId);
                    MessageBox.Show("Zapis uspjesno obrisan!");
                }
                catch (Exception message)
                {
                    MessageBox.Show("Greska" + message);
                }
            }
            filtrirajPodatke();
        }

        private void btnNovaKompanija_Click(object sender, EventArgs e)
        {
            var frm = new frmKompanijeAddIB230014();
            frm.ShowDialog();
        }

        private void btnNovaPraksa_Click(object sender, EventArgs e)
        {
            var frm = new frmPraksaAddEditIB230014();
            frm.ShowDialog();
            filtrirajPodatke();
        }

        private void dgvPodaci_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var praksaId = (int)dgvPodaci.Rows[e.RowIndex].Cells["ID"].Value;
                var praksa = _studentPraksaServis.GetById(praksaId);

                var frm = new frmPraksaAddEditIB230014(praksa);
                frm.ShowDialog();
            }
            filtrirajPodatke();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Rb");
            dt.Columns.Add("Student");
            dt.Columns.Add("Kompanija");
            dt.Columns.Add("Status");
            dt.Columns.Add("DatumPromjene");

            int brojac = 1; 

            foreach (DataGridViewRow row in dgvPodaci.Rows)
            {
                // Ovaj red preskače onaj prazni, zadnji red u tabeli ako je uključen add-new-row
                if (row.IsNewRow) continue;

                // 1. Čitamo podatke iz ćelija tog trenutnog reda
                // PAŽNJA: Unutar [" "] upiši tačne nazive kolona iz tvog DataGridView-a!
                string student = row.Cells["Student"].Value?.ToString() ?? "";
                string kompanija = row.Cells["Kompanija"].Value?.ToString() ?? "";
                string status = row.Cells["StatusZahtjeva"].Value?.ToString() ?? "";
                string datum = row.Cells["DatumPromjene"].Value?.ToString() ?? "";

                // 3. Ubacujemo sve ove podatke kao novi red u našu tabelu u memoriji
                dt.Rows.Add(brojac.ToString(), student, kompanija, status, datum);

                brojac++; 

            }

            frmIzvjestaji forma = new frmIzvjestaji(dt);
            forma.ShowDialog();
        }
    }
}
