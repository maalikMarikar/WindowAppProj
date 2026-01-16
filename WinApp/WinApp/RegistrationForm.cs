using System;
using System.Windows.Forms;
using WinApp.DTO;
using WinApp.Repo;

namespace WinApp
{
    public partial class RegistrationForm : Form
    {
        private readonly SqlRepo _repo;
        private readonly IServiceProvider _serviceProvider;

        public RegistrationForm(SqlRepo repo, IServiceProvider serviceProvider)
        {
            _repo = repo;
            _serviceProvider = serviceProvider;
            InitializeComponent();
            
            this.cmbRegNo.SelectedIndexChanged += cmbRegNo_SelectedIndexChanged;

            
            this.Load += async (s, e) => await LoadRegistrationNumbers();
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            try 
            {
                var student = new Person
                {
                    RegNo = cmbRegNo.Text,
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    DateOfBirth = dtpDOB.Value,
                    StudentGender = rbMale.Checked ? Gender.Male : 
                        rbFemale.Checked ? Gender.Female : Gender.Unknown,
                    Address = txtAddress.Text,
                    Email = txtEmail.Text,
                    MobilePhone = txtMobile.Text,
                    HomePhone = txtHomePhone.Text,
                    ParentName = txtParentName.Text,
                    NIC = txtNIC.Text,
                    ParentContact = txtParentContact.Text
                };

                
                await _repo.AddPerson(student);

                MessageBox.Show("Student Registered Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                var student = new Person
                {
                    RegNo = cmbRegNo.Text, 
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    DateOfBirth = dtpDOB.Value,
                    StudentGender = rbMale.Checked ? Gender.Male : 
                        rbFemale.Checked ? Gender.Female : Gender.Unknown,
                    Address = txtAddress.Text,
                    Email = txtEmail.Text,
                    MobilePhone = txtMobile.Text,
                    HomePhone = txtHomePhone.Text,
                    ParentName = txtParentName.Text,
                    NIC = txtNIC.Text,
                    ParentContact = txtParentContact.Text
                };

                await _repo.UpdatePerson(student);
                MessageBox.Show("Student Record Updated Successfully!", "Update Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            string regNo = cmbRegNo.Text;

            if (string.IsNullOrEmpty(regNo))
            {
                MessageBox.Show("Please select a Registration Number to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete record {regNo}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    // 1. Delete from Database
                    await _repo.DeletePerson(regNo);
            
                    MessageBox.Show("Record Deleted Successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
                    // 2. Refresh the Dropdown list
                    await LoadRegistrationNumbers();
            
                    // 3. Wipe the textboxes
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting record: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void linkLogout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // LoginForm login = new LoginForm();
            // login.Show();
            // this.Close();
            MessageBox.Show("Bye");
        }

        private void linkExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Application.Exit();
        }
        // Inside RegistrationForm.cs

// 1. Create a method to refresh the list
        private async Task LoadRegistrationNumbers()
        {
            var regNumbers = await _repo.GetAllRegNumbers();
    
            cmbRegNo.Items.Clear(); 
            foreach (var id in regNumbers)
            {
                cmbRegNo.Items.Add(id);
            }
        }
        

        private async void cmbRegNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedRegNo = cmbRegNo.Text;
            if (string.IsNullOrEmpty(selectedRegNo)) return;

            var student = await _repo.GetPersonByRegNo(selectedRegNo);

            if (student != null)
            {
                
                txtFirstName.Text = student.FirstName;
                txtLastName.Text = student.LastName;
                dtpDOB.Value = student.DateOfBirth;
                rbMale.Checked = student.StudentGender == Gender.Male;
                rbFemale.Checked = student.StudentGender == Gender.Female;
                txtAddress.Text = student.Address;
                txtEmail.Text = student.Email;
                txtMobile.Text = student.MobilePhone;
                txtHomePhone.Text = student.HomePhone;
                txtParentName.Text = student.ParentName;
                txtNIC.Text = student.NIC;
                txtParentContact.Text = student.ParentContact;
            }
        }
        
        
    }
}