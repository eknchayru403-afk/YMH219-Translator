using System.ComponentModel;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi _ceviriServisi;
        private readonly BindingList<CeviriKaydi> _gecmisListesi;

        public Form1()
        {
            InitializeComponent();
            _ceviriServisi = new CeviriServisi();
            _gecmisListesi = new BindingList<CeviriKaydi>();

            DilleriYukle();
            GecmisTablosunuHazirla();
        }

        private void DilleriYukle()
        {
            cmbKaynakDil.DataSource = DilSecenegi.VarsayilanDiller();
            cmbHedefDil.DataSource = DilSecenegi.VarsayilanDiller();

            // Varsayılan olarak Türkçe -> İngilizce seçili gelsin
            cmbKaynakDil.SelectedIndex = 0;
            cmbHedefDil.SelectedIndex = 1;
        }

        private void GecmisTablosunuHazirla()
        {
            dgvGecmis.AutoGenerateColumns = false;
            dgvGecmis.Columns.Clear();

            dgvGecmis.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(CeviriKaydi.SaatBilgisi),
                HeaderText = "Saat",
                FillWeight = 15
            });
            dgvGecmis.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(CeviriKaydi.Yon),
                HeaderText = "Dil Yönü",
                FillWeight = 18
            });
            dgvGecmis.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(CeviriKaydi.KaynakMetin),
                HeaderText = "Kaynak Metin",
                FillWeight = 33
            });
            dgvGecmis.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(CeviriKaydi.CevrilenMetin),
                HeaderText = "Çeviri Sonucu",
                FillWeight = 34
            });

            dgvGecmis.DataSource = _gecmisListesi;
        }

        private async void btnCevir_Click(object? sender, EventArgs e)
        {
            if (cmbKaynakDil.SelectedItem is not DilSecenegi kaynakDil ||
                cmbHedefDil.SelectedItem is not DilSecenegi hedefDil)
            {
                MessageBox.Show("Lütfen kaynak ve hedef dilleri seçin.", "Eksik Seçim",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string kaynakMetin = txtKaynakMetin.Text.Trim();
            if (string.IsNullOrWhiteSpace(kaynakMetin))
            {
                MessageBox.Show("Lütfen çevrilecek bir metin girin.", "Boş Metin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKaynakMetin.Focus();
                return;
            }

            // Arayüzü bloklamadan yükleniyor durumuna geç
            btnCevir.Enabled = false;
            btnCevir.Text = "Çevriliyor...";
            Cursor = Cursors.WaitCursor;
            lblDurum.Text = $"API isteği gönderiliyor ({kaynakDil.Kod} → {hedefDil.Kod})...";

            try
            {
                string sonuc = await _ceviriServisi.CevirAsync(kaynakMetin, kaynakDil.Kod, hedefDil.Kod);
                txtHedefMetin.Text = sonuc;

                _gecmisListesi.Insert(0, new CeviriKaydi
                {
                    Zaman = DateTime.Now,
                    KaynakDil = kaynakDil.Kod.ToUpperInvariant(),
                    HedefDil = hedefDil.Kod.ToUpperInvariant(),
                    KaynakMetin = kaynakMetin,
                    CevrilenMetin = sonuc
                });

                lblDurum.Text = $"Çeviri tamamlandı ({kaynakDil.Ad} → {hedefDil.Ad}).";
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Hata: Çeviri işlemi başarısız oldu.";
                MessageBox.Show(ex.Message, "Çeviri / Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCevir.Enabled = true;
                btnCevir.Text = "Çevir (API)";
                Cursor = Cursors.Default;
            }
        }

        private void btnDilleriDegistir_Click(object? sender, EventArgs e)
        {
            int eskiKaynak = cmbKaynakDil.SelectedIndex;
            cmbKaynakDil.SelectedIndex = cmbHedefDil.SelectedIndex;
            cmbHedefDil.SelectedIndex = eskiKaynak;

            if (!string.IsNullOrWhiteSpace(txtHedefMetin.Text))
            {
                string gecici = txtKaynakMetin.Text;
                txtKaynakMetin.Text = txtHedefMetin.Text;
                txtHedefMetin.Text = gecici;
            }

            lblDurum.Text = "Kaynak ve hedef diller yer değiştirildi.";
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            txtKaynakMetin.Clear();
            txtHedefMetin.Clear();
            txtKaynakMetin.Focus();
            lblDurum.Text = "Metin alanları temizlendi.";
        }

        private void btnKopyala_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHedefMetin.Text))
            {
                MessageBox.Show("Kopyalanacak bir çeviri sonucu bulunamadı.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Clipboard.SetText(txtHedefMetin.Text);
            lblDurum.Text = "Çeviri sonucu panoya kopyalandı.";
        }

        private void btnGecmisiKaydet_Click(object? sender, EventArgs e)
        {
            if (_gecmisListesi.Count == 0)
            {
                MessageBox.Show("Kaydedilecek çeviri geçmişi bulunmuyor.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog sfd = new()
            {
                Title = "Çeviri Geçmişini Kaydet",
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"Ceviri_Gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.txt"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _ceviriServisi.GecmisiDosyayaKaydet(_gecmisListesi, sfd.FileName);
                    lblDurum.Text = $"Geçmiş kaydedildi: {Path.GetFileName(sfd.FileName)}";
                    MessageBox.Show("Çeviri geçmişi başarıyla dosyaya kaydedildi.", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Dosya kaydedilirken hata oluştu: {ex.Message}", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGecmisiTemizle_Click(object? sender, EventArgs e)
        {
            if (_gecmisListesi.Count == 0) return;

            _gecmisListesi.Clear();
            lblDurum.Text = "Çeviri geçmişi temizlendi.";
        }

        private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _ceviriServisi.Dispose();
        }
    }
}