using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            foreach (Object item in groupBox1.Controls)
            {
                if (item is CheckBox checkbox && checkbox.Checked)
                {
                    listBox1.Items.Add(checkbox.Text);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();

            foreach (var item in checkedListBox1.CheckedItems)
            {
                listBox2.Items.Add(item.ToString());
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox3.Items.Clear();

            foreach (var item in checkedListBox2.CheckedItems)
            {
                listBox3.Items.Add(item.ToString());
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            List<string> itemList = new List<string>();

            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                itemList.Add(listBox1.Items[i].ToString());
            }

            for (int i = 0; i < listBox2.Items.Count; i++)
            {
                itemList.Add(listBox2.Items[i].ToString());
            }

            for (int i = 0; i < listBox3.Items.Count;i ++)
            {
                itemList.Add(listBox3.Items[i].ToString());
            }

            Form3 form = new Form3(itemList);
            form.Show();
     
        }
    }
}
