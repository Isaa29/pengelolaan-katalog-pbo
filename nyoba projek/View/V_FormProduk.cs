using System;
using System.Windows.Forms;
using nyoba_projek.Controller;
using nyoba_projek.Model;

namespace nyoba_projek.View
{
    public partial class V_FormProduk : Form
    {

        public M_KatalogProduk Produk { get; set; }
        private C_KatalogProduk controller;
        private string selectedImagePath;
        public V_FormProduk()
        {
            InitializeComponent();
            controller = new C_KatalogProduk();

        }

        private void V_FormProduk_Load(object sender, EventArgs e)
        {
            if (Produk != null)
            {
                // Isi field dari database
                tbNamaProduk.Text = Produk.nama_produk;
                tbHarga.Text = Produk.harga.ToString();
                tbStok.Text = Produk.stok.ToString();

                // File path gambar
                selectedImagePath = Produk.foto_produk;

                // Tampilkan gambar
                if (!string.IsNullOrEmpty(Produk.foto_produk) && File.Exists(Produk.foto_produk))
                {
                    pbProduk.Image = Image.FromFile(Produk.foto_produk);
                    pbProduk.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUploadGambar_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = dialog.FileName;

                pbProduk.Image = Image.FromFile(selectedImagePath);
                pbProduk.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }


        private void btnSimpanProduk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbNamaProduk.Text) ||
                string.IsNullOrWhiteSpace(tbHarga.Text) ||
                string.IsNullOrWhiteSpace(tbStok.Text))
            {
                MessageBox.Show("Semua field harus diisi!");
                return;
            }

            if (!int.TryParse(tbHarga.Text, out int harga))
            {
                MessageBox.Show("Harga harus berupa angka!");
                return;
            }

            if (!int.TryParse(tbStok.Text, out int stok))
            {
                MessageBox.Show("Stok harus berupa angka!");
                return;
            }

            if (selectedImagePath == null)
            {
                MessageBox.Show("Silakan upload gambar produk terlebih dahulu!");
                return;
            }

            // =============================
            // MODE EDIT
            // =============================
            if (Produk != null && Produk.Id > 0)
            {
                Produk.nama_produk = tbNamaProduk.Text;
                Produk.harga = int.Parse(tbHarga.Text);
                Produk.stok = int.Parse(tbStok.Text);
                Produk.foto_produk = selectedImagePath;

                controller.UpdateProduk(Produk);
            }
            else
            {
                // =============================
                // MODE TAMBAH
                // =============================
                M_KatalogProduk p = new M_KatalogProduk()
                {
                    nama_produk = tbNamaProduk.Text,
                    harga = int.Parse(tbHarga.Text),
                    stok = int.Parse(tbStok.Text),
                    foto_produk = selectedImagePath
                };

                controller.SimpanProduk(p);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
