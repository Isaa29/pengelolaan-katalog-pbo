using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nyoba_projek.Model
{
    public class M_KatalogProduk
    {
        public int Id { get; set; }
        public string nama_produk { get; set; }
        public int harga { get; set; }
        public int stok { get; set; }
        public string foto_produk { get; set; }
    }
}
