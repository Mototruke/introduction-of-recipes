using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Работа
{
    public partial class Form1 : Form
    {
        public Form1(string currentUser = "")
        {
            InitializeComponent();

            if (!string.IsNullOrEmpty(currentUser))
            {
                this.Text = $"База рецептов — Пользователь: {currentUser}";
            }

            if (currentUser != "admin")
            {
                tabControl1.TabPages.RemoveAt(2);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.рецептыTableAdapter.Fill(this._1DataSet.Рецепты);
            this.пользователиTableAdapter.Fill(this._1DataSet.Пользователи);
            this.категорииTableAdapter.Fill(this._1DataSet.Категории);
            this.ингредиентыTableAdapter.Fill(this._1DataSet.Ингредиенты);
        }

        // 1. НАЙТИ (ищет в той вкладке, которая сейчас открыта)
        private void btnFind_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().Replace("'", "''");
            string currentTab = tabControl1.SelectedTab.Text;

            if (currentTab == "Ингредиенты")
            {
                ингредиентыBindingSource.Filter = string.IsNullOrEmpty(searchText)
                    ? ""
                    : $"Название_продукта LIKE '%{searchText}%'";
            }
            else if (currentTab == "Категории")
            {
                категорииBindingSource.Filter = string.IsNullOrEmpty(searchText)
                    ? ""
                    : $"Название LIKE '%{searchText}%'";
            }
            else if (currentTab == "Пользователи")
            {
                пользователиBindingSource.Filter = string.IsNullOrEmpty(searchText)
                    ? ""
                    : $"Логин LIKE '%{searchText}%' OR Имя LIKE '%{searchText}%'";
            }
            else if (currentTab == "Рецепты")
            {
                рецептыBindingSource.Filter = string.IsNullOrEmpty(searchText)
                    ? ""
                    : $"название LIKE '%{searchText}%'";
            }
        }

        // 2. УДАЛИТЬ (удаляет выделенную строку на открытой вкладке)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string currentTab = tabControl1.SelectedTab.Text;

            if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            if (currentTab == "Ингредиенты" && ингредиентыBindingSource.Current != null)
                ингредиентыBindingSource.RemoveCurrent();
            else if (currentTab == "Категории" && категорииBindingSource.Current != null)
                категорииBindingSource.RemoveCurrent();
            else if (currentTab == "Пользователи" && пользователиBindingSource.Current != null)
                пользователиBindingSource.RemoveCurrent();
            else if (currentTab == "Рецепты" && рецептыBindingSource.Current != null)
                рецептыBindingSource.RemoveCurrent();
        }

        // 3. СОХРАНИТЬ (сохраняет изменения во всех таблицах в правильном порядке)
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.ингредиентыBindingSource.EndEdit();
                this.рецептыBindingSource.EndEdit();
                this.категорииBindingSource.EndEdit();
                this.пользователиBindingSource.EndEdit();

                // Сначала обновляем главные таблицы, потом зависимые
                this.категорииTableAdapter.Update(this._1DataSet.Категории);
                this.пользователиTableAdapter.Update(this._1DataSet.Пользователи);
                this.рецептыTableAdapter.Update(this._1DataSet.Рецепты);
                this.ингредиентыTableAdapter.Update(this._1DataSet.Ингредиенты);

                MessageBox.Show("Все изменения успешно сохранены в базу!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения (возможно, вы удаляете запись, на которую ссылается другая таблица):\n" + ex.Message);
            }
        }

        // 4. ДОБАВИТЬ (открывает форму добавления)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Сюда подключим открытие новой формы добавления
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
