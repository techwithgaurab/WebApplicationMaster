using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace WebApplicationMaster.Lab5
{
    public partial class Update_Delete : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["WebAppA25DB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

            if ((string)Session["type"] != "admin")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack) LoadUsers();
        }

        void LoadUsers()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("select ID, username, fullname, email, type from users", cs);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
            catch (SqlException ex)
            {
                ShowMessage("Could not load users: " + ex.Message, false);
            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("select username, fullname, email, type from users where ID=@id", con);
                    cmd.Parameters.AddWithValue("@id", GridView1.SelectedValue);
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtUsername.Text = dr["username"].ToString();
                            txtFullName.Text = dr["fullname"].ToString();
                            txtEmail.Text = dr["email"].ToString();
                            ddlType.SelectedValue = dr["type"].ToString();
                            lblMessage.Text = "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Could not read the record: " + ex.Message, false);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (GridView1.SelectedValue == null)
            {
                ShowMessage("Select a record first.", false);
                return;
            }

            if (txtUsername.Text.Trim() == "")
            {
                ShowMessage("Username cannot be empty.", false);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand(
                        "update users set username=@u, fullname=@f, email=@e, type=@t where ID=@id " +
                        "and not exists (select * from users where username=@u and ID<>@id)", con);
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@f", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@t", ddlType.SelectedValue);
                    cmd.Parameters.AddWithValue("@id", GridView1.SelectedValue);
                    con.Open();

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        LoadUsers();
                        ShowMessage("Record updated successfully.", true);
                    }
                    else
                    {
                        ShowMessage("Not updated. The username is taken or the record no longer exists.", false);
                    }
                }
            }
            catch (SqlException ex)
            {
                ShowMessage("Update failed: " + ex.Message, false);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (GridView1.SelectedValue == null)
            {
                ShowMessage("Select a record first.", false);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("delete from users where ID=@id and type<>'admin'", con);
                    cmd.Parameters.AddWithValue("@id", GridView1.SelectedValue);
                    con.Open();

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        GridView1.SelectedIndex = -1;
                        txtUsername.Text = txtFullName.Text = txtEmail.Text = "";
                        LoadUsers();
                        ShowMessage("Record deleted successfully.", true);
                    }
                    else
                    {
                        ShowMessage("Not deleted. Admin accounts are protected.", false);
                    }
                }
            }
            catch (SqlException ex)
            {
                ShowMessage("Delete failed: " + ex.Message, false);
            }
        }

        void ShowMessage(string text, bool success)
        {
            lblMessage.ForeColor = success ? System.Drawing.Color.Green : System.Drawing.Color.Red;
            lblMessage.Text = Server.HtmlEncode(text);
        }
    }
}