using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Portugal_IT201WM_LabAct3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5;
            double.TryParse(textBox1.Text, out num1);
            double.TryParse(textBox2.Text, out num2);   
            double.TryParse(textBox3.Text, out num3); 
            double.TryParse(textBox4.Text, out num4);
            double.TryParse(textBox5.Text, out num5);
            
            //Absolute Values
            double abs1 = Math.Abs(num1);
            double abs2 = Math.Abs(num2);
            double abs3 = Math.Abs(num3);
            double abs4 = Math.Abs(num4);
            double abs5 = Math.Abs(num5);

            //Square Roots
            double sqrt1 = Math.Sqrt(num1);
            double sqrt2 = Math.Sqrt(num2);
            double sqrt3 = Math.Sqrt(num3);
            double sqrt4 = Math.Sqrt(num4);
            double sqrt5 = Math.Sqrt(num5);

            //Floor Division Values
            double floor1 = Math.Floor(num1);
            double floor2 = Math.Floor(num2);
            double floor3 = Math.Floor(num3);
            double floor4 = Math.Floor(num4);
            double floor5 = Math.Floor(num5);

            //Maximum Value
            double max = Math.Max(Math.Max(Math.Max(Math.Max(num1, num2), num3), num4), num5);

            //Minimum Value
            double min = Math.Min(Math.Min(Math.Min(Math.Min(num1, num2), num3), num4), num5);

            richTextBox1.Text = $"Absolute Values: {abs1}, {abs2}, {abs3}, {abs4}, {abs5}\n" +
                         $"Square Roots: {sqrt1}, {sqrt2}, {sqrt3}, {sqrt4}, {sqrt5}\n" +
                         $"Floor Division Values: {floor1}, {floor2}, {floor3}, {floor4}, {floor5}\n" +
                         $"Maximum Value: {max}\n" +
                         $"Minimum Value: {min}";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
