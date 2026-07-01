namespace Studentska.WinApp.IspitIB230014
{
    partial class frmPretragaIB230014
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
            label1 = new Label();
            label2 = new Label();
            txtPretraga = new TextBox();
            cmbStatusZahtjeva = new ComboBox();
            btnNovaKompanija = new Button();
            btnPrint = new Button();
            dgvPodaci = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Student = new DataGridViewTextBoxColumn();
            Kompanija = new DataGridViewTextBoxColumn();
            Grad = new DataGridViewTextBoxColumn();
            StatusZahtjeva = new DataGridViewTextBoxColumn();
            DatumPromjene = new DataGridViewTextBoxColumn();
            Obrisi = new DataGridViewButtonColumn();
            btnNovaPraksa = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPodaci).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(234, 15);
            label1.TabIndex = 0;
            label1.Text = "Ime i prezime studenta ili naziv kompanije: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(289, 9);
            label2.Name = "label2";
            label2.Size = new Size(91, 15);
            label2.TabIndex = 1;
            label2.Text = "Status zahtjeva: ";
            // 
            // txtPretraga
            // 
            txtPretraga.Location = new Point(12, 27);
            txtPretraga.Name = "txtPretraga";
            txtPretraga.Size = new Size(271, 23);
            txtPretraga.TabIndex = 2;
            txtPretraga.TextChanged += txtPretraga_TextChanged;
            // 
            // cmbStatusZahtjeva
            // 
            cmbStatusZahtjeva.FormattingEnabled = true;
            cmbStatusZahtjeva.Location = new Point(289, 27);
            cmbStatusZahtjeva.Name = "cmbStatusZahtjeva";
            cmbStatusZahtjeva.Size = new Size(216, 23);
            cmbStatusZahtjeva.TabIndex = 3;
            cmbStatusZahtjeva.SelectedIndexChanged += cmbStatusZahtjeva_SelectedIndexChanged;
            // 
            // btnNovaKompanija
            // 
            btnNovaKompanija.Location = new Point(537, 27);
            btnNovaKompanija.Name = "btnNovaKompanija";
            btnNovaKompanija.Size = new Size(136, 23);
            btnNovaKompanija.TabIndex = 4;
            btnNovaKompanija.Text = "Nova kompanija";
            btnNovaKompanija.UseVisualStyleBackColor = true;
            btnNovaKompanija.Click += btnNovaKompanija_Click;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(711, 384);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(108, 35);
            btnPrint.TabIndex = 5;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // dgvPodaci
            // 
            dgvPodaci.AllowUserToAddRows = false;
            dgvPodaci.AllowUserToDeleteRows = false;
            dgvPodaci.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPodaci.Columns.AddRange(new DataGridViewColumn[] { ID, Student, Kompanija, Grad, StatusZahtjeva, DatumPromjene, Obrisi });
            dgvPodaci.Location = new Point(12, 56);
            dgvPodaci.Name = "dgvPodaci";
            dgvPodaci.ReadOnly = true;
            dgvPodaci.Size = new Size(807, 322);
            dgvPodaci.TabIndex = 7;
            dgvPodaci.CellContentClick += dgvPodaci_CellContentClick;
            dgvPodaci.CellContentDoubleClick += dgvPodaci_CellContentDoubleClick;
            // 
            // ID
            // 
            ID.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.Name = "ID";
            ID.ReadOnly = true;
            ID.Visible = false;
            // 
            // Student
            // 
            Student.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Student.DataPropertyName = "Student";
            Student.HeaderText = "Student";
            Student.Name = "Student";
            Student.ReadOnly = true;
            // 
            // Kompanija
            // 
            Kompanija.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Kompanija.DataPropertyName = "Kompanija";
            Kompanija.HeaderText = "Kompanija";
            Kompanija.Name = "Kompanija";
            Kompanija.ReadOnly = true;
            // 
            // Grad
            // 
            Grad.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Grad.DataPropertyName = "Grad";
            Grad.HeaderText = "Grad";
            Grad.Name = "Grad";
            Grad.ReadOnly = true;
            // 
            // StatusZahtjeva
            // 
            StatusZahtjeva.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            StatusZahtjeva.DataPropertyName = "StatusZahtjeva";
            StatusZahtjeva.HeaderText = "Status zahtjeva";
            StatusZahtjeva.Name = "StatusZahtjeva";
            StatusZahtjeva.ReadOnly = true;
            // 
            // DatumPromjene
            // 
            DatumPromjene.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            DatumPromjene.DataPropertyName = "DatumPromjene";
            DatumPromjene.HeaderText = "Datum promjene ";
            DatumPromjene.Name = "DatumPromjene";
            DatumPromjene.ReadOnly = true;
            // 
            // Obrisi
            // 
            Obrisi.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Obrisi.DataPropertyName = "Obrisi";
            Obrisi.HeaderText = "";
            Obrisi.Name = "Obrisi";
            Obrisi.ReadOnly = true;
            Obrisi.Text = "Obriši";
            Obrisi.UseColumnTextForButtonValue = true;
            // 
            // btnNovaPraksa
            // 
            btnNovaPraksa.Location = new Point(683, 27);
            btnNovaPraksa.Name = "btnNovaPraksa";
            btnNovaPraksa.Size = new Size(136, 23);
            btnNovaPraksa.TabIndex = 8;
            btnNovaPraksa.Text = "Nova praksa";
            btnNovaPraksa.UseVisualStyleBackColor = true;
            btnNovaPraksa.Click += btnNovaPraksa_Click;
            // 
            // frmPretragaIB230014
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(831, 431);
            Controls.Add(btnNovaPraksa);
            Controls.Add(dgvPodaci);
            Controls.Add(btnPrint);
            Controls.Add(btnNovaKompanija);
            Controls.Add(cmbStatusZahtjeva);
            Controls.Add(txtPretraga);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmPretragaIB230014";
            Text = "Pretraga";
            Load += frmPretragaIB230014_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPodaci).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtPretraga;
        private ComboBox cmbStatusZahtjeva;
        private Button btnNovaKompanija;
        private Button btnPrint;
        private DataGridView dgvPodaci;
        private Button btnNovaPraksa;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Student;
        private DataGridViewTextBoxColumn Kompanija;
        private DataGridViewTextBoxColumn Grad;
        private DataGridViewTextBoxColumn StatusZahtjeva;
        private DataGridViewTextBoxColumn DatumPromjene;
        private DataGridViewButtonColumn Obrisi;
    }
}