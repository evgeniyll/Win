using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp3
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {


            // 1. Сначала создаем форму-контейнер
            Form promp = new Form()
            {
                Width = 600, // Немного увеличил, чтобы таблица с русскими колонками влезла
                Height = 300, // Для таблицы нужно побольше места, чем 180
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Сбор информации",
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false
            };

            // 2. Создаем саму таблицу и НАСТРАИВАЕМ ее внешний вид/размеры
            DataGridView d = new DataGridView();
            d.Location = new Point(10, 10); // Отступ от верхнего левого угла формы
            d.Size = new Size(560, 200);   // Размеры внутри формы
            d.ReadOnly = true;             // Обычно в таких диалогах данные только для чтения
            d.AllowUserToAddRows = false;  // Убираем пустую строку снизу

            // 3. ВАЖНО: Сначала добавляем таблицу на форму, чтобы у нее появился контекст отображения
            promp.Controls.Add(d);

            // 4. ТЕПЕРЬ заполняем данными (когда таблица уже «живет» внутри формы)
            Form1.adf.UpdateDataGridView(d);

           

       
            promp.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }
    }
}
