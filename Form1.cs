using System;
using System.Linq;
using System.Windows.Forms;

namespace Lab11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Виберіть рядок у списку!");
                return;
            }

            string text = listBox1.SelectedItem.ToString();
            int count = 0;

            foreach (char c in text)
            {
                if ("абвгґдеєжзиіїйклмнопрстуфхцчшщьюя".Contains(c))
                {
                    count++;
                }
            }

            label1.Text = "Кількість малих українських букв: " + count;
        }
    }
}