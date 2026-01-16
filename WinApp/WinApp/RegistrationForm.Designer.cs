namespace WinApp
{
    partial class RegistrationForm
    {
        private System.ComponentModel.IContainer components = null;
        
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.TextBox txtHomePhone;
        private System.Windows.Forms.TextBox txtParentName;
        private System.Windows.Forms.TextBox txtNIC;
        private System.Windows.Forms.TextBox txtParentContact;

        
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;

        
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRegNo;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblMobile;
        private System.Windows.Forms.Label lblHomePhone;
        private System.Windows.Forms.Label lblParentName;
        private System.Windows.Forms.Label lblNIC;
        private System.Windows.Forms.Label lblParentContact;

        
        private System.Windows.Forms.LinkLabel linkLogout;
        private System.Windows.Forms.LinkLabel linkExit;

        
        private System.Windows.Forms.RadioButton rbMale;
        private System.Windows.Forms.RadioButton rbFemale;

       
        private System.Windows.Forms.DateTimePicker dtpDOB;

      
        private System.Windows.Forms.ComboBox cmbRegNo;

       
        private System.Windows.Forms.GroupBox gbStudentRegistration;
        private System.Windows.Forms.GroupBox gbBasicDetails;
        private System.Windows.Forms.GroupBox gbContactDetails;
        private System.Windows.Forms.GroupBox gbParentDetails;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gbStudentRegistration = new System.Windows.Forms.GroupBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbBasicDetails = new System.Windows.Forms.GroupBox();
            this.gbContactDetails = new System.Windows.Forms.GroupBox();
            this.gbParentDetails = new System.Windows.Forms.GroupBox();
            
            
            this.gbStudentRegistration.Text = "Student Registration";
            this.gbStudentRegistration.Location = new System.Drawing.Point(12, 40);
            this.gbStudentRegistration.Size = new System.Drawing.Size(460, 480);

            this.lblTitle.Text = "Skills International";
            this.lblTitle.Font = new System.Drawing.Font("Arial", 18, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(130, 9);
            this.lblTitle.Size = new System.Drawing.Size(250, 30);

            
            this.gbBasicDetails.Text = "Basic Details";
            this.gbBasicDetails.Location = new System.Drawing.Point(15, 30);
            this.gbBasicDetails.Size = new System.Drawing.Size(430, 130);

            this.lblRegNo = new System.Windows.Forms.Label() { Text = "Reg No", Location = new System.Drawing.Point(15, 30), AutoSize = true };
            this.cmbRegNo = new System.Windows.Forms.ComboBox() { Location = new System.Drawing.Point(110, 27), Width = 150 };

            this.lblFirstName = new System.Windows.Forms.Label() { Text = "First Name", Location = new System.Drawing.Point(15, 65), AutoSize = true };
            this.txtFirstName = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(110, 62), Width = 100 };

            this.lblLastName = new System.Windows.Forms.Label() { Text = "Last Name", Location = new System.Drawing.Point(220, 65), AutoSize = true };
            this.txtLastName = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(310, 62), Width = 100 };

            this.lblDOB = new System.Windows.Forms.Label() { Text = "Date of Birth", Location = new System.Drawing.Point(15, 100), AutoSize = true };
            this.dtpDOB = new System.Windows.Forms.DateTimePicker() { Location = new System.Drawing.Point(110, 97), Width = 100 };

            this.lblGender = new System.Windows.Forms.Label() { Text = "Gender", Location = new System.Drawing.Point(220, 100), AutoSize = true };
            this.rbMale = new System.Windows.Forms.RadioButton() { Text = "Male", Location = new System.Drawing.Point(310, 98), Width = 55 };
            this.rbFemale = new System.Windows.Forms.RadioButton() { Text = "Female", Location = new System.Drawing.Point(365, 98), Width = 65 };

            
            this.gbContactDetails.Text = "Contact Details";
            this.gbContactDetails.Location = new System.Drawing.Point(15, 170);
            this.gbContactDetails.Size = new System.Drawing.Size(430, 150);

            this.lblAddress = new System.Windows.Forms.Label() { Text = "Address", Location = new System.Drawing.Point(15, 30), AutoSize = true };
            this.txtAddress = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(110, 27), Width = 300, Multiline = true, Height = 50 };

            this.lblEmail = new System.Windows.Forms.Label() { Text = "Email", Location = new System.Drawing.Point(15, 90), AutoSize = true };
            this.txtEmail = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(110, 87), Width = 100 };

            this.lblMobile = new System.Windows.Forms.Label() { Text = "Mobile Phone", Location = new System.Drawing.Point(220, 90), AutoSize = true };
            this.txtMobile = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(310, 87), Width = 100 };

            this.lblHomePhone = new System.Windows.Forms.Label() { Text = "Home Phone", Location = new System.Drawing.Point(15, 120), AutoSize = true };
            this.txtHomePhone = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(110, 117), Width = 100 };

            
            this.gbParentDetails.Text = "Parent Details";
            this.gbParentDetails.Location = new System.Drawing.Point(15, 330);
            this.gbParentDetails.Size = new System.Drawing.Size(430, 100);

            this.lblParentName = new System.Windows.Forms.Label() { Text = "Parent Name", Location = new System.Drawing.Point(15, 30), AutoSize = true };
            this.txtParentName = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(110, 27), Width = 300 };

            this.lblNIC = new System.Windows.Forms.Label() { Text = "NIC", Location = new System.Drawing.Point(15, 65), AutoSize = true };
            this.txtNIC = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(110, 62), Width = 100 };

            this.lblParentContact = new System.Windows.Forms.Label() { Text = "Contact No", Location = new System.Drawing.Point(220, 65), AutoSize = true };
            this.txtParentContact = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(310, 62), Width = 100 };

            
            this.btnRegister = new System.Windows.Forms.Button() { Text = "Register", Location = new System.Drawing.Point(15, 440), Size = new System.Drawing.Size(80, 30) };
            this.btnUpdate = new System.Windows.Forms.Button() { Text = "Update", Location = new System.Drawing.Point(105, 440), Size = new System.Drawing.Size(80, 30) };
            this.btnClear = new System.Windows.Forms.Button() { Text = "Clear", Location = new System.Drawing.Point(265, 440), Size = new System.Drawing.Size(80, 30) };
            this.btnDelete = new System.Windows.Forms.Button() { Text = "Delete", Location = new System.Drawing.Point(355, 440), Size = new System.Drawing.Size(80, 30) };

            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnClear.Click += (s, e) => ClearFields();

            
            this.linkLogout = new System.Windows.Forms.LinkLabel() { Text = "Logout", Location = new System.Drawing.Point(12, 12), AutoSize = true };
            this.linkExit = new System.Windows.Forms.LinkLabel() { Text = "Exit", Location = new System.Drawing.Point(440, 530), AutoSize = true };
            this.linkLogout.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLogout_LinkClicked);
            this.linkExit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkExit_LinkClicked);

            
            this.gbBasicDetails.Controls.AddRange(new System.Windows.Forms.Control[] { lblRegNo, cmbRegNo, lblFirstName, txtFirstName, lblLastName, txtLastName, lblDOB, dtpDOB, lblGender, rbMale, rbFemale });
            this.gbContactDetails.Controls.AddRange(new System.Windows.Forms.Control[] { lblAddress, txtAddress, lblEmail, txtEmail, lblMobile, txtMobile, lblHomePhone, txtHomePhone });
            this.gbParentDetails.Controls.AddRange(new System.Windows.Forms.Control[] { lblParentName, txtParentName, lblNIC, txtNIC, lblParentContact, txtParentContact });

            this.gbStudentRegistration.Controls.AddRange(new System.Windows.Forms.Control[] { gbBasicDetails, gbContactDetails, gbParentDetails, btnRegister, btnUpdate, btnClear, btnDelete });

            
            this.ClientSize = new System.Drawing.Size(490, 560);
            this.Controls.Add(lblTitle);
            this.Controls.Add(gbStudentRegistration);
            this.Controls.Add(linkLogout);
            this.Controls.Add(linkExit);
            this.Text = "Student Registration - Skills International";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        }

        private void ClearFields()
        {
            
            cmbRegNo.Text = "";
            cmbRegNo.SelectedIndex = -1;

            
            txtFirstName.Clear();
            txtLastName.Clear();
            txtAddress.Clear();
            txtEmail.Clear();
            txtMobile.Clear();
            txtHomePhone.Clear();
            txtParentName.Clear();
            txtNIC.Clear();
            txtParentContact.Clear();

           
            rbMale.Checked = false;
            rbFemale.Checked = false;
            dtpDOB.Value = DateTime.Now;
        }
    }
}