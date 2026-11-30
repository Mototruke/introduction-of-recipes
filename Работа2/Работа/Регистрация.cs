using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Работа._1DataSetTableAdapters;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Работа
{
    public partial class Регистрация : Form
    {
        private _1DataSet db = new _1DataSet();
        private ПользователиTableAdapter usersAdapter = new ПользователиTableAdapter();

        public Регистрация()
        {
            InitializeComponent();
        }

        private void Регистрация_Load(object sender, EventArgs e)
        {
            // Загружаем список пользователей из Access при открытии окна
            usersAdapter.Fill(db.Пользователи);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        // Кнопка "Войти"
        private void button1_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            bool found = false;
            foreach (DataRow row in db.Пользователи.Rows)
            {
                if (row["Логин"].ToString() == login && row["Пароль"].ToString() == pass)
                {
                    found = true;
                    break;
                }
            }

            if (found)
            {
                Form1 mainForm = new Form1(login); // Передаём логин вошедшего пользователя в Form1
                mainForm.FormClosed += (s, args) => this.Close();
                this.Hide();
                mainForm.Show();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }
        }

        // Кнопка "Регистрация" (переход на форму Регист)
        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Hide(); // Прячем первое окно
            Регист regForm = new Регист();
            regForm.ShowDialog(); // Показываем окно Регист и ждём его закрытия

            usersAdapter.Fill(db.Пользователи); // Обновляем список пользователей из БД
            this.Show(); // Возвращаем первое окно обратно, когда Регист закроется
        }
    }
}
