using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ResultManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string role = "";

            if (rbTeacher.Checked)
                role = "teacher";
            else if (rbStudent.Checked)
                role = "student";
            else
            {
                MessageBox.Show("Please select Teacher or Student!");
                return;
            }

            try
            {
                MySqlConnection con = DatabaseHelper.GetConnection();
                con.Open();

                string query = "SELECT * FROM users WHERE username=@u AND password=@p AND role=@r";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                cmd.Parameters.AddWithValue("@r", role);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    if (role == "teacher")
                    {
                        TeacherForm teacherForm = new TeacherForm();
                        teacherForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        StudentForm studentForm = new StudentForm();
                        studentForm.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Wrong Username or Password!");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
    }
}