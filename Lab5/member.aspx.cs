using System;

namespace WebApplicationMaster.Lab5
{
    public partial class member : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if ((string)Session["type"] != "member")
            {
                Response.Redirect("Login.aspx");
                return;
            }
            Label2.Text = "Welcome, " + Server.HtmlEncode((string)Session["Username"]) + "!";
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}