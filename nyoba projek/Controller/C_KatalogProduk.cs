using DotNetEnv;
using Npgsql;
using nyoba_projek.Database;
using nyoba_projek.Model;
using System;
using System.Collections.Generic;

namespace nyoba_projek.Controller
{
    public class C_KatalogProduk
    {
        private DbContext _context;

        public C_KatalogProduk()
        {
            Env.Load();              // load .env
            _context = new DbContext();
        }

        // ===========================================
        // 1. MELIHAT PRODUK
        // ===========================================
        public List<M_KatalogProduk> GetAllProduk()
        {
            List<M_KatalogProduk> list = new List<M_KatalogProduk>();

            using (var conn = new NpgsqlConnection(_context.connStr))
            {
                conn.Open();
                string query = "SELECT id, nama_produk, harga, stok, foto_produk FROM products";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new M_KatalogProduk
                        {
                            Id = reader.GetInt32(0),
                            nama_produk = reader.GetString(1),
                            harga = reader.GetInt32(2),
                            stok = reader.GetInt32(3),
                            foto_produk = reader.IsDBNull(4) ? "" : reader.GetString(4)
                        });
                    }
                }
            }

            return list;
        }

        // ===========================================
        // 2. MENYIMPAN PRODUK BARU
        // ===========================================
        public void SimpanProduk(M_KatalogProduk p)
        {
            using (var conn = new NpgsqlConnection(_context.connStr))
            {
                conn.Open();
                string query = @"INSERT INTO products 
                                (nama_produk, harga, stok, foto_produk)
                                VALUES (@nama, @harga, @stok, @foto)";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", p.nama_produk);
                    cmd.Parameters.AddWithValue("@harga", p.harga);
                    cmd.Parameters.AddWithValue("@stok", p.stok);
                    cmd.Parameters.AddWithValue("@foto", (object)p.foto_produk ?? "");

                    cmd.ExecuteNonQuery();
                }
            }
        }
        // ===========================================
        // 3. MENGHAPUS PRODUK
        // ===========================================
        public void HapusProduk(int id)
        {
            using (var conn = new NpgsqlConnection(_context.connStr))
            {
                conn.Open();
                string query = "DELETE FROM products WHERE id = @id";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        //Mengupdate produk
        public void UpdateProduk(M_KatalogProduk p)
        {
            using (var conn = new NpgsqlConnection(_context.connStr))
            {
                conn.Open();
                string query = @"UPDATE products 
                         SET nama_produk = @nama, 
                             harga = @harga, 
                             stok = @stok, 
                             foto_produk = @foto
                         WHERE id = @id";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", p.nama_produk);
                    cmd.Parameters.AddWithValue("@harga", p.harga);
                    cmd.Parameters.AddWithValue("@stok", p.stok);
                    cmd.Parameters.AddWithValue("@foto", p.foto_produk);
                    cmd.Parameters.AddWithValue("@id", p.Id);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
