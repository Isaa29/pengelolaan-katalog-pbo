namespace nyoba_projek.View
{
    partial class V__KatalogProduk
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(V__KatalogProduk));
            btnTambahProduk = new Button();
            panelProduk = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // btnTambahProduk
            // 
            btnTambahProduk.BackColor = Color.Transparent;
            btnTambahProduk.FlatAppearance.BorderSize = 0;
            btnTambahProduk.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnTambahProduk.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnTambahProduk.FlatStyle = FlatStyle.Flat;
            btnTambahProduk.ForeColor = Color.White;
            btnTambahProduk.Location = new Point(1063, 95);
            btnTambahProduk.Name = "btnTambahProduk";
            btnTambahProduk.Size = new Size(200, 42);
            btnTambahProduk.TabIndex = 0;
            btnTambahProduk.UseVisualStyleBackColor = false;
            btnTambahProduk.Click += btnTambahProduk_Click;
            // 
            // panelProduk
            // 
            panelProduk.AutoScroll = true;
            panelProduk.BackColor = SystemColors.Control;
            panelProduk.Location = new Point(274, 183);
            panelProduk.Name = "panelProduk";
            panelProduk.Size = new Size(1008, 523);
            panelProduk.TabIndex = 1;
            // 
            // V__KatalogProduk
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1279, 718);
            Controls.Add(panelProduk);
            Controls.Add(btnTambahProduk);
            Name = "V__KatalogProduk";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "V__KatalogProduk";
            ResumeLayout(false);
        }

        #endregion

        private Button btnTambahProduk;
        private FlowLayoutPanel panelProduk;
    }
}