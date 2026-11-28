namespace ClubReigstrationDB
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
            panel1 = new Panel();
            cbStudentID = new ComboBox();
            cbProgram = new ComboBox();
            label7 = new Label();
            cbGender = new ComboBox();
            label6 = new Label();
            txtAg = new TextBox();
            label5 = new Label();
            txtMdn = new TextBox();
            label4 = new Label();
            txtFn = new TextBox();
            label3 = new Label();
            txtLn = new TextBox();
            label2 = new Label();
            label1 = new Label();
            btnConfirm = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Silver;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(cbStudentID);
            panel1.Controls.Add(cbProgram);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(cbGender);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtAg);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtMdn);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtFn);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtLn);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(26, 24);
            panel1.Name = "panel1";
            panel1.Size = new Size(234, 393);
            panel1.TabIndex = 0;
            // 
            // cbStudentID
            // 
            cbStudentID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbStudentID.FormattingEnabled = true;
            cbStudentID.Location = new Point(14, 37);
            cbStudentID.Name = "cbStudentID";
            cbStudentID.Size = new Size(202, 25);
            cbStudentID.TabIndex = 14;
            cbStudentID.SelectedIndexChanged += cbStudentID_SelectedIndexChanged;
            // 
            // cbProgram
            // 
            cbProgram.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbProgram.FormattingEnabled = true;
            cbProgram.Items.AddRange(new object[] { "BS INFORMATION TECHNOLOGY", "BS COMPUTER ENGINEERING", "BS TOURISM MANAGEMENT", "BS CRIMINOLOGY" });
            cbProgram.Location = new Point(14, 325);
            cbProgram.Name = "cbProgram";
            cbProgram.Size = new Size(68, 25);
            cbProgram.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(15, 305);
            label7.Name = "label7";
            label7.Size = new Size(61, 17);
            label7.TabIndex = 12;
            label7.Text = "Program";
            // 
            // cbGender
            // 
            cbGender.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbGender.FormattingEnabled = true;
            cbGender.Items.AddRange(new object[] { "Male", "Female" });
            cbGender.Location = new Point(14, 277);
            cbGender.Name = "cbGender";
            cbGender.Size = new Size(68, 25);
            cbGender.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(15, 257);
            label6.Name = "label6";
            label6.Size = new Size(52, 17);
            label6.TabIndex = 10;
            label6.Text = "Gender";
            // 
            // txtAg
            // 
            txtAg.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAg.Location = new Point(14, 229);
            txtAg.Name = "txtAg";
            txtAg.Size = new Size(70, 25);
            txtAg.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(15, 209);
            label5.Name = "label5";
            label5.Size = new Size(32, 17);
            label5.TabIndex = 8;
            label5.Text = "Age";
            // 
            // txtMdn
            // 
            txtMdn.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMdn.Location = new Point(14, 181);
            txtMdn.Name = "txtMdn";
            txtMdn.Size = new Size(202, 25);
            txtMdn.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(15, 161);
            label4.Name = "label4";
            label4.Size = new Size(85, 17);
            label4.TabIndex = 6;
            label4.Text = "MiddleName";
            // 
            // txtFn
            // 
            txtFn.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFn.Location = new Point(14, 133);
            txtFn.Name = "txtFn";
            txtFn.Size = new Size(202, 25);
            txtFn.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(14, 113);
            label3.Name = "label3";
            label3.Size = new Size(70, 17);
            label3.TabIndex = 4;
            label3.Text = "FirstName";
            // 
            // txtLn
            // 
            txtLn.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLn.Location = new Point(14, 85);
            txtLn.Name = "txtLn";
            txtLn.Size = new Size(202, 25);
            txtLn.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(15, 65);
            label2.Name = "label2";
            label2.Size = new Size(68, 17);
            label2.TabIndex = 2;
            label2.Text = "LastName";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 17);
            label1.Name = "label1";
            label1.Size = new Size(69, 17);
            label1.TabIndex = 0;
            label1.Text = "StudentID";
            // 
            // btnConfirm
            // 
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.Location = new Point(94, 433);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(85, 35);
            btnConfirm.TabIndex = 1;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // FrmUpdateMember
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(288, 480);
            Controls.Add(btnConfirm);
            Controls.Add(panel1);
            Name = "FrmUpdateMember";
            Text = "FrmUpdateMember";
            Load += FrmUpdateMember_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtLn;
        private Label label2;
        private Label label1;
        private TextBox txtAg;
        private Label label5;
        private TextBox txtMdn;
        private Label label4;
        private TextBox txtFn;
        private Label label3;
        private ComboBox cbGender;
        private Label label6;
        private ComboBox cbProgram;
        private Label label7;
        private Button btnConfirm;
        private ComboBox cbStudentID;
    }
}