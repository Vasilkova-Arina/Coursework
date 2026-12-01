using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace practic
{
    public partial class Basket : Form
    {
        public Basket()
        {
            InitializeComponent();
            LoadCart();
            SetupGrid();
        }
        private void SetupGrid()
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AllowUserToOrderColumns = true;

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.ScrollBars = ScrollBars.Both;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label3.Text = $"Добро пожаловать: {Session.CurrentUser.Fio} | {DateTime.Now:dd.MM.yyyy HH:mm:ss}";
        }

        private void Basket_Load(object sender, EventArgs e)
        {
            
        }
        private void LoadCart()
        {
            if (Cart.Items.Count == 0)
            {
                dataGridView1.DataSource = null;
                label6.Text = "0 руб.";
                return;
            }


            DataTable dt = new DataTable();
            dt.Columns.Add("ProductID", typeof(int));
            dt.Columns.Add("ProductName", typeof(string));
            dt.Columns.Add("Price", typeof(double));
            dt.Columns.Add("CategoryName", typeof(string));
            dt.Columns.Add("Count", typeof(int));
            dt.Columns.Add("Sum", typeof(double)); 

            double totalSum = 0;

            foreach (var item in Cart.Items)
            {
                double rowSum = item.Price * item.Count;
                totalSum += rowSum;

                dt.Rows.Add(item.ProductID, item.ProductName, item.Price, item.CategoryName, item.Count, rowSum);
            }

            dataGridView1.DataSource = dt;

            dataGridView1.Columns["ProductID"].Visible = false;
            dataGridView1.Columns["ProductName"].HeaderText = "Товар";
            dataGridView1.Columns["Price"].HeaderText = "Цена";
            dataGridView1.Columns["CategoryName"].HeaderText = "Категория";
            dataGridView1.Columns["Count"].HeaderText = "Кол-во";
            dataGridView1.Columns["Sum"].HeaderText = "Сумма";

            label6.Text = $"{totalSum} руб.";

            label4.Text = $"Количество записей: {dataGridView1.Rows.Count}";
        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dataGridView1.ClearSelection();
                dataGridView1.Rows[e.RowIndex].Selected = true;

                int selectedId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ProductID"].Value);
                var item = Cart.Items.FirstOrDefault(x => x.ProductID == selectedId);

                if (item != null)
                {
                    if (MessageBox.Show($"Удалить \"{item.ProductName}\" из корзины?", "Удаление", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        Cart.Items.Remove(item);
                        LoadCart(); 
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.Count > 1)
            {
                Form pastForm = Application.OpenForms[Application.OpenForms.Count - 2];
                pastForm.Show();
            }

            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар в таблице!");
                return;
            }

            int newCount;
            if (!int.TryParse(txtCount.Text, out newCount) || newCount <= 0)
            {
                MessageBox.Show("Введите корректное количество (целое число больше 0)!");
                return;
            }

            int selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ProductID"].Value);

            var item = Cart.Items.FirstOrDefault(x => x.ProductID == selectedId);
            if (item != null)
            {
                item.Count = newCount;
                LoadCart();
                txtCount.Text = "";
            }
        }
    }
}
