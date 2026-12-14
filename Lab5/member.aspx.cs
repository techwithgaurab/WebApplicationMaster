using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace WebApplicationMaster.Lab5
{
    public partial class member : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string type = (string)Session["type"];
            if (type != "member" && type != "admin")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            Label2.Text = "Welcome, " + Server.HtmlEncode((string)Session["Username"]) + "!";

            string cs = ConfigurationManager.ConnectionStrings["WebAppA25DB"].ConnectionString;
            SqlDataAdapter da = new SqlDataAdapter("select username, email from users where type='user'", cs);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}