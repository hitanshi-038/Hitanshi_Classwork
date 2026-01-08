using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Classwork1
{
    public partial class Homepage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.Cookies["userinfo"] != null)
                {
                    string user = Request.Cookies["userinfo"]["username"];
                    Label2.Text = "Welcome" + user;
                }
            }
        }
    }
}