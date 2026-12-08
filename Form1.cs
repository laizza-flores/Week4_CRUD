
using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week4_CRUD
{
    public partial class Form1 : Form
    {
        private readonly StudentRepository repository =
            new StudentRepository();

        public Form1()
        {
            InitializeComponent();

            // Connect events
            btnAdd.Click -= btnAdd_Click;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;

            btnClear.Click -= btnClear_Click;
            btnClear.Click += btnClear_Click;

            btnRefresh.Click -= btnRefresh_Click;
            btnRefresh.Click += btnRefresh_Click;

            dgvStudents.CellClick -= dgvStudents_CellClick;
            dgvStudents.CellClick += dgvStudents_CellClick;

            Load -= Form1_Load;
            Load += Form1_Load;

            // Configure DataGridView
            dgvStudents.AutoGenerateColumns = true;
            dgvStudents.ReadOnly = true;
            dgvStudents.MultiSelect = false;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;

            dgvStudents.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvStudents.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadStudents();
            txtFullName.Focus();
        }

        // READ
        private void LoadStudents()
        {
            try
            {
                var students = repository.GetAll();

                dgvStudents.DataSource = null;
                dgvStudents.DataSource = students;

                dgvStudents.Columns["StudentId"].HeaderText =
                    "Student ID";

                dgvStudents.Columns["FullName"].HeaderText =
                    "Full Name";

                dgvStudents.Columns["Course"].HeaderText =
                    "Course";

                dgvStudents.Columns["YearLevel"].HeaderText =
                    "Year Level";

                lblCount.Text = students.Count.ToString("D2");

                dgvStudents.ClearSelection();
                dgvStudents.CurrentCell = null;

                lblStatus.Text =
                    "Status: Student records loaded successfully.";
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // INPUT VALIDATION
        private bool ValidateInput(out int yearLevel)
        {
            yearLevel = 0;

            string fullName = txtFullName.Text.Trim();
            string course = txtCourse.Text.Trim();
            string year = txtYearLevel.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(course) ||
                string.IsNullOrWhiteSpace(year))
            {
                ShowWarning("Please complete all required fields.");
                return false;
            }

            if (fullName.Length > 100)
            {
                ShowWarning(
                    "Full name must not exceed 100 characters.");

                txtFullName.Focus();
                return false;
            }

            if (course.Length > 20)
            {
                ShowWarning(
                    "Course must not exceed 20 characters.");

                txtCourse.Focus();
                return false;
            }

            if (!int.TryParse(year, out yearLevel))
            {
                ShowWarning(
                    "Please enter a valid whole number for year level.");

                txtYearLevel.Focus();
                return false;
            }

            if (yearLevel < 1 || yearLevel > 4)
            {
                ShowWarning("Year level must be between 1 and 4.");

                txtYearLevel.Focus();
                return false;
            }

            return true;
        }

        // CREATE
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out int yearLevel))
                return;

            Student student = new Student
            {
                FullName = txtFullName.Text.Trim(),
                Course = txtCourse.Text.Trim(),
                YearLevel = yearLevel
            };

            try
            {
                if (repository.Add(student))
                {
                    ClearFields();
                    LoadStudents();

                    lblStatus.Text =
                        "Status: Student added successfully.";

                    MessageBox.Show(
                        "Student added successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    ShowWarning("The student could not be added.");
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // SELECT RECORD
        private Student? GetSelectedStudent()
        {
            if (dgvStudents.SelectedRows.Count == 0)
                return null;

            return dgvStudents.SelectedRows[0]
                .DataBoundItem as Student;
        }

        private void dgvStudents_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Student? student =
                dgvStudents.Rows[e.RowIndex].DataBoundItem
                as Student;

            if (student == null)
                return;

            txtFullName.Text = student.FullName;
            txtCourse.Text = student.Course;
            txtYearLevel.Text = student.YearLevel.ToString();

            lblStatus.Text =
                "Status: Selected Student ID " + student.StudentId;
        }

        // UPDATE
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            Student? selected = GetSelectedStudent();

            if (selected == null)
            {
                ShowWarning("Please select a student to update.");
                return;
            }

            if (!ValidateInput(out int yearLevel))
                return;

            Student student = new Student
            {
                StudentId = selected.StudentId,
                FullName = txtFullName.Text.Trim(),
                Course = txtCourse.Text.Trim(),
                YearLevel = yearLevel
            };

            try
            {
                if (repository.Update(student))
                {
                    ClearFields();
                    LoadStudents();

                    lblStatus.Text =
                        "Status: Student updated successfully.";

                    MessageBox.Show(
                        "Student record updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    ShowWarning("The selected record was not updated.");
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // DELETE
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            Student? student = GetSelectedStudent();

            if (student == null)
            {
                ShowWarning("Please select a student to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete the record of " + student.FullName + "?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                lblStatus.Text = "Status: Deletion canceled.";
                return;
            }

            try
            {
                if (repository.Delete(student.StudentId))
                {
                    ClearFields();
                    LoadStudents();

                    lblStatus.Text =
                        "Status: Student deleted successfully.";

                    MessageBox.Show(
                        "Student record deleted successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    ShowWarning("The selected record was not deleted.");
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // CLEAR
        private void ClearFields()
        {
            txtFullName.Clear();
            txtCourse.Clear();
            txtYearLevel.Clear();

            dgvStudents.ClearSelection();
            dgvStudents.CurrentCell = null;

            txtFullName.Focus();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
            lblStatus.Text = "Status: Input fields cleared.";
        }

        // REFRESH
        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            ClearFields();
            LoadStudents();
        }

        // WARNING MESSAGE
        private void ShowWarning(string message)
        {
            lblStatus.Text = "Status: " + message;

            MessageBox.Show(
                message,
                "Validation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        // DATABASE ERROR
        private void ShowDatabaseError()
        {
            lblStatus.Text = "Status: Database operation failed.";

            MessageBox.Show(
                "Unable to complete the database operation. " +
                "Please check the database connection and try again.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
