namespace nyoba_projek.View
{
    public partial class V_FormProduk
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(V_FormProduk));
            tbNamaProduk = new TextBox();
            tbHarga = new TextBox();
            tbStok = new TextBox();
            btnKembali = new Button();
            btnSimpanProduk = new Button();
            btnUploadGambar = new Button();
            pbProduk = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbProduk).BeginInit();
            SuspendLayout();
            // 
            // tbNamaProduk
            // 
            tbNamaProduk.BorderStyle = BorderStyle.None;
            tbNamaProduk.Location = new Point(92, 301);
            tbNamaProduk.Name = "tbNamaProduk";
            tbNamaProduk.Size = new Size(358, 24);
            tbNamaProduk.TabIndex = 0;
            // 
            // tbHarga
            // 
            tbHarga.BorderStyle = BorderStyle.None;
            tbHarga.Location = new Point(92, 377);
            tbHarga.Name = "tbHarga";
            tbHarga.Size = new Size(358, 24);
            tbHarga.TabIndex = 1;
            // 
            // tbStok
            // 
            tbStok.BorderStyle = BorderStyle.None;
            tbStok.Location = new Point(92, 454);
            tbStok.Name = "tbStok";
            tbStok.Size = new Size(358, 24);
            tbStok.TabIndex = 2;
            // 
            // btnKembali
            // 
            btnKembali.Location = new Point(467, 12);
            btnKembali.Name = "btnKembali";
            btnKembali.Size = new Size(39, 29);
            btnKembali.TabIndex = 3;
            btnKembali.Text = "X";
            btnKembali.UseVisualStyleBackColor = true;
            btnKembali.Click += button1_Click;
            // 
            // btnSimpanProduk
            // 
            btnSimpanProduk.BackColor = Color.Transparent;
            btnSimpanProduk.DialogResult = DialogResult.TryAgain;
            btnSimpanProduk.FlatAppearance.BorderSize = 0;
            btnSimpanProduk.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnSimpanProduk.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnSimpanProduk.FlatStyle = FlatStyle.Flat;
            btnSimpanProduk.ForeColor = Color.Transparent;
            btnSimpanProduk.Location = new Point(169, 564);
            btnSimpanProduk.Name = "btnSimpanProduk";
            btnSimpanProduk.Size = new Size(200, 23);
            btnSimpanProduk.TabIndex = 4;
            btnSimpanProduk.UseVisualStyleBackColor = false;
            btnSimpanProduk.Click += btnSimpanProduk_Click;
            // 
            // btnUploadGambar
            // 
            btnUploadGambar.BackColor = Color.Transparent;
            btnUploadGambar.FlatAppearance.BorderSize = 0;
            btnUploadGambar.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnUploadGambar.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnUploadGambar.FlatStyle = FlatStyle.Flat;
            btnUploadGambar.ForeColor = Color.Transparent;
            btnUploadGambar.Location = new Point(169, 201);
            btnUploadGambar.Name = "btnUploadGambar";
            btnUploadGambar.Size = new Size(200, 30);
            btnUploadGambar.TabIndex = 5;
            btnUploadGambar.UseVisualStyleBackColor = false;
            btnUploadGambar.Click += btnUploadGambar_Click;
            // 
            // pbProduk
            // 
            pbProduk.Location = new Point(202, 36);
            pbProduk.Name = "pbProduk";
            pbProduk.Size = new Size(137, 137);
            pbProduk.TabIndex = 6;
            pbProduk.TabStop = false;
            // 
            // V_FormProduk
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(518, 612);
            Controls.Add(pbProduk);
            Controls.Add(btnUploadGambar);
            Controls.Add(btnSimpanProduk);
            Controls.Add(btnKembali);
            Controls.Add(tbStok);
            Controls.Add(tbHarga);
            Controls.Add(tbNamaProduk);
            Name = "V_FormProduk";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "V_FormProduk";
            Load += V_FormProduk_Load;
            ((System.ComponentModel.ISupportInitialize)pbProduk).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbNamaProduk;
        private TextBox tbHarga;
        private TextBox tbStok;
        private Button btnKembali;
        private Button btnSimpanProduk;
        private Button btnUploadGambar;
        private PictureBox pbProduk;
    }
}