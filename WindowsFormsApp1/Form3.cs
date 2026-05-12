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
    public partial class Form3 : Form
    {
        public Form3(List <string> itemList)
        {
            InitializeComponent();
            
            for (int i = 0; i <  itemList.Count; i++)
            {
                listBox1.Items.Add (itemList[i]);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (var item in checkedListBox1.CheckedItems.Cast<object>().ToList())
            {
                checkedListBox2.Items.Add(item.ToString());
                checkedListBox1.Items.Remove(item);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            foreach (var item in checkedListBox2.CheckedItems.Cast<object>().ToList())
            {
                checkedListBox1.Items.Add(item.ToString());
                checkedListBox2.Items.Remove(item);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
