using ClubRegistrationDB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClubReigstrationDB
{
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;

        public FrmUpdateMember()
        {
            InitializeComponent();
        }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {
            try
            {
                clubRegistrationQuery = new ClubRegistrationQuery();

                cbGender.Items.AddRange(new object[] { "Male", "Female" });
                cbProgram.Items.AddRange(new object[] { "BS in Information Technology", "BS in Computer Science", "BS in Hospitality Management", "BS in Business Administration" });

                if (clubRegistrationQuery.DisplayList())
                {
                    foreach (DataRow memberRow in clubRegistrationQuery.dataTable.Rows)
                    {
                        cbStudentID.Items.Add(memberRow["StudentId"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("The update form failed to load properly.\n\nDetails: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbStudentID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!long.TryParse(cbStudentID.Text, out long studentId))
                {
                    MessageBox.Show("The selected Student ID is not valid.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (clubRegistrationQuery.GetMember(studentId))
                {
                    txtLn.Text = clubRegistrationQuery._LastName;
                    txtFn.Text = clubRegistrationQuery._FirstName;
                    txtMdn.Text = clubRegistrationQuery._MiddleName;
                    txtAg.Text = clubRegistrationQuery._Age.ToString();
                    cbGender.SelectedItem = clubRegistrationQuery._Gender;
                    cbProgram.SelectedItem = clubRegistrationQuery._Program;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred while loading the member.\n\nDetails: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        { 
            try
            {
                if (cbStudentID.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a Student ID first.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!long.TryParse(cbStudentID.Text, out long studentId))
                {
                    MessageBox.Show("The selected Student ID is not valid.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtFn.Text) ||
                    string.IsNullOrWhiteSpace(txtLn.Text) ||
                    string.IsNullOrWhiteSpace(txtAg.Text))
                {
                    MessageBox.Show("First name, last name, and age are required.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtAg.Text.Trim(), out int age) || age < 1 || age > 120)
                {
                    MessageBox.Show("Age must be a valid number from 1 to 120.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAg.Focus();
                    return;
                }

                if (cbGender.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a gender.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cbProgram.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a program.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (clubRegistrationQuery.UpdateStudent(studentId, txtFn.Text.Trim(), txtMdn.Text.Trim(), txtLn.Text.Trim(), age, cbGender.Text, cbProgram.Text))
                {
                    MessageBox.Show("Member updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred while updating.\n\nDetails: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

