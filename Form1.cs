using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NumberGeneratorApp
{
    public partial class Form1 : Form
    {
        
        private bool IsPrime(int number)
        {
            if (number <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        private List<long> GenerateFibonacci(int count)
        {
            List<long> fibonacciNumbers = new List<long> { 0, 1 };
            for (int i = 2; i < count; i++)
            {
                long next = fibonacciNumbers[i - 1] + fibonacciNumbers[i - 2];
                fibonacciNumbers.Add(next);
            }
            return fibonacciNumbers;
        }

        private void btnStart_Click_1(object sender, EventArgs e)
        {
        }


        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();

            int Lower = 2;
            int Upper = 100;
            int.TryParse(txtLower.Text, out Lower);
            int.TryParse(txtUpper.Text, out Upper);
            for (int i = Lower; i <= Upper; i++)
            {
                if (IsPrime(i))
                {
                    listBox1.Items.Add(i);
                }
            }

            List<long> fibs = GenerateFibonacci(20);
            foreach (var fib in fibs)
            {
                listBox2.Items.Add(fib);
            }

        }

        private void btnRestart_Click(object sender, EventArgs e)
        {

        }

        private void btnPausePrimes_Click(object sender, EventArgs e)
        {

        }

        private void btnResumePrimes_Click(object sender, EventArgs e)
        {

        }

        private void btnStopPrimes_Click(object sender, EventArgs e)
        {

        }

        private void btnPauseFibonacci_Click(object sender, EventArgs e)
        {

        }

        private void btnResumeFibonacci_Click(object sender, EventArgs e)
        {

        }

        private void bubtnStopFibonacci_Click(object sender, EventArgs e)
        {

        }

        private void txtLower_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUpper_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
