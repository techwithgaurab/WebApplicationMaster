using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplicationMaster.Lab5
{
    public partial class lab5 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            string type = (string)Session["type"];

            if (type != "admin" && type != "member")
            {
                HideMenuItem(this, "View Details");
            }
        }

        private void HideMenuItem(Control parent, string text)
        {
            foreach (Control c in parent.Controls)
            {
                Menu menu = c as Menu;

                if (menu != null)
                {
                    for (int i = menu.Items.Count - 1; i >= 0; i--)
                    {
                        if (menu.Items[i].Text == text)
                        {
                            menu.Items.RemoveAt(i);
                        }
                    }
                }

                HideMenuItem(c, text);
            }
        }
    }
}