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

            if (string.IsNullOrEmpty(searchText))
            {
                ингредиентыBindingSource.Filter = "";
                категорииBindingSource.Filter = "";
                пользователиBindingSource.Filter = "";
                рецептыBindingSource.Filter = "";
                return;
            }

            if (currentTab == "Ингредиенты")
            {
                ингредиентыBindingSource.Filter = $"Название_продукта LIKE '%{searchText}%' OR Convert(Вес, 'System.String') LIKE '%{searchText}%'";
            }
            else if (currentTab == "Категории")
            {
                категорииBindingSource.Filter = $"Название LIKE '%{searchText}%'";
            }
            else if (currentTab == "Пользователи")
            {
                пользователиBindingSource.Filter = $"Логин LIKE '%{searchText}%' OR Имя LIKE '%{searchText}%'";
            }
            else if (currentTab == "Рецепты")
            {
                рецептыBindingSource.Filter = $"название LIKE '%{searchText}%' OR Описание LIKE '%{searchText}%' OR Convert(Время_готовки, 'System.String') LIKE '%{searchText}%'";
            }
        }


        // 2. УДАЛИТЬ (удаляет выделенную строку на открытой вкладке)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string currentTab = tabControl1.SelectedTab.Text;

            if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            BindingSource bs = null;
            if (currentTab == "Ингредиенты") bs = ингредиентыBindingSource;
            else if (currentTab == "Категории") bs = категорииBindingSource;
            else if (currentTab == "Пользователи") bs = пользователиBindingSource;
            else if (currentTab == "Рецепты") bs = рецептыBindingSource;

            if (bs != null && bs.Current is DataRowView rowView)
            {
                rowView.Row.Delete();
            }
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
            ДобавитьРецепт addForm = new ДобавитьРецепт();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                this.рецептыTableAdapter.Fill(this._1DataSet.Рецепты);
            }

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ДобавитьИнгредиент addIngForm = new ДобавитьИнгредиент();
            if (addIngForm.ShowDialog() == DialogResult.OK)
            {
                this.ингредиентыTableAdapter.Fill(this._1DataSet.Ингредиенты);
            }

        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            if (!(рецептыBindingSource.Current is DataRowView currentRecipe))
            {
                MessageBox.Show("Выберите рецепт в таблице!");
                return;
            }

            int recipeId = Convert.ToInt32(currentRecipe["id_Rec"]);
            string recipeName = currentRecipe["название"].ToString();
            int cookTime = Convert.ToInt32(currentRecipe["Время_готовки"]);

            double totalWeight = 0;
            double totalCalories = 0;
            int ingCount = 0;

            // Проходим по всем ингредиентам и ищем те, что относятся к выбранному рецепту
            foreach (DataRow row in this._1DataSet.Ингредиенты.Rows)
            {
                if (row.RowState != DataRowState.Deleted && Convert.ToInt32(row["id_Rec"]) == recipeId)
                {
                    double weight = Convert.ToDouble(row["Вес"]);
                    double kcalPer100 = Convert.ToDouble(row["Ккал_на_100г"]);

                    totalWeight += weight;
                    totalCalories += (weight / 100.0) * kcalPer100;
                    ingCount++;
                }
            }

            if (ingCount == 0 || totalWeight == 0)
            {
                MessageBox.Show($"Для рецепта «{recipeName}» пока не добавлены ингредиенты.");
                return;
            }

            double kcalPer100Final = (totalCalories / totalWeight) * 100.0;
            double kcalPerMinute = cookTime > 0 ? totalCalories / cookTime : 0;

            string report = $"Вычислительный эксперимент для рецепта «{recipeName}»:\n\n" +
                            $"• Количество ингредиентов: {ingCount} шт.\n" +
                            $"• Общий вес блюда: {totalWeight:F1} г\n" +
                            $"• Общая калорийность блюда: {totalCalories:F1} ккал\n" +
                            $"• Энергетическая ценность на 100 г: {kcalPer100Final:F1} ккал\n" +
                            $"• Энергоёмкость готовки: {kcalPerMinute:F1} ккал/мин";

            MessageBox.Show(report, "Результаты вычислительного эксперимента");
        }
    }
}