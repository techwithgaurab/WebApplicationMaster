using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplicationMaster.Lab5
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string username = TextBox1.Text;
            string password = TextBox2.Text;

            string connectionString = ConfigurationManager.ConnectionStrings["WebAppA25DB"].ConnectionString;
            const string query = "SELECT Type FROM dbo.Users WHERE Username = @Username AND Password = @Password";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                // Parameters prevent SQL injection
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);

                connection.Open();
                object userType = command.ExecuteScalar();

                if (userType != null)
                {
                    Session["Username"] = username;
                    Session["UserType"] = userType.ToString();
                    Session["type"] = userType.ToString();   // used by admin.aspx

                    if (userType.ToString() == "admin")
                    {
                        Response.Redirect("admin.aspx");
                    }

                    Label4.ForeColor = System.Drawing.Color.Green;
                    Label4.Text = "Login successful. Welcome, " + username + "!";
                }
                else
                {
                    Label4.ForeColor = System.Drawing.Color.Red;
                    Label4.Text = "Invalid username or password";
                }
            }
        }
    }
}