namespace Studentska.WinApp.IspitIB230014
{
    partial class frmPraksaAddEditIB230014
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
            cmbStudent = new ComboBox();
            cmbStatusZahtjeva = new ComboBox();
            cmbKompanija = new ComboBox();
            btnGenerisiZahtjeve = new Button();
            btnSacuvaj = new Button();
            dtpDatumPrijave = new DateTimePicker();
            gbGeneratorInfo = new GroupBox();
            txtGeneratorInfo = new TextBox();
            err = new ErrorProvider(components);
            gbGeneratorInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)err).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(340, 34);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 0;
            label1.Text = "Kompanija: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 97);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 1;
            label2.Text = "Datum prijave: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(340, 97);
            label3.Name = "label3";
            label3.Size = new Size(91, 15);
            label3.TabIndex = 2;
            label3.Text = "Status zahtjeva: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 34);
            label4.Name = "label4";
            label4.Size = new Size(54, 15);
            label4.TabIndex = 3;
            label4.Text = "Student: ";
            // 
            // cmbStudent
            // 
            cmbStudent.FormattingEnabled = true;
            cmbStudent.Location = new Point(12, 52);
            cmbStudent.Name = "cmbStudent";
            cmbStudent.Size = new Size(309, 23);
            cmbStudent.TabIndex = 4;
            // 
            // cmbStatusZahtjeva
            // 
            cmbStatusZahtjeva.FormattingEnabled = true;
            cmbStatusZahtjeva.Location = new Point(340, 115);
            cmbStatusZahtjeva.Name = "cmbStatusZahtjeva";
            cmbStatusZahtjeva.Size = new Size(309, 23);
            cmbStatusZahtjeva.TabIndex = 5;
            // 
            // cmbKompanija
            // 
            cmbKompanija.FormattingEnabled = true;
            cmbKompanija.Location = new Point(340, 52);
            cmbKompanija.Name = "cmbKompanija";
            cmbKompanija.Size = new Size(309, 23);
            cmbKompanija.TabIndex = 7;
            // 
            // btnGenerisiZahtjeve
            // 
            btnGenerisiZahtjeve.Location = new Point(6, 22);
            btnGenerisiZahtjeve.Name = "btnGenerisiZahtjeve";
            btnGenerisiZahtjeve.Size = new Size(633, 33);
            btnGenerisiZahtjeve.TabIndex = 8;
            btnGenerisiZahtjeve.Text = "Generiši zahtjeve";
            btnGenerisiZahtjeve.UseVisualStyleBackColor = true;
            btnGenerisiZahtjeve.Click += btnGenerisiZahtjeve_Click;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(538, 155);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(111, 34);
            btnSacuvaj.TabIndex = 9;
            btnSacuvaj.Text = "Sačuvaj";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // dtpDatumPrijave
            // 
            dtpDatumPrijave.Location = new Point(12, 115);
            dtpDatumPrijave.Name = "dtpDatumPrijave";
            dtpDatumPrijave.Size = new Size(309, 23);
            dtpDatumPrijave.TabIndex = 10;
            // 
            // gbGeneratorInfo
            // 
            gbGeneratorInfo.Controls.Add(txtGeneratorInfo);
            gbGeneratorInfo.Controls.Add(btnGenerisiZahtjeve);
            gbGeneratorInfo.Location = new Point(12, 195);
            gbGeneratorInfo.Name = "gbGeneratorInfo";
            gbGeneratorInfo.Size = new Size(645, 270);
            gbGeneratorInfo.TabIndex = 11;
            gbGeneratorInfo.TabStop = false;
            gbGeneratorInfo.Text = "Generator Info";
            // 
            // txtGeneratorInfo
            // 
            txtGeneratorInfo.Location = new Point(6, 61);
            txtGeneratorInfo.Multiline = true;
            txtGeneratorInfo.Name = "txtGeneratorInfo";
            txtGeneratorInfo.Size = new Size(633, 203);
            txtGeneratorInfo.TabIndex = 9;
            // 
            // err
            // 
            err.ContainerControl = this;
            // 
            // frmPraksaAddEditIB230014
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(669, 477);
            Controls.Add(gbGeneratorInfo);
            Controls.Add(dtpDatumPrijave);
            Controls.Add(btnSacuvaj);
            Controls.Add(cmbKompanija);
            Controls.Add(cmbStatusZahtjeva);
            Controls.Add(cmbStudent);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmPraksaAddEditIB230014";
            Text = "Praksa";
            Load += frmPraksaAddEditIB230014_Load;
            gbGeneratorInfo.ResumeLayout(false);
            gbGeneratorInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)err).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox cmbStudent;
        private ComboBox cmbStatusZahtjeva;
        private ComboBox cmbKompanija;
        private Button btnGenerisiZahtjeve;
        private Button btnSacuvaj;
        private DateTimePicker dtpDatumPrijave;
        private GroupBox gbGeneratorInfo;
        private TextBox txtGeneratorInfo;
        private ErrorProvider err;
    }
}