using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace WebApplicationMaster.Lab5
{
    public partial class ViewDetails : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["WebAppA25DB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            string type = (string)Session["type"];

            if (type != "admin" && type != "member")
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void btnFetch_Click(object sender, EventArgs e)
        {
            GridView1.SelectedIndex = -1;
            LoadGrid();
            DetailsView1.DataSource = null;
            DetailsView1.DataBind();
            pnlEdit.Visible = false;
            lblMessage.Text = "";
        }

        void LoadGrid()
        {
            SqlDataAdapter da = new SqlDataAdapter("select ID, fullname, email, role from RegisteredMembers", cs);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        DataTable ShowDetails()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from RegisteredMembers where ID=@id", cs);
            da.SelectCommand.Parameters.AddWithValue("@id", GridView1.SelectedValue);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DetailsView1.DataSource = dt;
            DetailsView1.DataBind();
            return dt;
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = ShowDetails();
            lblMessage.Text = "";
            pnlEdit.Visible = (string)Session["type"] == "admin" && dt.Rows.Count > 0;

            if (pnlEdit.Visible)
            {
                DataRow row = dt.Rows[0];
                txtName.Text = row["fullname"].ToString();
                txtEmail.Text = row["email"].ToString();
                txtPhone.Text = row["phone"].ToString();
                txtCity.Text = row["city"].ToString();

                string gender = row["gender"].ToString();
                ddlGender.SelectedValue = ddlGender.Items.FindByValue(gender) != null ? gender : "";
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if ((string)Session["type"] != "admin" || GridView1.SelectedValue == null) return;

            if (txtName.Text.Trim() == "")
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Full name cannot be empty.";
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "set xact_abort on; begin transaction; " +
                    "update RegisteredMembers set fullname=@f, email=@e, phone=@ph, city=@c, gender=@g where ID=@id; " +
                    "update users set fullname=@f, email=@e, phone=@ph, gender=@g " +
                    "where username=(select username from RegisteredMembers where ID=@id); " +
                    "commit;", con);

                cmd.Parameters.AddWithValue("@f", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@ph", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@c", txtCity.Text.Trim());
                cmd.Parameters.AddWithValue("@g", ddlGender.SelectedValue);
                cmd.Parameters.AddWithValue("@id", GridView1.SelectedValue);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadGrid();
            ShowDetails();
            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Text = "Record updated successfully.";
        }
    }
}