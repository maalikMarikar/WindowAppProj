namespace WinApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Button button1;

    private void InitializeComponent()
    {
        this.button1 = new System.Windows.Forms.Button();
        this.SuspendLayout();

        // button1
        this.button1.Location = new System.Drawing.Point(250, 250);
        this.button1.Name = "button1";
        this.button1.Size = new System.Drawing.Size(120, 30);
        this.button1.Text = "Click Me";
        this.button1.UseVisualStyleBackColor = true;
        this.button1.Click += new System.EventHandler(this.button1_Click);

        // Form1
        this.ClientSize = new System.Drawing.Size(500, 500);
        this.Controls.Add(this.button1);
        this.Name = "Form1";
        this.Text = "My First Window";
        this.ResumeLayout(false);
    }
}