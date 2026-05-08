using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BelajarWinform
{
    public partial class Dashboard : Form
    {
        private string username;
        public Dashboard(string username)
        {
            InitializeComponent();
            this.username = username;
            LabelDashboard.Text += $" {this.username}";
            this.StartPosition = FormStartPosition.CenterScreen;
            DgUser.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LoadData(); //encapsulasi
            DgUser.ReadOnly = true;
        }

        public void LoadData() //READ
        {
            List<User> listUser = new List<User>(); // object
            using (NpgsqlConnection conn = connectDB.GetConn())
            {
                string sql = "SELECT id, nama, umur, asal FROM users ORDER BY id ASC";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                NpgsqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    listUser.Add(new User(
                        Convert.ToInt32(dr["id"]),
                        dr["nama"].ToString(),
                        Convert.ToInt32(dr["umur"]),
                        dr["asal"].ToString()
                     ));
                }

            }
            DgUser.DataSource = null;
            DgUser.DataSource = listUser;
        }

        private void btnTambah_Click(object sender, EventArgs e) //CREATE
        {
            FormInputUser form = new FormInputUser();
            if(form.ShowDialog() == DialogResult.OK)
            {
                using (NpgsqlConnection conn = connectDB.GetConn()) 
                {
                    string sql = "INSERT INTO users (nama, umur, asal) VALUES (@nama, @umur, @asal)";
                    NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("nama", form.UserData.nama);
                    cmd.Parameters.AddWithValue("umur", form.UserData.umur);
                    cmd.Parameters.AddWithValue("asal", form.UserData.asal);
                    cmd.ExecuteNonQuery();
                }
                LoadData();
            }

        }

        private void btnEdit_Click(object sender, EventArgs e) //UPDATE
        {
            if(DgUser.CurrentRow != null)
            {
                User selectedUser = (User)DgUser.CurrentRow.DataBoundItem;
                FormInputUser form = new FormInputUser(selectedUser);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    using (NpgsqlConnection conn = connectDB.GetConn())
                    {
                        string sql = "UPDATE users SET nama=@nama, umur=@umur, asal=@asal WHERE id=@id";
                        NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("nama", form.UserData.nama);
                        cmd.Parameters.AddWithValue("umur", form.UserData.umur);
                        cmd.Parameters.AddWithValue("asal", form.UserData.asal);
                        cmd.Parameters.AddWithValue("id", form.UserData.id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e) //DELETE
        {
            if (DgUser.CurrentRow != null)
            {
                User selectedUser = (User)DgUser.CurrentRow.DataBoundItem;
                DialogResult dr = MessageBox.Show("Apakah mau menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo);
                if(dr == DialogResult.Yes)
                {
                    using (NpgsqlConnection conn = connectDB.GetConn())
                    {
                        string sql = "DELETE FROM users WHERE id=@id";
                        NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("id", selectedUser.id);
                        cmd.ExecuteNonQuery();
                    }
                    LoadData();
                }

            }
        }
    }
}
