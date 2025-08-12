using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PerfectPup_Finder
{
    public partial class README : Form
    {
        public README()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            Form1 newForm = new Form1();

            // Show the new form
            newForm.Show();
            this.Hide();
            // Optionally, hide or close the current form
            // this.Hide(); // Hides Form1
            // this.Close(); // Closes Form1
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 newForm = new Form1();

            // Show the new form
            newForm.Show();
            this.Hide();
            // Optionally, hide or close the current form
            // this.Hide(); // Hides Form1
            // this.Close(); // Closes Form1
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
