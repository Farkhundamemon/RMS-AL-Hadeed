using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ResultManagementSystem
{
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtStudentSearch.Text == "")
            {
                MessageBox.Show("Please enter your name!");
                return;
            }

            try
            {
                dgvStudentResult.Rows.Clear();

                MySqlConnection con = DatabaseHelper.GetConnection();
                con.Open();

                string query = "SELECT student_name, subject, marks, grade, percentage FROM marks WHERE student_name=@name";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", txtStudentSearch.Text);

                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    dgvStudentResult.Rows.Add(
                        reader["student_name"].ToString(),
                        reader["subject"].ToString(),
                        reader["marks"].ToString(),
                        reader["grade"].ToString(),
                        reader["percentage"].ToString()
                    );
                }

                con.Close();

                if (dgvStudentResult.Rows.Count == 0)
                {
                    MessageBox.Show("No result found for this student!");
                }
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
            this.Close();
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (dgvStudentResult.Rows.Count == 0)
            {
                MessageBox.Show("No result to download! Please search first.");
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "PDF File|*.pdf";
            saveDialog.FileName = txtStudentSearch.Text + "_Result";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document();
                iTextSharp.text.pdf.PdfWriter.GetInstance(pdfDoc, new System.IO.FileStream(saveDialog.FileName, System.IO.FileMode.Create));
                pdfDoc.Open();

                // Title
                iTextSharp.text.Font titleFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 18, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font headingFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font normalFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 11);

                pdfDoc.Add(new iTextSharp.text.Paragraph("AL-HADEED SCHOOL", titleFont) { Alignment = iTextSharp.text.Element.ALIGN_CENTER });
                pdfDoc.Add(new iTextSharp.text.Paragraph("Result Management System", headingFont) { Alignment = iTextSharp.text.Element.ALIGN_CENTER });
                pdfDoc.Add(new iTextSharp.text.Paragraph(" "));
                pdfDoc.Add(new iTextSharp.text.Paragraph("Student Name: " + txtStudentSearch.Text, headingFont));
                pdfDoc.Add(new iTextSharp.text.Paragraph("Date: " + DateTime.Now.ToString("dd/MM/yyyy"), normalFont));
                pdfDoc.Add(new iTextSharp.text.Paragraph(" "));

                // Table
                iTextSharp.text.pdf.PdfPTable table = new iTextSharp.text.pdf.PdfPTable(5);
                table.WidthPercentage = 100;

                // Header
                string[] headers = { "Student Name", "Subject", "Marks", "Grade", "Percentage" };
                foreach (string h in headers)
                {
                    iTextSharp.text.pdf.PdfPCell cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(h, headingFont));
                    cell.BackgroundColor = new iTextSharp.text.BaseColor(114, 47, 55);
                    cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                    cell.Padding = 8;
                    iTextSharp.text.Font whiteFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 11, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.WHITE);
                    cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(h, whiteFont));
                    cell.BackgroundColor = new iTextSharp.text.BaseColor(114, 47, 55);
                    cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                    cell.Padding = 8;
                    table.AddCell(cell);
                }

                // Data rows
                bool alternate = false;
                foreach (DataGridViewRow row in dgvStudentResult.Rows)
                {
                    if (row.Cells[0].Value != null)
                    {
                        iTextSharp.text.BaseColor rowColor = alternate ?
                            new iTextSharp.text.BaseColor(245, 240, 232) :
                            iTextSharp.text.BaseColor.WHITE;

                        for (int i = 0; i < 5; i++)
                        {
                            iTextSharp.text.pdf.PdfPCell cell = new iTextSharp.text.pdf.PdfPCell(
                                new iTextSharp.text.Phrase(row.Cells[i].Value.ToString(), normalFont));
                            cell.BackgroundColor = rowColor;
                            cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                            cell.Padding = 6;
                            table.AddCell(cell);
                        }
                        alternate = !alternate;
                    }
                }

                pdfDoc.Add(table);
                pdfDoc.Add(new iTextSharp.text.Paragraph(" "));
                pdfDoc.Add(new iTextSharp.text.Paragraph("Best of Luck!", headingFont) { Alignment = iTextSharp.text.Element.ALIGN_CENTER });

                pdfDoc.Close();
                MessageBox.Show("Result PDF downloaded successfully!\nSaved at: " + saveDialog.FileName);
            }
        }
    }
}