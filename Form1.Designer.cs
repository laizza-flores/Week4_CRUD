#nullable disable

namespace Week4_CRUD
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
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
            btnExport = new Button();
            lblDirectory = new Label();
            btnRefresh = new Button();
            dgvStudents = new DataGridView();
            pnlBottom = new Panel();
            lblStatus = new Label();
            btnDelete = new Button();
            pnlCounter.SuspendLayout();
            pnlInformation.SuspendLayout();
            pnlDirectory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(173, 99, 75);
            lblCategory.Location = new Point(30, 20);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(375, 23);
            lblCategory.TabIndex = 0;
            lblCategory.Text = "CAMPUS SERVICES / RECORD MANAGEMENT";
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblHeading.ForeColor = Color.FromArgb(64, 60, 51);
            lblHeading.Location = new Point(25, 43);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(540, 60);
            lblHeading.TabIndex = 1;
            lblHeading.Text = "Campus Student Records";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.FromArgb(133, 122, 110);
            lblSubtitle.Location = new Point(30, 100);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(370, 23);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Manage student information in one workspace.";
            // 
            // pnlCounter
            // 
            pnlCounter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlCounter.BackColor = Color.FromArgb(238, 231, 219);
            pnlCounter.Controls.Add(lblCounterTitle);
            pnlCounter.Controls.Add(lblCount);
            pnlCounter.Location = new Point(790, 25);
            pnlCounter.Name = "pnlCounter";
            pnlCounter.Size = new Size(180, 100);
            pnlCounter.TabIndex = 3;
            // 
            // lblCounterTitle
            // 
            lblCounterTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCounterTitle.ForeColor = Color.FromArgb(117, 107, 96);
            lblCounterTitle.Location = new Point(0, 10);
            lblCounterTitle.Name = "lblCounterTitle";
            lblCounterTitle.Size = new Size(180, 25);
            lblCounterTitle.TabIndex = 0;
            lblCounterTitle.Text = "TOTAL STUDENTS";
            lblCounterTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCount
            // 
            lblCount.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblCount.ForeColor = Color.FromArgb(173, 99, 75);
            lblCount.Location = new Point(0, 35);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(180, 55);
            lblCount.TabIndex = 1;
            lblCount.Text = "00";
            lblCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlInformation
            // 
            pnlInformation.BackColor = Color.FromArgb(238, 231, 219);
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
            pnlInformation.Location = new Point(30, 145);
            pnlInformation.Name = "pnlInformation";
            pnlInformation.Size = new Size(940, 180);
            pnlInformation.TabIndex = 0;
            // 
            // lblInformation
            // 
            lblInformation.AutoSize = true;
            lblInformation.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblInformation.ForeColor = Color.FromArgb(64, 60, 51);
            lblInformation.Location = new Point(20, 12);
            lblInformation.Name = "lblInformation";
            lblInformation.Size = new Size(255, 35);
            lblInformation.TabIndex = 0;
            lblInformation.Text = "Student Information";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFullName.Location = new Point(20, 52);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(91, 23);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Full Name";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCourse.Location = new Point(435, 52);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(64, 23);
            lblCourse.TabIndex = 2;
            lblCourse.Text = "Course";
            // 
            // lblYearLevel
            // 
            lblYearLevel.AutoSize = true;
            lblYearLevel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblYearLevel.Location = new Point(725, 52);
            lblYearLevel.Name = "lblYearLevel";
            lblYearLevel.Size = new Size(89, 23);
            lblYearLevel.TabIndex = 3;
            lblYearLevel.Text = "Year Level";
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 12F);
            txtFullName.Location = new Point(20, 77);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Enter full name...";
            txtFullName.Size = new Size(395, 34);
            txtFullName.TabIndex = 0;
            // 
            // txtCourse
            // 
            txtCourse.Font = new Font("Segoe UI", 12F);
            txtCourse.Location = new Point(435, 77);
            txtCourse.Name = "txtCourse";
            txtCourse.PlaceholderText = "Enter course...";
            txtCourse.Size = new Size(270, 34);
            txtCourse.TabIndex = 1;
            // 
            // txtYearLevel
            // 
            txtYearLevel.Font = new Font("Segoe UI", 12F);
            txtYearLevel.Location = new Point(725, 77);
            txtYearLevel.Name = "txtYearLevel";
            txtYearLevel.PlaceholderText = "1–4";
            txtYearLevel.Size = new Size(195, 34);
            txtYearLevel.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(173, 99, 75);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(20, 125);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 38);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "+ Add Student";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(64, 60, 51);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(185, 125);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(150, 38);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update Record";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(130, 119, 104);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(350, 125);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(150, 38);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear Fields";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // pnlDirectory
            // 
            pnlDirectory.BackColor = Color.White;
            pnlDirectory.BorderStyle = BorderStyle.FixedSingle;
            pnlDirectory.Controls.Add(btnExport);
            pnlDirectory.Controls.Add(lblDirectory);
            pnlDirectory.Controls.Add(btnRefresh);
            pnlDirectory.Controls.Add(dgvStudents);
            pnlDirectory.Location = new Point(30, 345);
            pnlDirectory.Name = "pnlDirectory";
            pnlDirectory.Size = new Size(940, 225);
            pnlDirectory.TabIndex = 1;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(173, 99, 75);
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(595, 10);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(155, 32);
            btnExport.TabIndex = 2;
            btnExport.Text = "Export CSV";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // lblDirectory
            // 
            lblDirectory.AutoSize = true;
            lblDirectory.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDirectory.ForeColor = Color.FromArgb(64, 60, 51);
            lblDirectory.Location = new Point(15, 10);
            lblDirectory.Name = "lblDirectory";
            lblDirectory.Size = new Size(217, 32);
            lblDirectory.TabIndex = 0;
            lblDirectory.Text = "Student Directory";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(238, 231, 219);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(64, 60, 51);
            btnRefresh.Location = new Point(765, 10);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(155, 32);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh Records";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.AllowUserToResizeRows = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = Color.FromArgb(249, 246, 239);
            dgvStudents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvStudents.ColumnHeadersHeight = 29;
            dgvStudents.EnableHeadersVisualStyles = false;
            dgvStudents.Location = new Point(15, 50);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.RowTemplate.Height = 30;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(905, 155);
            dgvStudents.TabIndex = 0;
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.FromArgb(232, 224, 211);
            pnlBottom.Controls.Add(lblStatus);
            pnlBottom.Controls.Add(btnDelete);
            pnlBottom.Location = new Point(0, 590);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1000, 60);
            pnlBottom.TabIndex = 2;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(81, 75, 64);
            lblStatus.Location = new Point(30, 20);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(119, 23);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Status: Ready";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(150, 79, 67);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(780, 10);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(190, 40);
            btnDelete.TabIndex = 0;
            btnDelete.Text = "Delete Selected";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 246, 239);
            ClientSize = new Size(1000, 650);
            Controls.Add(lblCategory);
            Controls.Add(lblHeading);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlCounter);
            Controls.Add(pnlInformation);
            Controls.Add(pnlDirectory);
            Controls.Add(pnlBottom);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Campus Student Records";
            pnlCounter.ResumeLayout(false);
            pnlInformation.ResumeLayout(false);
            pnlInformation.PerformLayout();
            pnlDirectory.ResumeLayout(false);
            pnlDirectory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Button btnExport;
    }
}
