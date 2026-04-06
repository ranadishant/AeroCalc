namespace WinCalc
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonEqual;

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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonEqual = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.textBox1.Location = new System.Drawing.Point(30, 20);
            this.textBox1.Size = new System.Drawing.Size(200, 23);

            this.buttonAdd.Location = new System.Drawing.Point(30, 60);
            this.buttonAdd.Text = "+";
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);

            this.buttonEqual.Location = new System.Drawing.Point(120, 60);
            this.buttonEqual.Text = "=";
            this.buttonEqual.Click += new System.EventHandler(this.buttonEqual_Click);

            this.ClientSize = new System.Drawing.Size(260, 120);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.buttonEqual);
            this.Text = "Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
