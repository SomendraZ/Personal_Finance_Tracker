using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


namespace PersonalFinanceTracker
{
    public partial class PersonalFinanceTracker : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["FinanceDB"].ConnectionString;

        private DateTimePicker dateTimePicker1;
        private TextBox txtCategory;
        private ComboBox cmbType;
        private TextBox txtAmount;
        private TextBox txtNote;

        public PersonalFinanceTracker()
        {
            InitializeComponent();

            dateTimePicker1 = new DateTimePicker { Value = DateTime.Now, Visible = false };
            Controls.Add(dateTimePicker1);

            txtCategory = new TextBox { Visible = false };
            Controls.Add(txtCategory);

            cmbType = new ComboBox { Visible = false };
            cmbType.Items.AddRange(new string[] { "Income", "Expense" });
            cmbType.SelectedIndex = 0;
            Controls.Add(cmbType);

            txtAmount = new TextBox { Visible = false };
            Controls.Add(txtAmount);

            txtNote = new TextBox { Visible = false };
            Controls.Add(txtNote);
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadTransactions();
            CalculateSummary();
            LoadCharts();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddTransactionForm addForm = new AddTransactionForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadTransactions();
                CalculateSummary();
                LoadCharts();
            }
        }

        private void btnRmv_Click(object sender, EventArgs e)
        {
            RemoveTransactionForm removeForm = new RemoveTransactionForm();
            if (removeForm.ShowDialog() == DialogResult.OK)
            {
                LoadTransactions();
                CalculateSummary();
                LoadCharts();
            }
        }

        private void LoadTransactions()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Transactions ORDER BY Date DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                if (dataGridView1.Columns.Contains("TransactionID"))
                {
                    var idColumn = dataGridView1.Columns["TransactionID"];
                    idColumn.HeaderText = "ID";
                    idColumn.DisplayIndex = 0;
                    idColumn.Width = 60;
                    idColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                }

                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    if (col.Name != "TransactionID")
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9);
                dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
                dataGridView1.DefaultCellStyle.BackColor = Color.White;
                dataGridView1.EnableHeadersVisualStyles = false;
                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSteelBlue;
                dataGridView1.RowTemplate.Height = 28;
                dataGridView1.BorderStyle = BorderStyle.Fixed3D;
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.ScrollBars = ScrollBars.Both;

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells["Type"].Value != null)
                    {
                        string type = row.Cells["Type"].Value.ToString();

                        if (type.Equals("Income", StringComparison.OrdinalIgnoreCase))
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                            row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 240, 180);
                        }
                        else if (type.Equals("Expense", StringComparison.OrdinalIgnoreCase))
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                            row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 170, 170);
                        }
                    }
                }

                dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
            }
        }

        private void CalculateSummary()
        {
            decimal totalIncome = 0, totalExpense = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Type"].Value != null && row.Cells["Amount"].Value != null)
                {
                    string type = row.Cells["Type"].Value.ToString();
                    decimal amount = Convert.ToDecimal(row.Cells["Amount"].Value);

                    if (type == "Income")
                        totalIncome += amount;
                    else if (type == "Expense")
                        totalExpense += amount;
                }
            }

            decimal balance = totalIncome - totalExpense;

            lblIncome.Text = "Total Income: ₹" + totalIncome.ToString("N2");
            lblExpense.Text = "Total Expense: ₹" + totalExpense.ToString("N2");
            lblBalance.Text = "Balance: ₹" + balance.ToString("N2");

            lblIncome.ForeColor = Color.FromArgb(0, 140, 0);
            lblExpense.ForeColor = Color.FromArgb(200, 0, 0);

            if (balance > 0)
                lblBalance.ForeColor = Color.FromArgb(0, 120, 215);
            else if (balance < 0)
                lblBalance.ForeColor = Color.Red;
            else
                lblBalance.ForeColor = Color.Gray;

            lblIncome.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblExpense.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblBalance.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            lblIncome.BackColor = Color.FromArgb(235, 255, 235);
            lblExpense.BackColor = Color.FromArgb(255, 235, 235);
            lblBalance.BackColor = Color.FromArgb(235, 240, 255);
        }

        private void LoadCharts()
        {
            LoadPieChart();
            LoadBarChart();
        }

        private void LoadPieChart()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

            ChartArea pieArea = new ChartArea("PieArea");
            chart1.ChartAreas.Add(pieArea);

            Series pieSeries = new Series("Expenses")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                LabelFormat = "₹{0:N0}"
            };

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Category, SUM(Amount) AS Total FROM Transactions WHERE Type='Expense' GROUP BY Category";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    pieSeries.Points.AddXY(reader["Category"].ToString(), Convert.ToDecimal(reader["Total"]));
                }
            }

            chart1.Titles.Clear();
            chart1.Titles.Add("Expense Breakdown by Category");
            chart1.Legends.Clear();
            chart1.Legends.Add("Legend");
            chart1.Series.Add(pieSeries);
        }

        private void LoadBarChart()
        {
            chart2.Series.Clear();
            chart2.ChartAreas.Clear();

            ChartArea area = new ChartArea("DateArea");
            area.AxisX.Title = "Date";
            area.AxisY.Title = "Amount (₹)";
            area.AxisX.LabelStyle.Format = "dd-MMM";
            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisX.IntervalType = DateTimeIntervalType.Days;
            area.AxisX.Interval = 1;
            chart2.ChartAreas.Add(area);

            Series seriesIncome = new Series("Income")
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.DateTime,
                BorderWidth = 2,
                Color = Color.MediumSeaGreen
            };

            Series seriesExpense = new Series("Expense")
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.DateTime,
                BorderWidth = 2,
                Color = Color.IndianRed
            };

            Series seriesBalance = new Series("Balance")
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.DateTime,
                BorderWidth = 2,
                Color = Color.DodgerBlue
            };

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"
                        SELECT CONVERT(date, [Date]) AS TxDate,
                               SUM(CASE WHEN [Type]='Income' THEN Amount ELSE 0 END) AS IncomeTotal,
                               SUM(CASE WHEN [Type]='Expense' THEN Amount ELSE 0 END) AS ExpenseTotal
                        FROM Transactions
                        GROUP BY CONVERT(date, [Date])
                        ORDER BY CONVERT(date, [Date])";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        decimal runningBalance = 0m;
                        while (reader.Read())
                        {
                            DateTime date = Convert.ToDateTime(reader["TxDate"]);
                            decimal income = reader["IncomeTotal"] != DBNull.Value ? Convert.ToDecimal(reader["IncomeTotal"]) : 0m;
                            decimal expense = reader["ExpenseTotal"] != DBNull.Value ? Convert.ToDecimal(reader["ExpenseTotal"]) : 0m;
                            runningBalance += (income - expense);

                            seriesIncome.Points.AddXY(date, income);
                            seriesExpense.Points.AddXY(date, expense);
                            seriesBalance.Points.AddXY(date, runningBalance);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading chart: " + ex.Message);
            }

            chart2.Titles.Clear();
            chart2.Titles.Add("Datewise Income, Expense and Balance (Running)");
            chart2.Legends.Clear();
            chart2.Legends.Add(new Legend("Legend"));

            chart2.Series.Add(seriesIncome);
            chart2.Series.Add(seriesExpense);
            chart2.Series.Add(seriesBalance);

            foreach (Series s in chart2.Series)
            {
                s.MarkerStyle = MarkerStyle.Circle;
                s.MarkerSize = 6;
            }

            chart2.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
            chart2.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void chart1_Click(object sender, EventArgs e) { }
        private void lblBalance_Click(object sender, EventArgs e) { }
        private void lblExpense_Click(object sender, EventArgs e) { }
        private void lblIncome_Click(object sender, EventArgs e) { }
        private void lblHeading_Click(object sender, EventArgs e) { }
        private void chart2_Click(object sender, EventArgs e) { }
    }
}
