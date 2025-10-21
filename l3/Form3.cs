using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace l3
{
    public partial class Form3 : Form
    {
        public string Marka;
        public string Model;
        public int MaxSpeed;
        public int Power;
        public string Type;
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "" && comboBox1.Text != "")
            {

                this.Marka = textBox1.Text;
                this.Model = textBox2.Text;
                this.Power = Convert.ToInt32(textBox3.Text);
                this.MaxSpeed = Convert.ToInt32(textBox4.Text);
                this.Type = comboBox1.Text;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
