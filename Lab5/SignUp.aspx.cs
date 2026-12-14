using System;
using System.Configuration;
using System.Data.SqlClient;

namespace WebApplicationMaster.Lab5
{
    public partial class sign_up : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (TextBox1.Text.Trim() == "" || TextBox3.Text == "" || TextBox3.Text != TextBox4.Text)
            {
                Label6.Text = "Enter a username and matching passwords.";
                return;
            }

            if (TextBox5.Text.Trim() == "" || TextBox6.Text.Trim() == "" || TextBox7.Text.Trim() == "" ||
                (!RadioButton1.Checked && !RadioButton2.Checked && !RadioButton3.Checked))
            {
                Label6.Text = "Enter your full name, phone, city and gender.";
                return;
            }

            string gender = RadioButton1.Checked ? "Male" : RadioButton2.Checked ? "Female" : "Other";
            string cs = ConfigurationManager.ConnectionStrings["WebAppA25DB"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand(
                        "set xact_abort on; begin transaction; " +
                        "if not exists (select * from users where username=@u) begin " +
                        "insert into users(username, password, type, email, fullname, phone, gender) " +
                        "values(@u, @p, 'user', @e, @f, @ph, @g); " +
                        "insert into RegisteredMembers(fullname, username, email, phone, city, gender, role) " +
                        "values(@f, @u, @e, @ph, @c, @g, 'user'); " +
                        "end; commit;", con);

                    cmd.Parameters.AddWithValue("@u", TextBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", TextBox3.Text);
                    cmd.Parameters.AddWithValue("@e", TextBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@f", TextBox5.Text.Trim());
                    cmd.Parameters.AddWithValue("@ph", TextBox6.Text.Trim());
                    cmd.Parameters.AddWithValue("@c", TextBox7.Text.Trim());
                    cmd.Parameters.AddWithValue("@g", gender);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();

                    Label6.Text = rows > 0 ? "Sign up successful!" : "Username already exists.";
                }
            }
            catch (SqlException ex)
            {
                Label6.Text = "Database error: " + Server.HtmlEncode(ex.Message);
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }
    }
}