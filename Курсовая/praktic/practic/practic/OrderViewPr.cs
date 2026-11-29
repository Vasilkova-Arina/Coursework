using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace practic
{
    public partial class OrderViewPr : Form
    {
        //private string cmdStr =
        //@"SELECT 
        //     p.PaymentID,
        //     pr.ProductName,
        //     p.PaymentCountProduct,
        //     CONCAT(u.UserFirstName, ' ', u.UserName, ' ', u.UserThreeName) AS FIO,
        //     mp.MethodPaymentName,
        //     p.PaymentSumma,
        //     st.StatusName
        //FROM Payment p
        //JOIN Product pr       ON pr.ProductID       = p.PaymentProduct
        //JOIN User u           ON u.UserID           = p.PaymentUser
        //JOIN MethodPayment mp ON mp.MethodPaymentID = p.PaymentMethod
        //JOIN Status st        ON st.StatusID        = p.PaymentStatus;";
        public OrderViewPr()
        {
            InitializeComponent();
            SetupGrid();
            LoadFilters();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void OrderViewPr_Load(object sender, EventArgs e)
        {
            LoadData();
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
        private void LoadData()
        {

            string cmdSQL = @"SELECT p.PaymentID, pr.ProductName, p.PaymentCountProduct, 
                                     CONCAT(u.UserThreeName, ' ', u.UserFirstName, ' ', u.UserName) AS FIO,
                                     mp.MethodPaymentName, p.PaymentSumma, st.StatusName,
                                     p.PaymentProduct, p.PaymentUser, p.PaymentMethod, p.PaymentStatus
                              FROM Payment p
                              JOIN Product pr ON pr.ProductID = p.PaymentProduct
                              JOIN User u ON u.UserID = p.PaymentUser
                              JOIN Status st ON st.StatusID = p.PaymentStatus
                              JOIN MethodPayment mp ON mp.MethodPaymentID = p.PaymentMethod
                              WHERE 1=1";

            int orderId = 0;
            string searchText = txtPoick.Text.Trim();

            if (!string.IsNullOrEmpty(searchText) && searchText != "Поиск")
            {
                if (int.TryParse(searchText, out int parsedId))
                {
                    orderId = parsedId;
                    cmdSQL += " AND p.PaymentID = @orderId";
                }
                else
                {
                    cmdSQL += " AND pr.ProductName LIKE @searchText";
                }
            }

            if (cmbFil.SelectedIndex > 0)
            {
                cmdSQL += " AND st.StatusName = @statusName";
            }

            if (cmbSort.SelectedIndex == 1)
                cmdSQL += " ORDER BY mp.MethodPaymentName ASC";
            else if (cmbSort.SelectedIndex == 2)
                cmdSQL += " ORDER BY mp.MethodPaymentName DESC";
            else
                cmdSQL += " ORDER BY p.PaymentID";

            using (var conn = Connection.GetConnection())
            using (var cmd = new MySqlCommand(cmdSQL, conn))
            {
                if (orderId > 0)
                    cmd.Parameters.AddWithValue("@orderId", orderId);

                if (!string.IsNullOrEmpty(searchText) && searchText != "Поиск" && !int.TryParse(searchText, out _))
                    cmd.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                if (cmbFil.SelectedIndex > 0)
                    cmd.Parameters.AddWithValue("@statusName", cmbFil.SelectedItem.ToString());

                conn.Open();
                var da = new MySqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }

            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["PaymentID"].HeaderText = "Номер";
                dataGridView1.Columns["ProductName"].HeaderText = "Товар";
                dataGridView1.Columns["PaymentCountProduct"].HeaderText = "Кол-во";
                dataGridView1.Columns["FIO"].HeaderText = "Пользователь";
                dataGridView1.Columns["MethodPaymentName"].HeaderText = "Способ оплаты";
                dataGridView1.Columns["PaymentSumma"].HeaderText = "Сумма";
                dataGridView1.Columns["StatusName"].HeaderText = "Статус";

                dataGridView1.Columns["PaymentProduct"].Visible = false;
                dataGridView1.Columns["PaymentUser"].Visible = false;
                dataGridView1.Columns["PaymentMethod"].Visible = false;
                dataGridView1.Columns["PaymentStatus"].Visible = false;
            }
            label2.Text = "Количество записей: " + dataGridView1.Rows.Count.ToString();
            PaginationHelper pager = new PaginationHelper(dataGridView1, this, 10);
            pager.Draw(10, 600);

        }
        private void LoadFilters()
        {
            cmbFil.Items.Clear();
            cmbFil.Items.Add("Все статусы");
            using (var conn = Connection.GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT StatusName FROM Status", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbFil.Items.Add(reader.GetString(0));
                    }
                }
            }
            cmbFil.SelectedIndex = 0;

            cmbSort.Items.Clear();
            cmbSort.Items.Add("Без сортировки");
            cmbSort.Items.Add("По способу оплаты (А-Я)");
            cmbSort.Items.Add("По способу оплаты (Я-А)");
            cmbSort.SelectedIndex = 0;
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

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (txtPoick.Text == "Поиск") txtPoick.Text = "";
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPoick.Text)) txtPoick.Text = "Поиск";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label4.Text =$"Добро пожаловать: {Session.CurrentUser.Fio} | {DateTime.Now:dd.MM.yyyy HH:mm:ss}";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtPoick.Text = "Поиск";
            if (cmbFil.Items.Count > 0) cmbFil.SelectedIndex = 0;
            if (cmbSort.Items.Count > 0) cmbSort.SelectedIndex = 0;
            LoadData();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "StatusName")
            {
                string status = e.Value?.ToString();

                if (status == "Собран")
                {
                    e.CellStyle.BackColor = Color.LightGreen;
                    e.CellStyle.ForeColor = Color.Black;
                }
                else if (status == "В сборке")
                {
                    e.CellStyle.BackColor = Color.Orange;
                    e.CellStyle.ForeColor = Color.Black;
                }
                else if (status == "В ожидании")
                {
                    e.CellStyle.BackColor = Color.LightCoral;
                    e.CellStyle.ForeColor = Color.White;
                }
            }
        }
    }
}
