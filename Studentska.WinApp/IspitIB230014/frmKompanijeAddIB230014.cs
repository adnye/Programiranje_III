using DocumentFormat.OpenXml.Office.CustomUI;
using Studentska.Data.Entiteti;
using Studentska.Data.IspitIB230014;
using Studentska.Servis.IspitIB230014;
using Studentska.Servis.Servisi;
using Studentska.WinApp.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Studentska.WinApp.IspitIB230014
{
    public partial class frmKompanijeAddIB230014 : Form
    {
        GradServis _gradServis = new();
        KompanijeIB230014Servis _kompanijaServis = new();
        public frmKompanijeAddIB230014()
        {
            InitializeComponent();
        }

        private void frmKompanijeAddIB230014_Load(object sender, EventArgs e)
        {
            ucitaj_cmbGrad();
        }

        private void ucitaj_cmbGrad()
        {
            var gradovi = _gradServis.GetAll();
            cmbGrad.DataSource = gradovi;
        }

        private void pbSlika_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pbSlika.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (ValidnaPolja())
            {
                try
                {
                    var novaKompanija = new KompanijeIB230014
                    {
                        Naziv = txtNaziv.Text,
                        Adresa = txtAdresa.Text,
                        MaksimalanBrojStudenata = int.Parse(txtMaxBrojStudenata.Text),
                        GradId = (cmbGrad.SelectedItem as Grad).Id,
                        Url = txtUrl.Text,
                        Aktivna = cbAktivna.Checked,
                        Slika = ImageHelper.ImageToByte(pbSlika.Image)
                    };

                    _kompanijaServis.Add(novaKompanija);
                    MessageBox.Show("Kompanija uspjesno dodata!");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception message)
                {
                    MessageBox.Show("Greska! " + message);
                }
            }
        }

        private bool ValidnaPolja()
        {
            //1. Sva obavezna polja
            if (!Helpers.Validator.ValidanUnos(txtNaziv, err, "Obavezan unos") ||
                !Helpers.Validator.ValidanUnos(txtAdresa, err, "Obavezan unos") ||
                !Helpers.Validator.ValidanUnos(txtMaxBrojStudenata, err, "Obavezan unos") ||
                !Helpers.Validator.ValidanUnos(cmbGrad, err, "Obavezan unos") ||
                !Helpers.Validator.ValidanUnos(txtUrl, err, "Obavezan unos") ||
                !Helpers.Validator.ValidanUnos(pbSlika, err, "Obavezan unos")
                )
            {
                return false;
            }

            //2. Maksimalan broj studenata mora biti broj i to broj veci od 0: 
            if (!int.TryParse(txtMaxBrojStudenata.Text, out int broj) || broj < 0)
            {
                MessageBox.Show("Maksimalan broj studenata ne smije biti negativan!");
                return false;
            }

            //3. Url mora imati validan format: www.xx.xx
            if (!ValidanUrl(txtUrl.Text))
            {
                MessageBox.Show("Url mora imati validan format: www.xx.xx");
                return false;
            }

            //4. Onemoguciti duplikat kompanije koja se zeli dodati: 
            var postojiKompanija = _kompanijaServis.GetAll().Any(x =>
                x.Naziv == txtNaziv.Text && x.Grad.Id == ((Grad)cmbGrad.SelectedItem).Id);
            if (postojiKompanija)
            {
                MessageBox.Show("Kompanija koju pokusavate dodati vec postoji!");
                return false;
            }
            return true;
        }

        private bool ValidanUrl(string text)
        {
            return Regex.IsMatch(text, @"^www\.[A-Za-z]{2,}\.[A-Za-z]{2,}$");
        }

       
    }
}
