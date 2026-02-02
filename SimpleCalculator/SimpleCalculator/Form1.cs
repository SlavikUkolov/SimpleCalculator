using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void CalculateResult()
        {
            // Проверяем, введены ли числа
            if (!double.TryParse(textBox1.Text, out double num1) ||
                !double.TryParse(textBox2.Text, out double num2))
            {
                textBox3.Text = "Ошибка ввода";
                return;
            }

            // Получаем выбранную операцию
            string operation = listBoxOperations.SelectedItem?.ToString();

            double result = 0;
            bool error = false;

            switch (operation)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    if (num2 != 0)
                        result = num1 / num2;
                    else
                        error = true;
                    break;
                default:
                    textBox3.Text = "Выберите операцию";
                    return;
            }

            if (error)
                textBox3.Text = "Деление на ноль!";
            else
                textBox3.Text = result.ToString();
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            CalculateResult();
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            CalculateResult();
        }

        private void listBoxOperations_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateResult();
        }
    }
}
