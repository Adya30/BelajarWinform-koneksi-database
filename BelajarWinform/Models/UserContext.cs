using BelajarWinform.Helpers;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace BelajarWinform.Models
{
    class UserContext
    {
        public List<User> Read() //Baca Data
        {
            List<User> listuser = new List<User>(); //objek untuk list

            using (NpgsqlConnection conn = connectDB.GetConn())
            {
                string sql = "SELECT id, nama, umur, asal FROM users ORDER BY id ASC";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn)) //objek untuk syntax query
                {
                    using (NpgsqlDataReader dr = cmd.ExecuteReader()) //syntax untuk menjalankan query
                    {
                        while (dr.Read())
                        {
                            listuser.Add(new User(
                                    Convert.ToInt32(dr["id"]),
                                    dr["nama"].ToString(),
                                    Convert.ToInt32(dr["umur"]),
                                    dr["asal"].ToString()
                                ));
                        }
                    }
                }
            }

            return listuser;
        }

        public void Create(User user) //Nambah Data
        {
            using (NpgsqlConnection conn = connectDB.GetConn())
            {
                string sql = "INSERT INTO users (nama, umur, asal) VALUES (@nama, @umur, @asal)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("nama", user.nama);
                    cmd.Parameters.AddWithValue("umur", user.umur);
                    cmd.Parameters.AddWithValue("asal", user.asal);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(User user) // Ngedit data
        {
            using (NpgsqlConnection conn = connectDB.GetConn())
            {
                string sql = "UPDATE users SET nama=@nama, umur=@umur, asal=@asal WHERE id=@id";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("nama", user.nama);
                    cmd.Parameters.AddWithValue("umur", user.umur);
                    cmd.Parameters.AddWithValue("asal", user.asal);
                    cmd.Parameters.AddWithValue("id", user.id);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id) //Ngehapus data
        {
            using (NpgsqlConnection conn = connectDB.GetConn())
            {
                string sql = "DELETE FROM users WHERE id=@id";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

//(User user) User yang pertama untuk inisialisasi database user yang kedua untuk paramter menyimpan inputan dari variabel yang kita buat