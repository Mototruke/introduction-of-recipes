using System;
using System.Data;
using System.Windows.Forms;
using Работа._1DataSetTableAdapters;

namespace Работа
{
    public partial class ДобавитьРецепт : Form
    {
        private _1DataSet db = new _1DataSet();
        private РецептыTableAdapter recipesAdapter = new РецептыTableAdapter();
        private КатегорииTableAdapter categoriesAdapter = new КатегорииTableAdapter();
        private ПользователиTableAdapter usersAdapter = new ПользователиTableAdapter();

        public ДобавитьРецепт()
        {
            InitializeComponent();
        }

        private void ДобавитьРецепт_Load(object sender, EventArgs e)
        {
            // Загружаем данные из базы Access
            categoriesAdapter.Fill(db.Категории);
            usersAdapter.Fill(db.Пользователи);
            recipesAdapter.Fill(db.Рецепты);

            // Заполняем выпадающий список категорий
            cmbCategory.DataSource = db.Категории;
            cmbCategory.DisplayMember = "Название";
            cmbCategory.ValueMember = "id_Kat";

            // Заполняем выпадающий список авторов
            cmbUser.DataSource = db.Пользователи;
            cmbUser.DisplayMember = "Логин";
            cmbUser.ValueMember = "id_Polz";
        }

        private void btnAddRecipe_Click_1(object sender, EventArgs e)
        {
            string recipeName = txtName.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (string.IsNullOrEmpty(recipeName) || !int.TryParse(txtTime.Text.Trim(), out int cookTime))
            {
                MessageBox.Show("Введите название рецепта и корректное время готовки (число)!");
                return;
            }

            DataRow newRow = db.Рецепты.NewRow();
            newRow["название"] = recipeName;
            newRow["id_Kat"] = cmbCategory.SelectedValue;
            newRow["id_Polz"] = cmbUser.SelectedValue;
            newRow["Время_готовки"] = cookTime;
            newRow["Описание"] = description;

            db.Рецепты.Rows.Add(newRow);
            recipesAdapter.Update(db.Рецепты);

            MessageBox.Show("Рецепт успешно добавлен!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
