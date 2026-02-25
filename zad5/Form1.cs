using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace zad5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Читаем массив из TextBox
            string[] parts = textBox1.Text.Split(
                new[] { ' ', ',', '\n', '\r' },
                StringSplitOptions.RemoveEmptyEntries);

            int[] arr = new int[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                arr[i] = int.Parse(parts[i]);
            }

            // Сохраняем последний элемент
            int last = arr[arr.Length - 1];

            // Сдвиг вправо
            for (int i = arr.Length - 1; i > 0; i--)
            {
                arr[i] = arr[i - 1];
            }

            // Первый элемент
            arr[0] = last;

            labelResult.Text =
                "Массив после сдвига:\n" +
                string.Join(", ", arr);
        }
    }
}
