using nyoba_projek.Controller;
using nyoba_projek.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace nyoba_projek.View
{
    public partial class V__KatalogProduk : Form
    {
        private readonly C_KatalogProduk _controller = new C_KatalogProduk();
        public V__KatalogProduk()
        {
            InitializeComponent();
            LoadProdukToPanel();
        }

        private void btnTambahProduk_Click(object sender, EventArgs e)
        {
            V_FormProduk formTambah = new V_FormProduk();

            if (formTambah.ShowDialog() == DialogResult.OK)
            {
                LoadProdukToPanel();
            }
        }

        private Panel CreateProdukCard(M_KatalogProduk produk)
        {
            Panel card = new Panel
            {
                Size = new Size(220, 300),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(12),
                Padding = new Padding(10)
            };

            PictureBox pb = new PictureBox
            {
                Size = new Size(180, 140),
                Location = new Point(20, 5),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            if (!string.IsNullOrEmpty(produk.foto_produk) && File.Exists(produk.foto_produk))
            {
                pb.Image = Image.FromFile(produk.foto_produk);
            }

            Label lblNama = new Label
            {
                Text = produk.nama_produk,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(10, 150),
                Size = new Size(200, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false
            };

            Label lblHarga = new Label
            {
                Text = "Rp " + produk.harga.ToString("N0"),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Peru,
                Location = new Point(10, 185),
                Size = new Size(200, 26),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblStok = new Label
            {
                Text = $"Stok: {produk.stok}",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Black,
                Location = new Point(10, 210),
                Size = new Size(200, 25),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false
            };

            Button btnEdit = new Button
            {
                Text = "Edit",
                Size = new Size(85, 32),
                Location = new Point(20, 255),
                BackColor = Color.SaddleBrown,
                ForeColor = Color.White
            };

            Button btnHapus = new Button
            {
                Text = "Hapus",
                Size = new Size(85, 32),
                Location = new Point(115, 255),
                BackColor = Color.Beige,
                ForeColor = Color.Black
            };

            // event edit & hapus tetap sama
            btnEdit.Click += (s, e) =>
            {
                var form = new V_FormProduk();
                form.Produk = produk;

                if (form.ShowDialog() == DialogResult.OK)
                    LoadProdukToPanel();
            };

            btnHapus.Click += (s, e) =>
            {
                var controller = new C_KatalogProduk();
                controller.HapusProduk(produk.Id);
                LoadProdukToPanel();
            };

            card.Controls.Add(pb);
            card.Controls.Add(lblNama);
            card.Controls.Add(lblHarga);
            card.Controls.Add(lblStok);
            card.Controls.Add(btnEdit);
            card.Controls.Add(btnHapus);

            return card;
        }
        public void LoadProdukToPanel()
        {
            panelProduk.SuspendLayout();
            panelProduk.Controls.Clear();

            foreach (var item in _controller.GetAllProduk())
            {
                panelProduk.Controls.Add(CreateProdukCard(item));
            }

            panelProduk.ResumeLayout();
        }
    }
}
