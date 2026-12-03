using System;
using System.Data;
using System.Windows.Forms;
using Работа._1DataSetTableAdapters;

namespace Работа
{
    public partial class ДобавитьИнгредиент : Form
    {
        private _1DataSet db = new _1DataSet();
        private ИнгредиентыTableAdapter ingAdapter = new ИнгредиентыTableAdapter();
        private РецептыTableAdapter recipesAdapter = new РецептыTableAdapter();

        public ДобавитьИнгредиент()
        {
            InitializeComponent();
        }

        private void ДобавитьИнгредиент_Load(object sender, EventArgs e)
        {
            recipesAdapter.Fill(db.Рецепты);
            ingAdapter.Fill(db.Ингредиенты);

            cmbRecipe.DataSource = db.Рецепты;
            cmbRecipe.DisplayMember = "название";
            cmbRecipe.ValueMember = "id_Rec";
        }

        private void btnAddIng_Click(object sender, EventArgs e)
        {
            string prodName = txtProductName.Text.Trim();

            if (string.IsNullOrEmpty(prodName) ||
                !int.TryParse(txtWeight.Text.Trim(), out int weight) ||
                !int.TryParse(txtCalories.Text.Trim(), out int calories))
            {
                MessageBox.Show("Введите название продукта, а вес и калории укажите числами!");
                return;
            }

            DataRow newRow = db.Ингредиенты.NewRow();
            newRow["id_Rec"] = cmbRecipe.SelectedValue;
            newRow["Название_продукта"] = prodName;
            newRow["Вес"] = weight;
            newRow["Ккал_на_100г"] = calories;

            db.Ингредиенты.Rows.Add(newRow);
            ingAdapter.Update(db.Ингредиенты);

            MessageBox.Show("Ингредиент успешно добавлен!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            btnAddIng_Click(sender, e);
        }

        private void btnAddIng_Click_1(object sender, EventArgs e)
        {
            btnAddIng_Click(sender, e);
        }
    }
}
