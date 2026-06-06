using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ResultManagementSystem
{
    public partial class TeacherForm : Form
    {
        public TeacherForm()
        {
            InitializeComponent();
            LoadMarks();
        }

        private void LoadMarks()
        {
            try
            {
                dgvMarks.Rows.Clear();
                MySqlConnection con = DatabaseHelper.GetConnection();
                con.Open();

                string query = "SELECT student_name, subject, marks, grade, percentage FROM marks";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    dgvMarks.Rows.Add(
                        reader["student_name"].ToString(),
                        reader["subject"].ToString(),
                        reader["marks"].ToString(),
                        reader["grade"].ToString(),
                        reader["percentage"].ToString()
                    );
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void btnSaveMarks_Click(object sender, EventArgs e)
        {
            if (txtStudentName.Text == "" || txtSubject.Text == "" || txtMarks.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            int marks = int.Parse(txtMarks.Text);
            string grade = "";

            if (marks >= 90)
                grade = "A+";
            else if (marks >= 80)
                grade = "A";
            else if (marks >= 70)
                grade = "B";
            else if (marks >= 60)
                grade = "C";
            else if (marks >= 50)
                grade = "D";
            else
                grade = "Fail";

            string percentage = marks + "%";

            try
            {
                MySqlConnection con = DatabaseHelper.GetConnection();
                con.Open();

                string query = "INSERT INTO marks (student_name, subject, marks, grade, percentage) VALUES (@name, @subject, @marks, @grade, @percentage)";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", txtStudentName.Text);
                cmd.Parameters.AddWithValue("@subject", txtSubject.Text);
                cmd.Parameters.AddWithValue("@marks", marks);
                cmd.Parameters.AddWithValue("@grade", grade);
                cmd.Parameters.AddWithValue("@percentage", percentage);
                cmd.ExecuteNonQuery();

                con.Close();

                LoadMarks();

                txtStudentName.Text = "";
                txtSubject.Text = "";
                txtMarks.Text = "";

                MessageBox.Show("Marks saved successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }
    }
}