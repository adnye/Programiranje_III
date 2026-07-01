namespace Studentska.WinApp.IspitIB230014
{
    partial class frmKompanijeAddIB230014
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            pbSlika = new PictureBox();
            txtNaziv = new TextBox();
            cbAktivna = new CheckBox();
            cmbGrad = new ComboBox();
            btnSacuvaj = new Button();
            txtMaxBrojStudenata = new TextBox();
            txtUrl = new TextBox();
            txtAdresa = new TextBox();
            err = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)pbSlika).BeginInit();
            ((System.ComponentModel.ISupportInitialize)err).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(211, 12);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 0;
            label1.Text = "Naziv:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(211, 87);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 1;
            label2.Text = "Adresa:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(471, 87);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 2;
            label3.Text = "URL";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(211, 156);
            label4.Name = "label4";
            label4.Size = new Size(133, 15);
            label4.TabIndex = 3;
            label4.Text = "Maksimalno studenata: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(468, 12);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
            label5.TabIndex = 4;
            label5.Text = "Grad: ";
            // 
            // pbSlika
            // 
            pbSlika.BorderStyle = BorderStyle.FixedSingle;
            pbSlika.Location = new Point(12, 12);
            pbSlika.Name = "pbSlika";
            pbSlika.Size = new Size(183, 185);
            pbSlika.SizeMode = PictureBoxSizeMode.StretchImage;
            pbSlika.TabIndex = 5;
            pbSlika.TabStop = false;
            pbSlika.Click += pbSlika_Click;
            // 
            // txtNaziv
            // 
            txtNaziv.Location = new Point(211, 30);
            txtNaziv.Name = "txtNaziv";
            txtNaziv.Size = new Size(239, 23);
            txtNaziv.TabIndex = 6;
            // 
            // cbAktivna
            // 
            cbAktivna.AutoSize = true;
            cbAktivna.Location = new Point(471, 176);
            cbAktivna.Name = "cbAktivna";
            cbAktivna.Size = new Size(66, 19);
            cbAktivna.TabIndex = 10;
            cbAktivna.Text = "Aktivna";
            cbAktivna.UseVisualStyleBackColor = true;
            // 
            // cmbGrad
            // 
            cmbGrad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGrad.FormattingEnabled = true;
            cmbGrad.Location = new Point(468, 30);
            cmbGrad.Name = "cmbGrad";
            cmbGrad.Size = new Size(242, 23);
            cmbGrad.TabIndex = 11;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(602, 210);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(108, 38);
            btnSacuvaj.TabIndex = 12;
            btnSacuvaj.Text = "Sačuvaj";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // txtMaxBrojStudenata
            // 
            txtMaxBrojStudenata.Location = new Point(211, 174);
            txtMaxBrojStudenata.Name = "txtMaxBrojStudenata";
            txtMaxBrojStudenata.Size = new Size(239, 23);
            txtMaxBrojStudenata.TabIndex = 13;
            // 
            // txtUrl
            // 
            txtUrl.Location = new Point(471, 105);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(239, 23);
            txtUrl.TabIndex = 14;
            // 
            // txtAdresa
            // 
            txtAdresa.Location = new Point(211, 105);
            txtAdresa.Name = "txtAdresa";
            txtAdresa.Size = new Size(239, 23);
            txtAdresa.TabIndex = 15;
            // 
            // err
            // 
            err.ContainerControl = this;
            // 
            // frmKompanijeAddIB230014
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(721, 260);
            Controls.Add(txtAdresa);
            Controls.Add(txtUrl);
            Controls.Add(txtMaxBrojStudenata);
            Controls.Add(btnSacuvaj);
            Controls.Add(cmbGrad);
            Controls.Add(cbAktivna);
            Controls.Add(txtNaziv);
            Controls.Add(pbSlika);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmKompanijeAddIB230014";
            Text = "Kompanija";
            Load += frmKompanijeAddIB230014_Load;
            ((System.ComponentModel.ISupportInitialize)pbSlika).EndInit();
            ((System.ComponentModel.ISupportInitialize)err).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private PictureBox pbSlika;
        private TextBox txtNaziv;
        private CheckBox cbAktivna;
        private ComboBox cmbGrad;
        private Button btnSacuvaj;
        private TextBox txtMaxBrojStudenata;
        private TextBox txtUrl;
        private TextBox txtAdresa;
        private ErrorProvider err;
    }
}