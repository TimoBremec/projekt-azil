using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projekt_azil
{
    public partial class frmUnosZivotinje : Form
    {
        public frmUnosZivotinje()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string zapis =
         textBox1.Text + "|" +
         textBox2.Text + "|" +
         textBox3.Text + "|" +
         radioButton1.Checked + "|" +
         radioButton2.Checked + "|" +
         numericUpDown1.Value + "|" +
         dateTimePicker1.Text + "|" +
         checkBox1.Checked + "|" +
         checkBox2.Checked + "|" +
         textBox4.Text;

            Admin.SpremiZivotinju(zapis);
            MessageBox.Show("Stavka spremljena!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            string slika=openFileDialog1.FileName;
            pictureBox1.Load(slika);
        }
    }
}
