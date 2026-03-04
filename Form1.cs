using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace figurygeo11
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void labelWynik_Click(object sender, EventArgs e)
        {

        }

        private void buttonOblicz_Click(object sender, EventArgs e)
        {
            if (comboBoxFigura.SelectedIndex == -1)
            {
                MessageBox.Show("Wybierz figurę!");
                return;
            }

            double a, b;

            if (!double.TryParse(textBoxA.Text, out a) ||
                !double.TryParse(textBoxB.Text, out b))
            {
                MessageBox.Show("Wpisz poprawne liczby!");
                return;
            }

            if (a <= 0 || b <= 0)
            {
                MessageBox.Show("Wartości muszą być większe od zera!");
                return;
            }

            if (comboBoxFigura.SelectedIndex == 0)
            {
                labelWynik.Text = "Wynik: " + (a * a);
            }
            else if (comboBoxFigura.SelectedIndex == 1)
            {
                labelWynik.Text = "Wynik: " + (a * b);
            }
            else if (comboBoxFigura.SelectedIndex == 2)
            {
                labelWynik.Text = "Wynik: " + ((a * b) / 2);
            }
        }
    }
}
