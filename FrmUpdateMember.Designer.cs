namespace Cabrera_RegistrationDB
{
    partial class FrmUpdateMember
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblStudentId = new Label();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblMiddleName = new Label();
            txtMiddleName = new TextBox();
            lblAge = new Label();
            txtAge = new TextBox();
            lblGender = new Label();
            lblProgram = new Label();
            btnConfirm = new Button();
            cmbStudentId = new ComboBox();
            cmbProgram = new ComboBox();
            cmbGender = new ComboBox();
            SuspendLayout();
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.BackColor = Color.Gainsboro;
            lblStudentId.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblStudentId.ForeColor = SystemColors.ActiveCaptionText;
            lblStudentId.Location = new Point(40, 20);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(96, 23);
            lblStudentId.TabIndex = 0;
            lblStudentId.Text = "Student ID:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.BackColor = Color.Gainsboro;
            lblLastName.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblLastName.ForeColor = SystemColors.ActiveCaptionText;
            lblLastName.Location = new Point(40, 90);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(92, 23);
            lblLastName.TabIndex = 3;
            lblLastName.Text = "Last name:";
            // 
            // txtLastName
            // 
            txtLastName.BackColor = Color.White;
            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.ForeColor = Color.Black;
            txtLastName.Location = new Point(43, 115);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(353, 30);
            txtLastName.TabIndex = 4;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.BackColor = Color.Gainsboro;
            lblFirstName.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblFirstName.ForeColor = SystemColors.ActiveCaptionText;
            lblFirstName.Location = new Point(40, 160);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(97, 23);
            lblFirstName.TabIndex = 5;
            lblFirstName.Text = "First Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.BackColor = Color.White;
            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.ForeColor = Color.Black;
            txtFirstName.Location = new Point(43, 185);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(353, 30);
            txtFirstName.TabIndex = 6;
            // 
            // lblMiddleName
            // 
            lblMiddleName.AutoSize = true;
            lblMiddleName.BackColor = Color.Gainsboro;
            lblMiddleName.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblMiddleName.ForeColor = SystemColors.ActiveCaptionText;
            lblMiddleName.Location = new Point(40, 230);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Size = new Size(115, 23);
            lblMiddleName.TabIndex = 7;
            lblMiddleName.Text = "Middle name:";
            // 
            // txtMiddleName
            // 
            txtMiddleName.BackColor = Color.White;
            txtMiddleName.BorderStyle = BorderStyle.FixedSingle;
            txtMiddleName.ForeColor = Color.Black;
            txtMiddleName.Location = new Point(43, 255);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(353, 30);
            txtMiddleName.TabIndex = 8;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.BackColor = Color.Gainsboro;
            lblAge.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblAge.ForeColor = SystemColors.ActiveCaptionText;
            lblAge.Location = new Point(40, 300);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(44, 23);
            lblAge.TabIndex = 9;
            lblAge.Text = "Age:";
            // 
            // txtAge
            // 
            txtAge.BackColor = Color.White;
            txtAge.BorderStyle = BorderStyle.FixedSingle;
            txtAge.ForeColor = Color.Black;
            txtAge.Location = new Point(43, 325);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(140, 30);
            txtAge.TabIndex = 10;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.BackColor = Color.Gainsboro;
            lblGender.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblGender.ForeColor = SystemColors.ActiveCaptionText;
            lblGender.Location = new Point(40, 370);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(71, 23);
            lblGender.TabIndex = 11;
            lblGender.Text = "Gender:";
            // 
            // lblProgram
            // 
            lblProgram.AutoSize = true;
            lblProgram.BackColor = Color.Gainsboro;
            lblProgram.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            lblProgram.ForeColor = SystemColors.ActiveCaptionText;
            lblProgram.Location = new Point(40, 440);
            lblProgram.Name = "lblProgram";
            lblProgram.Size = new Size(80, 23);
            lblProgram.TabIndex = 14;
            lblProgram.Text = "Program:";
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.Silver;
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.FromArgb(18, 22, 28);
            btnConfirm.Location = new Point(142, 523);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(150, 40);
            btnConfirm.TabIndex = 15;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // cmbStudentId
            // 
            cmbStudentId.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudentId.ForeColor = Color.Black;
            cmbStudentId.FormattingEnabled = true;
            cmbStudentId.Location = new Point(43, 46);
            cmbStudentId.Name = "cmbStudentId";
            cmbStudentId.Size = new Size(353, 31);
            cmbStudentId.TabIndex = 16;
            cmbStudentId.SelectedIndexChanged += cmbStudentId_SelectedIndexChanged;
            // 
            // cmbProgram
            // 
            cmbProgram.BackColor = Color.White;
            cmbProgram.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProgram.ForeColor = Color.Black;
            cmbProgram.FormattingEnabled = true;
            cmbProgram.Location = new Point(43, 466);
            cmbProgram.Name = "cmbProgram";
            cmbProgram.Size = new Size(353, 31);
            cmbProgram.TabIndex = 17;
            // 
            // cmbGender
            // 
            cmbGender.BackColor = Color.FromArgb(44, 50, 60);
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.ForeColor = Color.Black;
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(43, 395);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(233, 31);
            cmbGender.TabIndex = 12;
            // 
            // FrmUpdateMember
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(434, 601);
            Controls.Add(cmbProgram);
            Controls.Add(cmbStudentId);
            Controls.Add(btnConfirm);
            Controls.Add(lblProgram);
            Controls.Add(cmbGender);
            Controls.Add(lblGender);
            Controls.Add(txtAge);
            Controls.Add(lblAge);
            Controls.Add(txtMiddleName);
            Controls.Add(lblMiddleName);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Controls.Add(lblStudentId);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmUpdateMember";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Update Member";
            Load += FrmUpdateMember_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentId;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblMiddleName;
        private TextBox txtMiddleName;
        private Label lblAge;
        private TextBox txtAge;
        private Label lblGender;
        private Label lblProgram;
        private Button btnConfirm;
        private ComboBox cmbStudentId;
        private ComboBox cmbProgram;
        private ComboBox cmbGender;
    }
}