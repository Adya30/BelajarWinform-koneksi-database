using BelajarWinform.Controllers;
using BelajarWinform.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;


namespace BelajarWinform
{
    public partial class Dashboard : Form
    {
        private string username;
        c_user controller = new c_user();


        public Dashboard(string username)
        {
            InitializeComponent();
            this.username = username;
            LabelDashboard.Text += $" {this.username}";
            this.StartPosition = FormStartPosition.CenterScreen;
            DgUser.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgUser.ReadOnly = true;
            LoadData();
        }


        public void LoadData()
        {
            List<User> listUser = controller.Read();

            DgUser.DataSource = null;
            DgUser.DataSource = listUser;
        }


        private void btnTambah_Click(object sender, EventArgs e)
        {
            FormInputUser form = new FormInputUser();

            if (form.ShowDialog() == DialogResult.OK)
            {
                string result = controller.Create(form.UserData);


                MessageBox.Show(
                    result,
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );


                LoadData();
            }
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (DgUser.CurrentRow != null)
            {
                User selectedUser = (User)DgUser.CurrentRow.DataBoundItem;

                FormInputUser form = new FormInputUser(selectedUser);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    string result = controller.Update(form.UserData);

                    MessageBox.Show(
                        result,
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadData();
                }
            }
            else
            {
                MessageBox.Show(
                    "Pilih data terlebih dahulu",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }


        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (DgUser.CurrentRow != null)
            {
                User selectedUser = (User)DgUser.CurrentRow.DataBoundItem;


                DialogResult dr = MessageBox.Show(
                    "Apakah yakin ingin menghapus data?",
                    "Konfirmasi Hapus",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );


                if (dr == DialogResult.Yes)
                {
                    string result = controller.Delete(selectedUser.id);


                    MessageBox.Show(
                        result,
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );


                    LoadData();
                }
            }
            else
            {
                MessageBox.Show(
                    "Pilih data terlebih dahulu",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
    }
}
