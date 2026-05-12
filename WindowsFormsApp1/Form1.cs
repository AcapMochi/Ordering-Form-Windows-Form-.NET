using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            passbox.Clear();
            userbox.Clear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ColorDialog dialog = new ColorDialog();

            if (dialog.ShowDialog() == DialogResult.OK )
            {
                this.BackColor = dialog.Color;
            }
        }

        int index = 0;
        private void button3_Click(object sender, EventArgs e)
        {
            if (index < imageList1.Images.Count - 1)
            {
                index++;
                pictureBox1.Image = imageList1.Images[index];
            }
            else
            {
                pictureBox1.Image = imageList1.Images[0];
                index = 0;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (index > 0)
            {
                index--;
                pictureBox1.Image = imageList1.Images[index];
            }
            else
            {
                pictureBox1.Image = imageList1.Images[imageList1.Images.Count - 1];
                index = imageList1.Images.Count - 1;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.Show();
        }
    }
}
