using System;
using System.Configuration;
using System.Data.SqlClient;

namespace WebApplicationMaster.Lab5
{
    public partial class userhome : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["type"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            string username = (string)Session["Username"];
            Label1.Text = "Welcome, " + Server.HtmlEncode(username) + "!";

            string cs = ConfigurationManager.ConnectionStrings["WebAppA25DB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("select fullname, email, phone, gender from users where username=@u", con);
                cmd.Parameters.AddWithValue("@u", username);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        Label2.Text = Server.HtmlEncode(dr["fullname"].ToString());
                        Label3.Text = Server.HtmlEncode(dr["email"].ToString());
                        Label4.Text = Server.HtmlEncode(dr["phone"].ToString());
                        Label5.Text = Server.HtmlEncode(dr["gender"].ToString());
                    }
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}