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

namespace Работа
{
    public partial class Регист : Form
    {
        private _1DataSet db = new _1DataSet();
        private ПользователиTableAdapter usersAdapter = new ПользователиTableAdapter();

        public Регист()
        {
            InitializeComponent();
        }

        private void Регист_Load(object sender, EventArgs e)
        {
            // Загружаем существующих пользователей из базы Access при открытии формы
            usersAdapter.Fill(db.Пользователи);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            string pass = textBox2.Text.Trim();
            string userName = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(userName))
            {
                MessageBox.Show("Заполните логин, пароль и имя!");
                return;
            }

            foreach (DataRow row in db.Пользователи.Rows)
            {
                if (row["Логин"].ToString() == login)
                {
                    MessageBox.Show("Такой логин уже занят!");
                    return;
                }
            }

            DataRow newRow = db.Пользователи.NewRow();
            newRow["Логин"] = login;
            newRow["Пароль"] = pass;
            newRow["Имя"] = userName;
            db.Пользователи.Rows.Add(newRow);

            usersAdapter.Update(db.Пользователи);
            MessageBox.Show($"Аккаунт для {userName} создан! Теперь введите логин и пароль для входа.");

            this.Close(); // Закрываем окно регистрации и возвращаемся к окну входа
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
