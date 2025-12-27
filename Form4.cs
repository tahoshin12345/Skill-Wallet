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

namespace Skill_Wallet
{
    public partial class Dashboard : Form
    {
        string connectionString = @"Data Source=TAHOSHIN\SQLEXPRESS;Initial Catalog=SkillWallet;Integrated Security=True";
        private string userEmail;
        public Dashboard(string email)
        {
            InitializeComponent();
            userEmail = email;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            DisplayWelcomeMessage();
        }
        private void DisplayWelcomeMessage()
        {
            // Query to get names based on the email passed from Form1
            string query = "SELECT First_name, Last_name FROM Users WHERE email = @email";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", userEmail);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string fname = reader["First_name"].ToString();
                                string lname = reader["Last_name"].ToString();
                                
                                lblHello.Text = "Hello, " + fname + " " + lname;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading user: " + ex.Message);
                }
            }
        }
    }
}
