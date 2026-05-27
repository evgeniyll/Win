using System.Text;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace WinFormsApp3
{

    public partial class Form1 : Form
    {
        public static MainForm adf = new MainForm();
        public Form1()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {

            Form prompt = new Form()
            {
                Width = 500,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Сбор информации",
                StartPosition = FormStartPosition.CenterScreen
            };

            Label textLabel = new Label() { Left = 50, Top = 20, Text = "введите имя файла для сохранения данных ", Width = 400 };
            TextBox textBox = new TextBox() { Left = 50, Top = 50, Width = 400 };
            Button confirmation = new Button() { Text = "ОК", Left = 350, Width = 100, Top = 80, DialogResult = DialogResult.OK };

            confirmation.Click += (sender, e) => { prompt.Close(); };
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;
            prompt.Show();

            adf.SaveData(textBox.Text);


        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form prompt = new Form()
            {
                Width = 500,
                Height = 180, // Немного увеличил высоту, чтобы кнопка не обрезалась
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Сбор информации",
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false, // Хорошим тоном считается отключать развертывание для диалогов
                MinimizeBox = false
            };

            Label textLabel = new Label() { Left = 50, Top = 20, Text = "Введите имя файла для выгрузки данных:", Width = 400 };
            TextBox textBox = new TextBox() { Left = 50, Top = 50, Width = 400 };
            Button confirmation = new Button() { Text = "ОК", Left = 350, Width = 100, Top = 90, DialogResult = DialogResult.OK };

            // Добавляем элементы
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation; // Позволяет нажать ОК клавишей Enter

            // ВАЖНО: Используем ShowDialog и проверяем результат
            if (prompt.ShowDialog() == DialogResult.OK)
            {

                if (!string.IsNullOrWhiteSpace(textBox.Text))
                {
                    adf.SaveData(textBox.Text); // Вызываем ваш метод сохранения
                }
                else
                {
                    MessageBox.Show("Имя файла не может быть пустым!");
                }
            }

            // Освобождаем ресурсы формы
            prompt.Dispose();
            adf.LoadData(textBox.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 a = new Form2();
            this.Hide();
            a.ShowDialog();
            this.Show();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
