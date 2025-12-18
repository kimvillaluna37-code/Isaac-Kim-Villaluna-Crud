using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace CRUD
{
    public partial class Form1 : Form
    {
        DBConnection db = new DBConnection();
        MySqlCommand cmd;
        MySqlDataAdapter adapter;
        DataTable table = new DataTable();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "INSERT INTO students (fullname, course, year_level) VALUES (@fullname, @course, @year)";
                cmd = new MySqlCommand(sql, db.GetConn());
                cmd.Parameters.AddWithValue("@fullname", txtFullname.Text);
                cmd.Parameters.AddWithValue("@course", txtCourse.Text);
                cmd.Parameters.AddWithValue("@year", txtYear.Text);

                db.GetConn().Open();
                cmd.ExecuteNonQuery();
                db.GetConn().Close();

                MessageBox.Show("Record saved successfully!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                db.GetConn().Close();
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            table.Clear();
            string sql = "SELECT * FROM students";
            adapter = new MySqlDataAdapter(sql, db.GetConn());
            adapter.Fill(table);
            dgvStudents.DataSource = table;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvStudents.SelectedRows.Count > 0)
                {
                    int id = Convert.ToInt32(dgvStudents.SelectedRows[0].Cells["id"].Value);
                    string sql = "UPDATE students SET fullname=@fullname, course=@course, year_level=@year WHERE id=@id";
                    cmd = new MySqlCommand(sql, db.GetConn());
                    cmd.Parameters.AddWithValue("@fullname", txtFullname.Text);
                    cmd.Parameters.AddWithValue("@course", txtCourse.Text);
                    cmd.Parameters.AddWithValue("@year", txtYear.Text);
                    cmd.Parameters.AddWithValue("@id", id);

                    db.GetConn().Open();
                    cmd.ExecuteNonQuery();
                    db.GetConn().Close();

                    MessageBox.Show("Record updated successfully!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                db.GetConn().Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvStudents.SelectedRows.Count > 0)
                {
                    int id = Convert.ToInt32(dgvStudents.SelectedRows[0].Cells["id"].Value);
                    string sql = "DELETE FROM students WHERE id=@id";
                    cmd = new MySqlCommand(sql, db.GetConn());
                    cmd.Parameters.AddWithValue("@id", id);

                    db.GetConn().Open();
                    cmd.ExecuteNonQuery();
                    db.GetConn().Close();

                    MessageBox.Show("Record deleted successfully!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                db.GetConn().Close();
            }
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
                txtFullname.Text = row.Cells["fullname"].Value.ToString();
                txtCourse.Text = row.Cells["course"].Value.ToString();
                txtYear.Text = row.Cells["year_level"].Value.ToString();
            }
        }

        
    }
}

