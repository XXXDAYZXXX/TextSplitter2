using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TextSplitter2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fullName = textBox1.Text;
            string[] parts = fullName.Split(' ');

            if (parts.Length >= 2)
            {
                label1.Text = "Фамилия: " + parts[0];
                label2.Text = "Имя: " + parts[1];
            }
            else
            {
                label1.Text = "Фамилия: ";
                label2.Text = "Имя: ";
            }
        }
    }
}
