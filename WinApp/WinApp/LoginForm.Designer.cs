namespace WinApp
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;

        private void InitializeComponent()
        {
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.label1.Text = "Username";
            this.label1.Location = new System.Drawing.Point(50, 40);

            this.label2.Text = "Password";
            this.label2.Location = new System.Drawing.Point(50, 80);

            this.txtUsername.Location = new System.Drawing.Point(150, 40);
            this.txtPassword.Location = new System.Drawing.Point(150, 80);
            this.txtPassword.PasswordChar = '*';

            this.btnLogin.Text = "Login";
            this.btnLogin.Location = new System.Drawing.Point(50, 130);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.btnClear.Text = "Clear";
            this.btnClear.Location = new System.Drawing.Point(150, 130);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.btnExit.Text = "Exit";
            this.btnExit.Location = new System.Drawing.Point(250, 130);
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            this.ClientSize = new System.Drawing.Size(380, 200);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnExit);
            this.Text = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.ResumeLayout(false);
        }
    }
}
