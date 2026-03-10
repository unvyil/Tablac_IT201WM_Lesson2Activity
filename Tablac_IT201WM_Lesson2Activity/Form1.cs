using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tablac_IT201WM_Lesson2Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.Add("Computer Science");
            comboBox1.Items.Add("Information Technology");
            comboBox1.Items.Add("Library and Information Science");
        }

        private void browseBtn_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            pictureBox1.ImageLocation = openFileDialog1.FileName;
        }

        private void submitBtn_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add(courseNumberCB.Text);
            listBox2.Items.Add(courseCodeCB.Text);
            listBox3.Items.Add(courseDescCB.Text);
            listBox4.Items.Add(lecCB.Text);
            listBox5.Items.Add(labCB.Text);
            listBox6.Items.Add(creditUnitsCB.Text);
            listBox7.Items.Add(timeCB.Text);
            listBox8.Items.Add(dayCB.Text);

        }

        private void newCancelBtn_Click(object sender, EventArgs e)
        {
            foreach (TextBox textBox in this.Controls.OfType<TextBox>())
            {
                textBox.Clear();
            }
        
        }
    }
}
