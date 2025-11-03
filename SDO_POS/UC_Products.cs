using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;
using System.IO;

namespace SDO_POS
{
    public partial class UC_Products : UserControl
    {
        

        public UC_Products()
        {
            InitializeComponent();
        }
        //DBConnection is a separate class that i used to handle the database connection
        static string connectionString = DBConnection.GetDatabasePath();
        SQLiteConnection con = new SQLiteConnection(connectionString);
        private void LoadProducts()
        {
            try
            {
                con.Open();
                SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT ProductID, ProductName, CategoryID, Price, Quantity FROM Products", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                lblCount.Text = dt.Rows.Count.ToString()+" Products";
                dgvProducts.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FindProducts()
        {
            string searchTerm = txtSearch.Text;
            try
            {
                con.Open();
                SQLiteDataAdapter da = new SQLiteDataAdapter("SELECT ProductID, ProductName, CategoryID, Price, Quantity FROM Products WHERE ProductName LIKE @searchTerm", con);
                da.SelectCommand.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProducts.DataSource = dt;
                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            FindProducts();
        }

        
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            FormAddProduct frm = new FormAddProduct();
            frm.ShowDialog();
            LoadProducts();
        }
                
        private void UC_Products_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadProducts();
        }
    }
}
