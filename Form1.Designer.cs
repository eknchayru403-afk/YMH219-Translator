namespace YMH219_Translator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpCeviri;
        private Label lblKaynakDil;
        private ComboBox cmbKaynakDil;
        private Button btnDilleriDegistir;
        private Label lblHedefDil;
        private ComboBox cmbHedefDil;
        private Label lblKaynakMetin;
        private TextBox txtKaynakMetin;
        private Label lblHedefMetin;
        private TextBox txtHedefMetin;
        private Button btnCevir;
        private Button btnTemizle;
        private Button btnKopyala;
        private GroupBox grpGecmis;
        private DataGridView dgvGecmis;
        private Button btnGecmisiKaydet;
        private Button btnGecmisiTemizle;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblDurum;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpCeviri = new GroupBox();
            lblKaynakDil = new Label();
            cmbKaynakDil = new ComboBox();
            btnDilleriDegistir = new Button();
            lblHedefDil = new Label();
            cmbHedefDil = new ComboBox();
            lblKaynakMetin = new Label();
            txtKaynakMetin = new TextBox();
            lblHedefMetin = new Label();
            txtHedefMetin = new TextBox();
            btnCevir = new Button();
            btnTemizle = new Button();
            btnKopyala = new Button();
            grpGecmis = new GroupBox();
            dgvGecmis = new DataGridView();
            btnGecmisiKaydet = new Button();
            btnGecmisiTemizle = new Button();
            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();

            grpCeviri.SuspendLayout();
            grpGecmis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();

            // grpCeviri
            grpCeviri.Controls.Add(lblKaynakDil);
            grpCeviri.Controls.Add(cmbKaynakDil);
            grpCeviri.Controls.Add(btnDilleriDegistir);
            grpCeviri.Controls.Add(lblHedefDil);
            grpCeviri.Controls.Add(cmbHedefDil);
            grpCeviri.Controls.Add(lblKaynakMetin);
            grpCeviri.Controls.Add(txtKaynakMetin);
            grpCeviri.Controls.Add(lblHedefMetin);
            grpCeviri.Controls.Add(txtHedefMetin);
            grpCeviri.Controls.Add(btnCevir);
            grpCeviri.Controls.Add(btnTemizle);
            grpCeviri.Controls.Add(btnKopyala);
            grpCeviri.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpCeviri.Location = new Point(16, 14);
            grpCeviri.Name = "grpCeviri";
            grpCeviri.Size = new Size(920, 315);
            grpCeviri.TabIndex = 0;
            grpCeviri.TabStop = false;
            grpCeviri.Text = "Çok Dilli Metin Çevirisi (MyMemory Web API)";

            // lblKaynakDil
            lblKaynakDil.AutoSize = true;
            lblKaynakDil.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblKaynakDil.Location = new Point(18, 30);
            lblKaynakDil.Name = "lblKaynakDil";
            lblKaynakDil.Size = new Size(73, 20);
            lblKaynakDil.TabIndex = 0;
            lblKaynakDil.Text = "Kaynak Dil:";

            // cmbKaynakDil
            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynakDil.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cmbKaynakDil.FormattingEnabled = true;
            cmbKaynakDil.Location = new Point(18, 53);
            cmbKaynakDil.Name = "cmbKaynakDil";
            cmbKaynakDil.Size = new Size(375, 29);
            cmbKaynakDil.TabIndex = 1;

            // btnDilleriDegistir
            btnDilleriDegistir.BackColor = Color.FromArgb(52, 73, 94);
            btnDilleriDegistir.Cursor = Cursors.Hand;
            btnDilleriDegistir.FlatStyle = FlatStyle.Flat;
            btnDilleriDegistir.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDilleriDegistir.ForeColor = Color.White;
            btnDilleriDegistir.Location = new Point(422, 49);
            btnDilleriDegistir.Name = "btnDilleriDegistir";
            btnDilleriDegistir.Size = new Size(76, 35);
            btnDilleriDegistir.TabIndex = 2;
            btnDilleriDegistir.Text = "⇄";
            btnDilleriDegistir.UseVisualStyleBackColor = false;
            btnDilleriDegistir.Click += btnDilleriDegistir_Click;

            // lblHedefDil
            lblHedefDil.AutoSize = true;
            lblHedefDil.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblHedefDil.Location = new Point(527, 30);
            lblHedefDil.Name = "lblHedefDil";
            lblHedefDil.Size = new Size(65, 20);
            lblHedefDil.TabIndex = 3;
            lblHedefDil.Text = "Hedef Dil:";

            // cmbHedefDil
            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cmbHedefDil.FormattingEnabled = true;
            cmbHedefDil.Location = new Point(527, 53);
            cmbHedefDil.Name = "cmbHedefDil";
            cmbHedefDil.Size = new Size(375, 29);
            cmbHedefDil.TabIndex = 4;

            // lblKaynakMetin
            lblKaynakMetin.AutoSize = true;
            lblKaynakMetin.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblKaynakMetin.Location = new Point(18, 94);
            lblKaynakMetin.Name = "lblKaynakMetin";
            lblKaynakMetin.Size = new Size(109, 20);
            lblKaynakMetin.TabIndex = 5;
            lblKaynakMetin.Text = "Çevrilecek Metin:";

            // txtKaynakMetin
            txtKaynakMetin.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            txtKaynakMetin.Location = new Point(18, 117);
            txtKaynakMetin.Multiline = true;
            txtKaynakMetin.Name = "txtKaynakMetin";
            txtKaynakMetin.ScrollBars = ScrollBars.Vertical;
            txtKaynakMetin.Size = new Size(425, 130);
            txtKaynakMetin.TabIndex = 6;

            // lblHedefMetin
            lblHedefMetin.AutoSize = true;
            lblHedefMetin.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblHedefMetin.Location = new Point(477, 94);
            lblHedefMetin.Name = "lblHedefMetin";
            lblHedefMetin.Size = new Size(96, 20);
            lblHedefMetin.TabIndex = 7;
            lblHedefMetin.Text = "Çeviri Sonucu:";

            // txtHedefMetin
            txtHedefMetin.BackColor = Color.FromArgb(248, 250, 252);
            txtHedefMetin.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            txtHedefMetin.Location = new Point(477, 117);
            txtHedefMetin.Multiline = true;
            txtHedefMetin.Name = "txtHedefMetin";
            txtHedefMetin.ReadOnly = true;
            txtHedefMetin.ScrollBars = ScrollBars.Vertical;
            txtHedefMetin.Size = new Size(425, 130);
            txtHedefMetin.TabIndex = 8;

            // btnCevir
            btnCevir.BackColor = Color.FromArgb(25, 118, 210);
            btnCevir.Cursor = Cursors.Hand;
            btnCevir.FlatStyle = FlatStyle.Flat;
            btnCevir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCevir.ForeColor = Color.White;
            btnCevir.Location = new Point(18, 260);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(210, 40);
            btnCevir.TabIndex = 9;
            btnCevir.Text = "Çevir (API)";
            btnCevir.UseVisualStyleBackColor = false;
            btnCevir.Click += btnCevir_Click;

            // btnTemizle
            btnTemizle.BackColor = Color.FromArgb(108, 117, 125);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(242, 260);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(130, 40);
            btnTemizle.TabIndex = 10;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;

            // btnKopyala
            btnKopyala.BackColor = Color.FromArgb(46, 125, 50);
            btnKopyala.Cursor = Cursors.Hand;
            btnKopyala.FlatStyle = FlatStyle.Flat;
            btnKopyala.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnKopyala.ForeColor = Color.White;
            btnKopyala.Location = new Point(742, 260);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new Size(160, 40);
            btnKopyala.TabIndex = 11;
            btnKopyala.Text = "Çeviriyi Kopyala";
            btnKopyala.UseVisualStyleBackColor = false;
            btnKopyala.Click += btnKopyala_Click;

            // grpGecmis
            grpGecmis.Controls.Add(dgvGecmis);
            grpGecmis.Controls.Add(btnGecmisiKaydet);
            grpGecmis.Controls.Add(btnGecmisiTemizle);
            grpGecmis.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpGecmis.Location = new Point(16, 342);
            grpGecmis.Name = "grpGecmis";
            grpGecmis.Size = new Size(920, 260);
            grpGecmis.TabIndex = 1;
            grpGecmis.TabStop = false;
            grpGecmis.Text = "Çeviri Geçmişi";

            // dgvGecmis
            dgvGecmis.AllowUserToAddRows = false;
            dgvGecmis.AllowUserToDeleteRows = false;
            dgvGecmis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGecmis.BackgroundColor = Color.White;
            dgvGecmis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGecmis.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgvGecmis.Location = new Point(18, 28);
            dgvGecmis.Name = "dgvGecmis";
            dgvGecmis.ReadOnly = true;
            dgvGecmis.RowHeadersVisible = false;
            dgvGecmis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGecmis.Size = new Size(884, 175);
            dgvGecmis.TabIndex = 0;

            // btnGecmisiKaydet
            btnGecmisiKaydet.BackColor = Color.FromArgb(217, 119, 6);
            btnGecmisiKaydet.Cursor = Cursors.Hand;
            btnGecmisiKaydet.FlatStyle = FlatStyle.Flat;
            btnGecmisiKaydet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGecmisiKaydet.ForeColor = Color.White;
            btnGecmisiKaydet.Location = new Point(18, 212);
            btnGecmisiKaydet.Name = "btnGecmisiKaydet";
            btnGecmisiKaydet.Size = new Size(210, 36);
            btnGecmisiKaydet.TabIndex = 1;
            btnGecmisiKaydet.Text = "Geçmişi Dosyaya Kaydet (.txt)";
            btnGecmisiKaydet.UseVisualStyleBackColor = false;
            btnGecmisiKaydet.Click += btnGecmisiKaydet_Click;

            // btnGecmisiTemizle
            btnGecmisiTemizle.BackColor = Color.FromArgb(185, 28, 28);
            btnGecmisiTemizle.Cursor = Cursors.Hand;
            btnGecmisiTemizle.FlatStyle = FlatStyle.Flat;
            btnGecmisiTemizle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGecmisiTemizle.ForeColor = Color.White;
            btnGecmisiTemizle.Location = new Point(752, 212);
            btnGecmisiTemizle.Name = "btnGecmisiTemizle";
            btnGecmisiTemizle.Size = new Size(150, 36);
            btnGecmisiTemizle.TabIndex = 2;
            btnGecmisiTemizle.Text = "Geçmişi Temizle";
            btnGecmisiTemizle.UseVisualStyleBackColor = false;
            btnGecmisiTemizle.Click += btnGecmisiTemizle_Click;

            // statusStrip1
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip1.Location = new Point(0, 613);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(952, 26);
            statusStrip1.TabIndex = 2;

            // lblDurum
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(44, 20);
            lblDurum.Text = "Hazır.";

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(952, 639);
            Controls.Add(grpCeviri);
            Controls.Add(grpGecmis);
            Controls.Add(statusStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH 219 - Çok Dilli Sözlük ve Çeviri Uygulaması";
            FormClosed += Form1_FormClosed;
            grpCeviri.ResumeLayout(false);
            grpCeviri.PerformLayout();
            grpGecmis.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}