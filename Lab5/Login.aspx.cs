using System;
using System.Configuration;
using System.Data.SqlClient;

namespace WebApplicationMaster.Lab5
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["WebAppA25DB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("select type from users where username=@u and password=@p", con);
                cmd.Parameters.AddWithValue("@u", TextBox1.Text);
                cmd.Parameters.AddWithValue("@p", TextBox2.Text);

                con.Open();
                string type = (string)cmd.ExecuteScalar();

                if (type == null)
                {
                    Label4.Text = "Invalid username or password";
                    return;
                }

                Session["Username"] = TextBox1.Text;
                Session["type"] = type;

                if (type == "admin")
                {
                    Response.Redirect("admin.aspx");
                }
                else if (type == "member")
                {
                    Response.Redirect("member.aspx");
                }
                else
                {
                    Response.Redirect("userhome.aspx");
                }
            }
        }
    }
}