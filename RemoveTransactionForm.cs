using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace PersonalFinanceTracker
{
    public partial class RemoveTransactionForm : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["FinanceDB"].ConnectionString;

        public RemoveTransactionForm()
        {
            InitializeComponent();
        }

        private void btnRmv_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtId.Text) || !int.TryParse(txtId.Text, out int transactionId))
                {
                    MessageBox.Show("Please enter a valid numeric Transaction ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Delete transaction by ID
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Transactions WHERE TransactionID = @ID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ID", transactionId);

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Transaction deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("No transaction found with that ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Refresh main dashboard after deletion
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while deleting transaction:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtId_TextChanged(object sender, EventArgs e) { }
        private void lblId_Click(object sender, EventArgs e) { }

        private void RemoveTransactionForm_Load(object sender, EventArgs e)
        {

        }
    }
}
