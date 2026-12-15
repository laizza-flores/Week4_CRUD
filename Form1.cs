
using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week4_CRUD
{
    public partial class Form1 : Form
    {
        private readonly StudentRepository repository =
            new StudentRepository();

        private string signedInUser = "";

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

            btnExport.Click -= btnExport_Click;
            btnExport.Click += btnExport_Click;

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

        // SIGNED-IN USER AND VERSION
        public Form1(string username) : this()
        {
            signedInUser = username;

            this.Text = "Campus Student Records - " +
                username + " | Version " +
                Application.ProductVersion.Split('+')[0];
        }

        // FORM LOAD
        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadStudents();
            LoadSavedCourse();

            AppLogger.Log("INFO",
                $"Main form opened by {signedInUser}");

            txtFullName.Focus();
        }

        // READ STUDENT RECORDS
        private void LoadStudents()
        {
            try
            {
                var students = repository.GetAll();

                dgvStudents.DataSource = null;
                dgvStudents.DataSource = students;

                if (dgvStudents.Columns["StudentId"] is
                    DataGridViewColumn idColumn)
                {
                    idColumn.HeaderText = "Student ID";
                }

                if (dgvStudents.Columns["FullName"] is
                    DataGridViewColumn nameColumn)
                {
                    nameColumn.HeaderText = "Full Name";
                }

                if (dgvStudents.Columns["Course"] is
                    DataGridViewColumn courseColumn)
                {
                    courseColumn.HeaderText = "Course";
                }

                if (dgvStudents.Columns["YearLevel"] is
                    DataGridViewColumn yearColumn)
                {
                    yearColumn.HeaderText = "Year Level";
                }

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
        // Improved for Week 7-8
        private bool ValidateInput(out int yearLevel)
        {
            yearLevel = 0;

            string fullName = txtFullName.Text.Trim();
            string course = txtCourse.Text.Trim();
            string year = txtYearLevel.Text.Trim();

            // Check if full name is empty
            if (string.IsNullOrWhiteSpace(fullName))
            {
                ShowWarning(
                    "Please enter the student's full name.");

                txtFullName.Focus();
                return false;
            }

            // Check if course is empty
            if (string.IsNullOrWhiteSpace(course))
            {
                ShowWarning(
                    "Please enter the student's course.");

                txtCourse.Focus();
                return false;
            }

            // Check if year level is empty
            if (string.IsNullOrWhiteSpace(year))
            {
                ShowWarning(
                    "Please enter the year level.");

                txtYearLevel.Focus();
                return false;
            }

            // Check full name length
            if (fullName.Length > 100)
            {
                ShowWarning(
                    "Full name must not exceed 100 characters.");

                txtFullName.Focus();
                return false;
            }

            // Check course length
            if (course.Length > 20)
            {
                ShowWarning(
                    "Course must not exceed 20 characters.");

                txtCourse.Focus();
                return false;
            }

            // Check if year level is numeric
            if (!int.TryParse(year, out yearLevel))
            {
                ShowWarning(
                    "Please enter a valid whole number for year level.");

                txtYearLevel.Focus();
                return false;
            }

            // Check valid year level range
            if (yearLevel < 1 || yearLevel > 4)
            {
                ShowWarning(
                    "Year level must be between 1 and 4.");

                txtYearLevel.Focus();
                return false;
            }

            return true;
        }

        // CREATE STUDENT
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
                    SaveLastCourse(student.Course);

                    AppLogger.Log("INFO",
                        $"Student added by {signedInUser}");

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
                    ShowWarning(
                        "The student could not be added.");
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // GET SELECTED STUDENT
        private Student? GetSelectedStudent()
        {
            if (dgvStudents.SelectedRows.Count == 0)
                return null;

            return dgvStudents.SelectedRows[0]
                .DataBoundItem as Student;
        }

        // SELECT STUDENT RECORD
        private void dgvStudents_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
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
                "Status: Selected Student ID " +
                student.StudentId;
        }

        // UPDATE STUDENT
        private void btnUpdate_Click(
            object? sender, EventArgs e)
        {
            Student? selected = GetSelectedStudent();

            if (selected == null)
            {
                ShowWarning(
                    "Please select a student to update.");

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
                    SaveLastCourse(student.Course);

                    AppLogger.Log("INFO",
                        $"Student ID {student.StudentId} " +
                        $"updated by {signedInUser}");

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
                    ShowWarning(
                        "The selected record was not updated.");
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // DELETE STUDENT
        private void btnDelete_Click(
            object? sender, EventArgs e)
        {
            Student? student = GetSelectedStudent();

            if (student == null)
            {
                ShowWarning(
                    "Please select a student to delete.");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete the record of " +
                student.FullName + "?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                lblStatus.Text =
                    "Status: Deletion canceled.";

                AppLogger.Log("INFO",
                    $"Deletion canceled by {signedInUser}");

                return;
            }

            try
            {
                if (repository.Delete(student.StudentId))
                {
                    AppLogger.Log("INFO",
                        $"Student ID {student.StudentId} " +
                        $"deleted by {signedInUser}");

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
                    ShowWarning(
                        "The selected record was not deleted.");
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // CLEAR INPUT FIELDS
        private void ClearFields()
        {
            txtFullName.Clear();
            txtCourse.Clear();
            txtYearLevel.Clear();

            dgvStudents.ClearSelection();
            dgvStudents.CurrentCell = null;

            txtFullName.Focus();
        }

        private void btnClear_Click(
            object? sender, EventArgs e)
        {
            ClearFields();

            lblStatus.Text =
                "Status: Input fields cleared.";
        }

        // REFRESH RECORDS
        private void btnRefresh_Click(
            object? sender, EventArgs e)
        {
            ClearFields();
            LoadStudents();

            AppLogger.Log("INFO",
                $"Records refreshed by {signedInUser}");
        }

        // SAVE LAST COURSE TO APPDATA
        private void SaveLastCourse(string course)
        {
            try
            {
                AppSettings.SaveCourse(course);

                AppLogger.Log("INFO",
                    $"Course setting saved by {signedInUser}");
            }
            catch (UnauthorizedAccessException)
            {
                AppLogger.Log("ERROR",
                    $"Settings save failed: {signedInUser}");

                MessageBox.Show(
                    "Unable to save settings. Access denied.",
                    "File Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (IOException)
            {
                AppLogger.Log("ERROR",
                    $"Settings save failed: {signedInUser}");

                MessageBox.Show(
                    "Unable to save the course setting.",
                    "File Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // LOAD SAVED COURSE FROM APPDATA
        private void LoadSavedCourse()
        {
            try
            {
                txtCourse.Text = AppSettings.LoadCourse();
            }
            catch (UnauthorizedAccessException)
            {
                AppLogger.Log("ERROR",
                    $"Settings access denied: {signedInUser}");

                MessageBox.Show(
                    "Unable to access saved settings.",
                    "File Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (IOException)
            {
                AppLogger.Log("ERROR",
                    $"Settings read failed: {signedInUser}");

                MessageBox.Show(
                    "Unable to load the saved course.",
                    "File Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // EXPORT CSV REPORT
        private void btnExport_Click(
            object? sender, EventArgs e)
        {
            using SaveFileDialog dialog =
                new SaveFileDialog();

            dialog.Title = "Export Student Records";
            dialog.Filter = "CSV Files (*.csv)|*.csv";
            dialog.FileName = "StudentRecords.csv";
            dialog.DefaultExt = "csv";
            dialog.AddExtension = true;

            dialog.InitialDirectory =
                Environment.GetFolderPath(
                    Environment.SpecialFolder.MyDocuments);

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                lblStatus.Text =
                    "Status: Export canceled.";

                return;
            }

            try
            {
                var students = repository.GetAll();

                StringBuilder csv = new StringBuilder();

                // CSV header
                csv.AppendLine(
                    "Student ID,Full Name,Course,Year Level");

                // CSV records
                foreach (var student in students)
                {
                    csv.AppendLine(
                        $"{student.StudentId}," +
                        $"{CsvField(student.FullName)}," +
                        $"{CsvField(student.Course)}," +
                        $"{student.YearLevel}");
                }

                File.WriteAllText(
                    dialog.FileName,
                    csv.ToString(),
                    new UTF8Encoding(true));

                AppLogger.Log("INFO",
                    $"CSV report exported by {signedInUser}");

                lblStatus.Text =
                    "Status: Student records exported successfully.";

                MessageBox.Show(
                    "Student records exported successfully.\n\n" +
                    "Saved to:\n" + dialog.FileName,
                    "Export Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException)
            {
                AppLogger.Log("ERROR",
                    $"CSV export access denied: {signedInUser}");

                lblStatus.Text =
                    "Status: CSV export failed.";

                MessageBox.Show(
                    "Access denied. Please choose another folder.",
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (IOException)
            {
                AppLogger.Log("ERROR",
                    $"CSV export failed: {signedInUser}");

                lblStatus.Text =
                    "Status: CSV export failed.";

                MessageBox.Show(
                    "Unable to save the CSV report. " +
                    "Make sure the file is not open in Excel.",
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // CSV FIELD FORMATTING
        private string CsvField(string value)
        {
            value = value ?? "";

            string trimmed = value.TrimStart();

            // Reduce spreadsheet formula injection risks
            if (trimmed.StartsWith("=") ||
                trimmed.StartsWith("+") ||
                trimmed.StartsWith("-") ||
                trimmed.StartsWith("@") ||
                value.StartsWith("\t") ||
                value.StartsWith("\r") ||
                value.StartsWith("\n"))
            {
                value = "'" + value;
            }

            // Preserve commas and quotation marks
            return "\"" +
                value.Replace("\"", "\"\"") +
                "\"";
        }

        // WARNING MESSAGE
        private void ShowWarning(string message)
        {
            AppLogger.Log("WARNING",
                $"{signedInUser}: {message}");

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
            AppLogger.Log("ERROR",
                $"Database operation failed: {signedInUser}");

            lblStatus.Text =
                "Status: Database operation failed.";

            MessageBox.Show(
                "Unable to complete the database operation. " +
                "Please check the database connection and try again.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
