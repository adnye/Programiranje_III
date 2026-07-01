using DocumentFormat.OpenXml.Office2010.Excel;
using Studentska.Data.Entiteti;
using Studentska.Data.IspitIB230014;
using Studentska.Servis.IspitIB230014;
using Studentska.Servis.Servisi;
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
    public partial class frmPraksaAddEditIB230014 : Form
    {
        StatusIB230014Servis _statusServis = new();

        StudentiPraksaIB230014? _praksa;
        StudentServis _studentServis = new();
        KompanijeIB230014Servis _kompanijeServis = new();
        StudentiPraksaIB230014Servis _studentPraksaServis = new();

        public frmPraksaAddEditIB230014(StudentiPraksaIB230014 praksa = null)
        {
            InitializeComponent();
            _praksa = praksa;
        }

        private void frmPraksaAddEditIB230014_Load(object sender, EventArgs e)
        {
            ucitajPodatke();
            if (_praksa == null)
            {
                cmbStatusZahtjeva.Enabled = false;
                cmbStatusZahtjeva.SelectedIndex = 0;
            }
            else
            {
                cmbStatusZahtjeva.Enabled = true;

                cmbStudent.SelectedValue = _praksa.StudentId;
                cmbKompanija.SelectedValue = _praksa.KompanijaId;
                cmbStatusZahtjeva.SelectedValue = _praksa.StatusId;
                dtpDatumPrijave.Value = _praksa.DatumPrijave;
            }
        }

        private void ucitajPodatke()
        {
            cmbStudent.DataSource = _studentServis.GetAll();
            cmbStudent.ValueMember = "Id";
            cmbStudent.DisplayMember = "StudentInfo";

            cmbKompanija.DataSource = _kompanijeServis.getAktivne();
            cmbKompanija.ValueMember = "Id";
            cmbKompanija.DisplayMember = "Naziv";

            cmbStatusZahtjeva.DataSource = _statusServis.GetAll();
            cmbStatusZahtjeva.ValueMember = "Id";
            cmbStatusZahtjeva.DisplayMember = "Naziv";
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (ValidnaPolja())
            {
                if (_praksa == null)
                {
                    var novaPraksa = new StudentiPraksaIB230014
                    {
                        StudentId = (int)cmbStudent.SelectedValue,
                        KompanijaId = (int)cmbKompanija.SelectedValue,
                        DatumPrijave = DateTime.Now,
                        StatusId = (int)cmbStatusZahtjeva.SelectedValue,
                        DatumPromjeneStatusa = null
                    };
                    _studentPraksaServis.Add(novaPraksa);
                    MessageBox.Show("Uspjesno dodata nova praksa");
                }
                else
                {
                    _praksa.StudentId = (int)cmbStudent.SelectedValue;
                    _praksa.KompanijaId = (int)cmbKompanija.SelectedValue;
                    var status = (int)cmbStatusZahtjeva.SelectedValue;
                    if (status != _praksa.StatusId)
                    {
                        _praksa.DatumPromjeneStatusa = DateTime.Now;
                    }
                    _praksa.StatusId = status;

                    _studentPraksaServis.Update(_praksa);
                    MessageBox.Show("Uspjesno ažurirana praksa!");
                }
            }
        }

        private bool ValidnaPolja()
        {
            var studentId = (int)cmbStudent.SelectedValue;
            var kompanija = (KompanijeIB230014)cmbKompanija.SelectedItem;
            var noviStatus = (StatusIB230014)cmbStatusZahtjeva.SelectedItem;

            var svePrakse = _studentPraksaServis.getAllStudentiPrakse();

            //1. Sva obavezna polja
            // -----------------------------------------------------------------------
            // TAČKA C: "Prije spašavanja podataka izvršiti potrebne validacije (sva polja su obavezna)"
            // -----------------------------------------------------------------------
            if (!Helpers.Validator.ValidanUnos(cmbStudent, err, "Obavezan unos") ||
                !Helpers.Validator.ValidanUnos(cmbKompanija, err, "Obavezan unos") ||
                !Helpers.Validator.ValidanUnos(cmbStatusZahtjeva, err, "Obavezan unos"))
            {
                return false;
            }

            // -----------------------------------------------------------------------
            // TAČKA C (drugi dio): "Onemogućiti da broj prihvaćenih zahtjeva za praksu prelazi maksimalan broj..."
            // Znači: Ako odobravamo praksu (PRIHVACENA), prebroj i provjeri kapacitet.
            // -----------------------------------------------------------------------
            var brojPrihvacenih = svePrakse.Count(x =>
                x.KompanijaId == kompanija.Id &&
                x.Status.Naziv.ToUpper() == "PRIHVACENA" &&
                (_praksa == null || x.Id != _praksa.Id));

            if (noviStatus.Naziv.ToUpper() == "PRIHVACENA" && brojPrihvacenih >= kompanija.MaksimalanBrojStudenata)
            {
                MessageBox.Show("Novi zahtjevi se mogu prihvatiti tek nakon što se za nekog od studenata koji su trenutno prihvaćeni promijeni status u REALIZOVANA.");
                return false;
            }

            // -----------------------------------------------------------------------
            // TAČKA D (prvi dio): "Jedan student ne može imati više zahtjeva prema istoj kompaniji..."
            // -----------------------------------------------------------------------
            var duplikat = svePrakse.Any(x =>
                x.StudentId == studentId &&
                x.KompanijaId == kompanija.Id &&
                (_praksa == null || x.Id != _praksa.Id));

            if (duplikat)
            {
                MessageBox.Show("Ovaj student već ima zahtjev prema odabranoj kompaniji!");
                return false;
            }

            // -----------------------------------------------------------------------
            // TAČKA D (drugi dio): "...a niti više prihvaćenih praksi."
            // Znači: Ako je NOVI status "PRIHVACENA", provjeri ima li već neku drugu PRIHVAĆENU u bazi.
            // -----------------------------------------------------------------------
            var vecPrihvacena = svePrakse.Any(x =>
                x.StudentId == studentId &&
                x.Status.Naziv.ToUpper() == "PRIHVACENA" &&
                (_praksa == null || x.Id != _praksa.Id));

            if (noviStatus.Naziv.ToUpper() == "PRIHVACENA" && vecPrihvacena)
            {
                MessageBox.Show("Student već ima jednu prihvaćenu praksu!");
                return false;
            }

            // -----------------------------------------------------------------------
            // TAČKA D (treći dio): "Tek nakon realizacije jedne prakse, omogućiti kreiranje novog zahtjeva..."
            // Znači: Pri kreiranju novog (_praksa == null), student ne smije imati drugu praksu koja je u toku (PODNESENA ili PRIHVACENA)
            // -----------------------------------------------------------------------
            var imaAktivnuPraksuUToku = svePrakse.Any(x =>
                x.StudentId == studentId &&
                (x.Status.Naziv.ToUpper() == "PODNESENA" || x.Status.Naziv.ToUpper() == "PRIHVACENA"));

            if (_praksa == null && imaAktivnuPraksuUToku)
            {
                MessageBox.Show("Student ne može kreirati novi zahtjev sve dok trenutna praksa ne bude odobrena i realizovana (ili odbijena)!");
                return false;
            }
            return true;
        }

        private void btnGenerisiZahtjeve_Click(object sender, EventArgs e)
        {
            // 1. Validacija: Provjeri da li je student odabran
            if (cmbStudent.SelectedValue == null)
            {
                MessageBox.Show("Molimo odaberite studenta!");
                return;
            }

            var odabraniStudent = (Student)cmbStudent.SelectedItem;

            // 2. Pokretanje zasebnog thread-a (Task-a) kako se UI ne bi smrznuo
            Task.Run(() =>
            {
                // Dobavi sve prakse i sve kompanije iz servisa
                var svePrakse = _studentPraksaServis.getAllStudentiPrakse();
                var sveKompanije = _kompanijeServis.GetAll();

                // Pronađi ID-eve kompanija kod kojih je ovaj student VEĆ aplicirao
                var kompanijeGdeJeAplicirao = svePrakse
                    .Where(x => x.StudentId == odabraniStudent.Id)
                    .Select(x => x.KompanijaId)
                    .ToList();

                // Filtriraj kompanije kod kojih student NIJE aplicirao
                var kompanijeZaAplicirati = sveKompanije
                    .Where(k => !kompanijeGdeJeAplicirao.Contains(k.Id))
                    .ToList();

                // Pronađi ID statusa PODNESENA (da ne kucamo napamet indeks)
                var statusi = _statusServis.GetAll();
                var podnesenaStatusId = statusi.FirstOrDefault(x => x.Naziv.ToUpper() == "PODNESENA")?.Id ?? 1;

                int brojac = 1;

                foreach (var kompanija in kompanijeZaAplicirati)
                {
                    // Kreiranje novog zahtjeva u bazi podataka
                    var noviZahtjev = new StudentiPraksaIB230014
                    {
                        StudentId = odabraniStudent.Id,
                        KompanijaId = kompanija.Id,
                        DatumPrijave = DateTime.Now, // Današnji datum
                        StatusId = podnesenaStatusId,
                        DatumPromjeneStatusa = null
                    };

                    _studentPraksaServis.Add(noviZahtjev);

                    // Formiranje poruke za ispis
                    string infoPoruka = $"{brojac} -> {DateTime.Now:dd.MM.yyyy} kreiran zahtjev za praksu - {odabraniStudent.StudentInfo} u kompaniji {kompanija.Naziv}{Environment.NewLine}";

                    // Siguran ispis u TextBox iz drugog thread-a (Invoke)
                    txtGeneratorInfo.BeginInvoke(new Action(() =>
                    {
                        txtGeneratorInfo.AppendText(infoPoruka); // AppendText automatski skrola na kraj (posljednji dodani sadržaj)
                    }));

                    brojac++;

                    // Uspavati Thread u trajanju od 300 milisekundi
                    Thread.Sleep(300);
                }

                // Nakon završetka petlje, obavijesti korisnika na glavnom UI threadu
                this.BeginInvoke(new Action(() =>
                {
                    MessageBox.Show("Dodavanje podataka završeno!");

                    // Postavljanje DialogResult-a signalizira formi frmPretraga da ponovo učita DataGridView
                    DialogResult = DialogResult.OK;
                }));
            });
        }
    }
}
