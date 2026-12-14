using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Configuration;

namespace WebApplicationMaster.Lab5
{
    public partial class admin : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["WebAppA25DB"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if ((string)Session["type"] != "admin")
            {
                Response.Redirect("Login.aspx");
                return;
            }
            if (!IsPostBack) LoadUsers();
        }

        void LoadUsers()
        {
            SqlDataAdapter da = new SqlDataAdapter("select ID, username, email, type from users", cs);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("delete from users where ID=@id and type<>'admin'", con);
                cmd.Parameters.AddWithValue("@id", GridView1.DataKeys[e.RowIndex].Value);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            LoadUsers();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}