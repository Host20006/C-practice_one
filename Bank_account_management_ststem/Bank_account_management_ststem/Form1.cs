
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Bank_account_management_ststem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        static string connect = "data source=.;Initial Catalog=Bank;integrated security=true";

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // insertion

                SqlConnection conn = new SqlConnection(connect);
                conn.Open();

                string query = "insert into Accounts(Full_name, Deposit, Dateofcreate_account) " +
                    "values(@Full_name, @Deposit, " +
                    "CASE WHEN @Dateofcreate_account = '' THEN CAST(GETDATE() AS DATE) " +
                    "ELSE CONVERT(DATE, @Dateofcreate_account) END)";

                SqlCommand command = new SqlCommand(query, conn);

                command.Parameters.AddWithValue("@Full_name", txtAccountName.Text);
                command.Parameters.AddWithValue("@Deposit", txtDeposit.Text);
                command.Parameters.AddWithValue("@Dateofcreate_account", txtDatacreated.Text);

                command.ExecuteNonQuery();

                MessageBox.Show("data inserted successfully");

                conn.Close();

                button4_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                // Reading data

                SqlConnection conn = new SqlConnection(connect);

                string query = "select * from Accounts";

                SqlDataAdapter data = new SqlDataAdapter(query, conn);

                DataSet ds = new DataSet();

                data.Fill(ds);

                dataGridView1.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // update

                SqlConnection conn = new SqlConnection(connect);
                conn.Open();

                string query = "update Accounts " +
                    "set Full_name = @Full_name, " +
                    "Deposit = @Deposit, " +
                    "Dateofcreate_account = " +
                    "CASE WHEN @Dateofcreate_account = '' THEN CAST(GETDATE() AS DATE) " +
                    "ELSE CONVERT(DATE, @Dateofcreate_account) END " +
                    "where Account_id = @Account_id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Account_id", txtaccountid.Text);
                cmd.Parameters.AddWithValue("@Full_name", txtAccountName.Text);
                cmd.Parameters.AddWithValue("@Deposit", txtDeposit.Text);
                cmd.Parameters.AddWithValue("@Dateofcreate_account", txtDatacreated.Text);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("the data is updated");
                }
                else
                {
                    MessageBox.Show("there is no data found");
                }

                conn.Close();

                button4_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // delete

                SqlConnection conn = new SqlConnection(connect);

                SqlCommand cmd = new SqlCommand(
                    "delete from Accounts where Account_id = @Account_id", conn
                );

                cmd.Parameters.AddWithValue("@Account_id", txtaccountid.Text);

                conn.Open();

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("data is deleted");

                txtaccountid.Clear();
                txtAccountName.Clear();
                txtDeposit.Clear();
                txtDatacreated.Clear();

                button4_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            txtaccountid.Text = "";
            txtAccountName.Text = "";
            txtDeposit.Text = "";
            txtDatacreated.Text = "";
        }


        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // count button

                SqlConnection connection = new SqlConnection(connect);

                SqlCommand cmd = new SqlCommand("select count(*) from Accounts", connection);

                connection.Open();

                int count = (int)cmd.ExecuteScalar();

                lblcount.Text = count.ToString();

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void lblcount_Click(object sender, EventArgs e)
        {

        }
    }
}
                          