using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CokluDilCeviri
{
    public partial class MainForm : Form
    {
        private TextBox txtKaynakMetin;
        private TextBox txtCeviriSonucu;
        private ComboBox cmbKaynakDil;
        private ComboBox cmbHedefDil;
        private Button btnCevir;
        private Label lblKaynakMetin;
        private Label lblCeviriSonucu;
        private Label lblKaynakDil;
        private Label lblHedefDil;
        private CeviriServisi ceviriServisi;

        public MainForm()
        {
            InitializeComponent();
            ceviriServisi = new CeviriServisi();
        }

        private void InitializeComponent()
        {
            this.txtKaynakMetin = new TextBox();
            this.txtCeviriSonucu = new TextBox();
            this.cmbKaynakDil = new ComboBox();
            this.cmbHedefDil = new ComboBox();
            this.btnCevir = new Button();
            this.lblKaynakMetin = new Label();
            this.lblCeviriSonucu = new Label();
            this.lblKaynakDil = new Label();
            this.lblHedefDil = new Label();
            this.SuspendLayout();

            // Form ayarları
            this.Text = "Çoklu Dil Çeviri Uygulaması";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Kaynak Metin Label
            this.lblKaynakMetin.Location = new System.Drawing.Point(20, 20);
            this.lblKaynakMetin.Size = new System.Drawing.Size(150, 23);
            this.lblKaynakMetin.Text = "Kaynak Metin:";
            this.lblKaynakMetin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);

            // Kaynak Metin TextBox
            this.txtKaynakMetin.Location = new System.Drawing.Point(20, 50);
            this.txtKaynakMetin.Size = new System.Drawing.Size(740, 150);
            this.txtKaynakMetin.Multiline = true;
            this.txtKaynakMetin.ScrollBars = ScrollBars.Vertical;
            this.txtKaynakMetin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);

            // Kaynak Dil Label
            this.lblKaynakDil.Location = new System.Drawing.Point(20, 220);
            this.lblKaynakDil.Size = new System.Drawing.Size(150, 23);
            this.lblKaynakDil.Text = "Kaynak Dil:";
            this.lblKaynakDil.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);

            // Kaynak Dil ComboBox
            this.cmbKaynakDil.Location = new System.Drawing.Point(180, 220);
            this.cmbKaynakDil.Size = new System.Drawing.Size(250, 28);
            this.cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbKaynakDil.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cmbKaynakDil.Items.AddRange(new object[] {
                "Türkçe", "İngilizce", "Almanca", "Fransızca", "İspanyolca",
                "İtalyanca", "Rusça", "Japonca", "Çince", "Arapça"
            });
            this.cmbKaynakDil.SelectedIndex = 0;

            // Hedef Dil Label
            this.lblHedefDil.Location = new System.Drawing.Point(450, 220);
            this.lblHedefDil.Size = new System.Drawing.Size(150, 23);
            this.lblHedefDil.Text = "Hedef Dil:";
            this.lblHedefDil.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);

            // Hedef Dil ComboBox
            this.cmbHedefDil.Location = new System.Drawing.Point(610, 220);
            this.cmbHedefDil.Size = new System.Drawing.Size(150, 28);
            this.cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbHedefDil.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cmbHedefDil.Items.AddRange(new object[] {
                "Türkçe", "İngilizce", "Almanca", "Fransızca", "İspanyolca",
                "İtalyanca", "Rusça", "Japonca", "Çince", "Arapça"
            });
            this.cmbHedefDil.SelectedIndex = 1;

            // Çevir Butonu
            this.btnCevir.Location = new System.Drawing.Point(350, 270);
            this.btnCevir.Size = new System.Drawing.Size(100, 40);
            this.btnCevir.Text = "Çevir";
            this.btnCevir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnCevir.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnCevir.ForeColor = System.Drawing.Color.White;
            this.btnCevir.FlatStyle = FlatStyle.Flat;
            this.btnCevir.Click += BtnCevir_Click;

            // Çeviri Sonucu Label
            this.lblCeviriSonucu.Location = new System.Drawing.Point(20, 330);
            this.lblCeviriSonucu.Size = new System.Drawing.Size(150, 23);
            this.lblCeviriSonucu.Text = "Çeviri Sonucu:";
            this.lblCeviriSonucu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);

            // Çeviri Sonucu TextBox
            this.txtCeviriSonucu.Location = new System.Drawing.Point(20, 360);
            this.txtCeviriSonucu.Size = new System.Drawing.Size(740, 150);
            this.txtCeviriSonucu.Multiline = true;
            this.txtCeviriSonucu.ScrollBars = ScrollBars.Vertical;
            this.txtCeviriSonucu.ReadOnly = true;
            this.txtCeviriSonucu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtCeviriSonucu.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            // Form kontrolleri ekle
            this.Controls.Add(this.lblKaynakMetin);
            this.Controls.Add(this.txtKaynakMetin);
            this.Controls.Add(this.lblKaynakDil);
            this.Controls.Add(this.cmbKaynakDil);
            this.Controls.Add(this.lblHedefDil);
            this.Controls.Add(this.cmbHedefDil);
            this.Controls.Add(this.btnCevir);
            this.Controls.Add(this.lblCeviriSonucu);
            this.Controls.Add(this.txtCeviriSonucu);

            this.ResumeLayout(false);
        }

        private async void BtnCevir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKaynakMetin.Text))
            {
                MessageBox.Show("Lütfen çevrilecek metni giriniz.", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbKaynakDil.SelectedItem == null || cmbHedefDil.SelectedItem == null)
            {
                MessageBox.Show("Lütfen kaynak ve hedef dili seçiniz.", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbKaynakDil.SelectedItem.ToString() == cmbHedefDil.SelectedItem.ToString())
            {
                MessageBox.Show("Kaynak ve hedef dil aynı olamaz.", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnCevir.Enabled = false;
            btnCevir.Text = "Çevriliyor...";
            txtCeviriSonucu.Text = "";

            try
            {
                string kaynakDil = cmbKaynakDil.SelectedItem.ToString();
                string hedefDil = cmbHedefDil.SelectedItem.ToString();
                string kaynakMetin = txtKaynakMetin.Text;

                string ceviriSonucu = await ceviriServisi.CevirAsync(kaynakMetin, kaynakDil, hedefDil);
                txtCeviriSonucu.Text = ceviriSonucu;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Çeviri sırasında bir hata oluştu: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCevir.Enabled = true;
                btnCevir.Text = "Çevir";
            }
        }
    }
}
