using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = "÷";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = "＋";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = "－";
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = "×";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int a = int.Parse(textBox1.Text);
            int b = int.Parse(textBox2.Text);
            if (radioButton1.Checked)
            {
                textBox3.Text = (a+b).ToString();
            }
            if (radioButton2.Checked)
            {
                textBox3.Text = (a - b).ToString();
            }
            if (radioButton3.Checked)
            {
                textBox3.Text = (a * b).ToString();
            }
            if (radioButton4.Checked)
            {
                textBox3.Text = (a / b).ToString();
            }
        }
    }
}
