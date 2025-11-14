using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace PersonalFinanceTracker
{
    public partial class AddTransactionForm : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["FinanceDB"].ConnectionString;

        public AddTransactionForm()
        {
            InitializeComponent();
            cmbType.Items.AddRange(new string[] { "Income", "Expense" });
            cmbType.SelectedIndex = 0;
            dateTimePicker1.Value = DateTime.Now;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtCategory.Text))
                {
                    MessageBox.Show("Please enter a category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAmount.Text) || !decimal.TryParse(txtAmount.Text, out decimal amount))
                {
                    MessageBox.Show("Please enter a valid amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Insert transaction
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Transactions (Date, Category, Type, Amount, Note) VALUES (@Date, @Category, @Type, @Amount, @Note)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Date", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@Category", txtCategory.Text);
                    cmd.Parameters.AddWithValue("@Type", cmbType.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@Note", txtNote.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Transaction added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding transaction:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtNote_TextChanged(object sender, EventArgs e) { }
        private void lblNote_Click(object sender, EventArgs e) { }
        private void txtAmount_TextChanged(object sender, EventArgs e) { }
        private void lblAmount_Click(object sender, EventArgs e) { }
        private void cmbType_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lblType_Click(object sender, EventArgs e) { }
        private void txtCategory_TextChanged(object sender, EventArgs e) { }
        private void lblCategory_Click(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void lblDate_Click(object sender, EventArgs e) { }

        private void AddTransactionForm_Load(object sender, EventArgs e)
        {

        }
    }
}
