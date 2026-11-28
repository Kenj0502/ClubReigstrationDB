namespace ClubReigstrationDB
{
    partial class FrmClubRegistration
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            cmbProgram = new ComboBox();
            label7 = new Label();
            cmbGender = new ComboBox();
            label6 = new Label();
            txtMiddleName = new TextBox();
            label5 = new Label();
            txtFirstName = new TextBox();
            label4 = new Label();
            txtAge = new TextBox();
            label3 = new Label();
            txtLastName = new TextBox();
            label2 = new Label();
            txtStudentID = new TextBox();
            label1 = new Label();
            btnUpdate = new Button();
            btnRegister = new Button();
            label8 = new Label();
            dataGridView = new DataGridView();
            btnRefresh = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Silver;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(cmbProgram);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(cmbGender);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtMiddleName);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtFirstName);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtAge);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtLastName);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtStudentID);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(23, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(501, 217);
            panel1.TabIndex = 0;
            // 
            // cmbProgram
            // 
            cmbProgram.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbProgram.FormattingEnabled = true;
            cmbProgram.Items.AddRange(new object[] { "BS INFORMATION TECHNOLOGY", "BS COMPUTER ENGINEERING", "BS TOURISM MANAGEMENT", "BS CRIMINOLOGY" });
            cmbProgram.Location = new Point(176, 38);
            cmbProgram.Name = "cmbProgram";
            cmbProgram.Size = new Size(309, 25);
            cmbProgram.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(176, 12);
            label7.Name = "label7";
            label7.Size = new Size(61, 17);
            label7.TabIndex = 12;
            label7.Text = "Program";
            // 
            // cmbGender
            // 
            cmbGender.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cmbGender.Location = new Point(176, 174);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(80, 25);
            cmbGender.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(176, 146);
            label6.Name = "label6";
            label6.Size = new Size(52, 17);
            label6.TabIndex = 10;
            label6.Text = "Gender";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleName.Location = new Point(341, 106);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(144, 25);
            txtMiddleName.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(341, 78);
            label5.Name = "label5";
            label5.Size = new Size(85, 17);
            label5.TabIndex = 8;
            label5.Text = "MiddleName";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(176, 106);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(144, 25);
            txtFirstName.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(176, 78);
            label4.Name = "label4";
            label4.Size = new Size(70, 17);
            label4.TabIndex = 6;
            label4.Text = "FirstName";
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(13, 174);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(57, 25);
            txtAge.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(14, 146);
            label3.Name = "label3";
            label3.Size = new Size(32, 17);
            label3.TabIndex = 4;
            label3.Text = "Age";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(13, 106);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(144, 25);
            txtLastName.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(13, 78);
            label2.Name = "label2";
            label2.Size = new Size(68, 17);
            label2.TabIndex = 2;
            label2.Text = "LastName";
            // 
            // txtStudentID
            // 
            txtStudentID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStudentID.Location = new Point(13, 38);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(144, 25);
            txtStudentID.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(13, 12);
            label1.Name = "label1";
            label1.Size = new Size(69, 17);
            label1.TabIndex = 0;
            label1.Text = "StudentID";
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Silver;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderColor = Color.Gray;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatAppearance.MouseDownBackColor = Color.Black;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Location = new Point(540, 81);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(87, 36);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.Silver;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Location = new Point(540, 39);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(87, 36);
            btnRegister.TabIndex = 2;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(23, 252);
            label8.Name = "label8";
            label8.Size = new Size(81, 17);
            label8.TabIndex = 14;
            label8.Text = "List of Clubs";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.BackgroundColor = Color.Silver;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(23, 281);
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.Size = new Size(501, 140);
            dataGridView.TabIndex = 15;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Silver;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Location = new Point(540, 291);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(87, 36);
            btnRefresh.TabIndex = 16;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // FrmClubRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(642, 442);
            Controls.Add(btnRefresh);
            Controls.Add(dataGridView);
            Controls.Add(label8);
            Controls.Add(btnRegister);
            Controls.Add(btnUpdate);
            Controls.Add(panel1);
            Name = "FrmClubRegistration";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmClubRegistration";
            Load += FrmClubRegistration_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox txtMiddleName;
        private Label label5;
        private TextBox txtFirstName;
        private Label label4;
        private TextBox txtAge;
        private Label label3;
        private TextBox txtLastName;
        private Label label2;
        private TextBox txtStudentID;
        private ComboBox cmbProgram;
        private Label label7;
        private ComboBox cmbGender;
        private Label label6;
        private Button btnUpdate;
        private Button btnRegister;
        private Label label8;
        private DataGridView dataGridView;
        private Button btnRefresh;
    }
}
