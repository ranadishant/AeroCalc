using System;
using System.Windows.Forms;

namespace WinCalc
{
    public partial class Form1 : Form
    {
        double num1, num2;
        string op;

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDouble(textBox1.Text);
            op = "+";
            textBox1.Clear();
        }

        private void buttonEqual_Click(object sender, EventArgs e)
        {
            num2 = Convert.ToDouble(textBox1.Text);
            if (op == "+")
                textBox1.Text = (num1 + num2).ToString();
        }
    }
}
