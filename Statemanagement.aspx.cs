using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Classwork1
{
    public partial class Statemanagement : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button2_Click(object sender, EventArgs e)
        {

            HiddenField1.Value = "12345";
            lblhiddenfield.Text = "Hidden Field Value is:" + HiddenField1.Value;
        }

        protected void txtviewstate_TextChanged(object sender, EventArgs e)
        {
            ViewState["username"] = txtviewstate.Text;
            if (ViewState["username"] !=null)
                lblviewstate.Text = "Hello" + ViewState["username"];

        }

        protected void btncrdeatecookie_Click(object sender, EventArgs e)
        {
            Response.Cookies["mycookie"].Value = txtcookie.Text;
            Response.Cookies["mycookie"].Expires = DateTime.Now.AddMinutes(2);
            //Response.Cookies.Add(Response.Cookies["mycookie"]);
            lblcookie.Text = "cookie created";


        }

        protected void btnresponsecookie_Click(object sender, EventArgs e)
        {
            if (Request.Cookies["mycookie"] != null)
            {
                lblcookie.Text = "Cookie Value:" + Request.Cookies["mycookie"].Value;
            }
            else
            {
                lblcookie.Text = "Cookie Not Found";
            }

        }

        protected void btncrdeatecookie0_Click(object sender, EventArgs e)
        {
            Response.Redirect("/Statemanagement.aspx?data=" + txtsquery.Text);
        }
    }
}