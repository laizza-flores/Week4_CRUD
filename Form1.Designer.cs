
namespace Week4_CRUD
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblCategory;
        private Label lblHeading;
        private Label lblSubtitle;
        private Label lblCounterTitle;
        private Label lblCount;
        private Label lblInformation;
        private Label lblFullName;
        private Label lblCourse;
        private Label lblYearLevel;
        private Label lblDirectory;
        private Label lblStatus;

        private Panel pnlCounter;
        private Panel pnlInformation;
        private Panel pnlDirectory;
        private Panel pnlBottom;

        private TextBox txtFullName;
        private TextBox txtCourse;
        private TextBox txtYearLevel;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnClear;
        private Button btnRefresh;
        private Button btnDelete;

        private DataGridView dgvStudents;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblCategory = new Label();
            lblHeading = new Label();
            lblSubtitle = new Label();

            pnlCounter = new Panel();
            lblCounterTitle = new Label();
            lblCount = new Label();

            pnlInformation = new Panel();
            lblInformation = new Label();
            lblFullName = new Label();
            lblCourse = new Label();
            lblYearLevel = new Label();

            txtFullName = new TextBox();
            txtCourse = new TextBox();
            txtYearLevel = new TextBox();

            btnAdd = new Button();
            btnUpdate = new Button();
            btnClear = new Button();

            pnlDirectory = new Panel();
            lblDirectory = new Label();
            btnRefresh = new Button();
            dgvStudents = new DataGridView();

            pnlBottom = new Panel();
            lblStatus = new Label();
            btnDelete = new Button();

            pnlCounter.SuspendLayout();
            pnlInformation.SuspendLayout();
            pnlDirectory.SuspendLayout();
            pnlBottom.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)
                dgvStudents).BeginInit();

            SuspendLayout();

            // MAIN FORM
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 650);
            BackColor = Color.FromArgb(249, 246, 239);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "Form1";
            Text = "Campus Student Records";

            // CATEGORY LABEL
            lblCategory.AutoSize = true;
            lblCategory.Name = "lblCategory";
            lblCategory.Text =
                "CAMPUS SERVICES / RECORD MANAGEMENT";
            lblCategory.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCategory.ForeColor =
                Color.FromArgb(173, 99, 75);
            lblCategory.Location = new Point(30, 20);

            // MAIN HEADING
            lblHeading.AutoSize = true;
            lblHeading.Name = "lblHeading";
            lblHeading.Text = "Student Records";
            lblHeading.Font =
                new Font("Segoe UI", 26F, FontStyle.Bold);
            lblHeading.ForeColor =
                Color.FromArgb(64, 60, 51);
            lblHeading.Location = new Point(25, 43);

            // SUBTITLE
            lblSubtitle.AutoSize = true;
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text =
                "Manage student information in one workspace.";
            lblSubtitle.ForeColor =
                Color.FromArgb(133, 122, 110);
            lblSubtitle.Location = new Point(30, 100);

            // COUNTER PANEL
            pnlCounter.Name = "pnlCounter";
            pnlCounter.BackColor =
                Color.FromArgb(238, 231, 219);
            pnlCounter.Location = new Point(790, 25);
            pnlCounter.Size = new Size(180, 100);
            pnlCounter.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;
            pnlCounter.TabStop = false;

            // COUNTER TITLE
            lblCounterTitle.Name = "lblCounterTitle";
            lblCounterTitle.Text = "TOTAL STUDENTS";
            lblCounterTitle.AutoSize = false;
            lblCounterTitle.Size = new Size(180, 25);
            lblCounterTitle.Location = new Point(0, 10);
            lblCounterTitle.TextAlign =
                ContentAlignment.MiddleCenter;
            lblCounterTitle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCounterTitle.ForeColor =
                Color.FromArgb(117, 107, 96);

            // STUDENT COUNT
            lblCount.Name = "lblCount";
            lblCount.Text = "00";
            lblCount.AutoSize = false;
            lblCount.Size = new Size(180, 55);
            lblCount.Location = new Point(0, 35);
            lblCount.TextAlign =
                ContentAlignment.MiddleCenter;
            lblCount.Font =
                new Font("Segoe UI", 28F, FontStyle.Bold);
            lblCount.ForeColor =
                Color.FromArgb(173, 99, 75);

            pnlCounter.Controls.Add(lblCounterTitle);
            pnlCounter.Controls.Add(lblCount);

            // INFORMATION PANEL
            pnlInformation.Name = "pnlInformation";
            pnlInformation.BackColor =
                Color.FromArgb(238, 231, 219);
            pnlInformation.Location = new Point(30, 145);
            pnlInformation.Size = new Size(940, 180);
            pnlInformation.TabIndex = 0;
            pnlInformation.TabStop = false;

            // INFORMATION HEADING
            lblInformation.Name = "lblInformation";
            lblInformation.Text = "Student Information";
            lblInformation.AutoSize = true;
            lblInformation.Font =
                new Font("Segoe UI", 15F, FontStyle.Bold);
            lblInformation.ForeColor =
                Color.FromArgb(64, 60, 51);
            lblInformation.Location = new Point(20, 12);

            // FULL NAME LABEL
            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Full Name";
            lblFullName.AutoSize = true;
            lblFullName.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFullName.Location = new Point(20, 52);

            // COURSE LABEL
            lblCourse.Name = "lblCourse";
            lblCourse.Text = "Course";
            lblCourse.AutoSize = true;
            lblCourse.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCourse.Location = new Point(435, 52);

            // YEAR LEVEL LABEL
            lblYearLevel.Name = "lblYearLevel";
            lblYearLevel.Text = "Year Level";
            lblYearLevel.AutoSize = true;
            lblYearLevel.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            lblYearLevel.Location = new Point(725, 52);

            // FULL NAME TEXTBOX
            txtFullName.Name = "txtFullName";
            txtFullName.Location = new Point(20, 77);
            txtFullName.Size = new Size(395, 35);
            txtFullName.Font = new Font("Segoe UI", 12F);
            txtFullName.PlaceholderText =
                "Enter full name...";
            txtFullName.MaxLength = 32767;
            txtFullName.TabIndex = 0;

            // COURSE TEXTBOX
            txtCourse.Name = "txtCourse";
            txtCourse.Location = new Point(435, 77);
            txtCourse.Size = new Size(270, 35);
            txtCourse.Font = new Font("Segoe UI", 12F);
            txtCourse.PlaceholderText = "Enter course...";
            txtCourse.MaxLength = 32767;
            txtCourse.TabIndex = 1;

            // YEAR LEVEL TEXTBOX
            txtYearLevel.Name = "txtYearLevel";
            txtYearLevel.Location = new Point(725, 77);
            txtYearLevel.Size = new Size(195, 35);
            txtYearLevel.Font = new Font("Segoe UI", 12F);
            txtYearLevel.PlaceholderText = "1–4";
            txtYearLevel.MaxLength = 32767;
            txtYearLevel.TabIndex = 2;

            // ADD BUTTON
            btnAdd.Name = "btnAdd";
            btnAdd.Text = "+ Add Student";
            btnAdd.Location = new Point(20, 125);
            btnAdd.Size = new Size(150, 38);
            btnAdd.BackColor =
                Color.FromArgb(173, 99, 75);
            btnAdd.ForeColor = Color.White;
            btnAdd.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.TabIndex = 3;
            btnAdd.UseVisualStyleBackColor = false;

            // UPDATE BUTTON
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Update Record";
            btnUpdate.Location = new Point(185, 125);
            btnUpdate.Size = new Size(150, 38);
            btnUpdate.BackColor =
                Color.FromArgb(64, 60, 51);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.TabIndex = 4;
            btnUpdate.UseVisualStyleBackColor = false;

            // CLEAR BUTTON
            btnClear.Name = "btnClear";
            btnClear.Text = "Clear Fields";
            btnClear.Location = new Point(350, 125);
            btnClear.Size = new Size(150, 38);
            btnClear.BackColor =
                Color.FromArgb(130, 119, 104);
            btnClear.ForeColor = Color.White;
            btnClear.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Cursor = Cursors.Hand;
            btnClear.TabIndex = 5;
            btnClear.UseVisualStyleBackColor = false;

            pnlInformation.Controls.Add(lblInformation);
            pnlInformation.Controls.Add(lblFullName);
            pnlInformation.Controls.Add(lblCourse);
            pnlInformation.Controls.Add(lblYearLevel);
            pnlInformation.Controls.Add(txtFullName);
            pnlInformation.Controls.Add(txtCourse);
            pnlInformation.Controls.Add(txtYearLevel);
            pnlInformation.Controls.Add(btnAdd);
            pnlInformation.Controls.Add(btnUpdate);
            pnlInformation.Controls.Add(btnClear);

            // DIRECTORY PANEL
            pnlDirectory.Name = "pnlDirectory";
            pnlDirectory.BackColor = Color.White;
            pnlDirectory.Location = new Point(30, 345);
            pnlDirectory.Size = new Size(940, 225);
            pnlDirectory.BorderStyle =
                BorderStyle.FixedSingle;
            pnlDirectory.TabIndex = 1;
            pnlDirectory.TabStop = false;

            // DIRECTORY HEADING
            lblDirectory.Name = "lblDirectory";
            lblDirectory.Text = "Student Directory";
            lblDirectory.AutoSize = true;
            lblDirectory.Font =
                new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDirectory.ForeColor =
                Color.FromArgb(64, 60, 51);
            lblDirectory.Location = new Point(15, 10);

            // REFRESH BUTTON
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Text = "Refresh Records";
            btnRefresh.Location = new Point(765, 10);
            btnRefresh.Size = new Size(155, 32);
            btnRefresh.BackColor =
                Color.FromArgb(238, 231, 219);
            btnRefresh.ForeColor =
                Color.FromArgb(64, 60, 51);
            btnRefresh.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.TabIndex = 1;
            btnRefresh.UseVisualStyleBackColor = false;

            // DATAGRIDVIEW
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Location = new Point(15, 50);
            dgvStudents.Size = new Size(905, 155);
            dgvStudents.BackgroundColor =
                Color.FromArgb(249, 246, 239);
            dgvStudents.BorderStyle =
                BorderStyle.FixedSingle;

            dgvStudents.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.AllowUserToResizeRows = false;
            dgvStudents.ReadOnly = true;
            dgvStudents.MultiSelect = false;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.EnableHeadersVisualStyles = false;

            dgvStudents.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvStudents.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor =
                        Color.FromArgb(64, 60, 51),
                    ForeColor = Color.White,
                    Font = new Font(
                        "Segoe UI", 10F, FontStyle.Bold),
                    SelectionBackColor =
                        Color.FromArgb(64, 60, 51),
                    SelectionForeColor = Color.White
                };

            dgvStudents.DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor =
                        Color.FromArgb(249, 246, 239),
                    ForeColor =
                        Color.FromArgb(64, 60, 51),
                    SelectionBackColor =
                        Color.FromArgb(173, 99, 75),
                    SelectionForeColor = Color.White,
                    Font = new Font("Segoe UI", 10F)
                };

            dgvStudents.AlternatingRowsDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor =
                        Color.FromArgb(238, 231, 219)
                };

            dgvStudents.RowTemplate.Height = 30;
            dgvStudents.TabIndex = 0;

            pnlDirectory.Controls.Add(lblDirectory);
            pnlDirectory.Controls.Add(btnRefresh);
            pnlDirectory.Controls.Add(dgvStudents);

            // BOTTOM PANEL
            pnlBottom.Name = "pnlBottom";
            pnlBottom.BackColor =
                Color.FromArgb(232, 224, 211);
            pnlBottom.Location = new Point(0, 590);
            pnlBottom.Size = new Size(1000, 60);
            pnlBottom.TabIndex = 2;
            pnlBottom.TabStop = false;

            // STATUS LABEL
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Status: Ready";
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 20);
            lblStatus.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.ForeColor =
                Color.FromArgb(81, 75, 64);

            // DELETE BUTTON
            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Delete Selected";
            btnDelete.Location = new Point(780, 10);
            btnDelete.Size = new Size(190, 40);
            btnDelete.BackColor =
                Color.FromArgb(150, 79, 67);
            btnDelete.ForeColor = Color.White;
            btnDelete.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.TabIndex = 0;
            btnDelete.UseVisualStyleBackColor = false;

            pnlBottom.Controls.Add(lblStatus);
            pnlBottom.Controls.Add(btnDelete);

            // ADD CONTROLS TO MAIN FORM
            Controls.Add(lblCategory);
            Controls.Add(lblHeading);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlCounter);
            Controls.Add(pnlInformation);
            Controls.Add(pnlDirectory);
            Controls.Add(pnlBottom);

            pnlCounter.ResumeLayout(false);
            pnlInformation.ResumeLayout(false);
            pnlInformation.PerformLayout();
            pnlDirectory.ResumeLayout(false);
            pnlDirectory.PerformLayout();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)
                dgvStudents).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
