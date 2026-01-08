using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Net;

namespace Classwork1
{
    public partial class LoginPage : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\hitan\\OneDrive\\Desktop\\Classwork1\\App_Data\\userdatabase.mdf;Integrated Security=True");


        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        protected void btnsignin_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("select username , password from userlogin where username = '"+txtuname.Text+"' and password = '"+txtpass.Text+"'",con);
            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                Session["username"] = txtuname.Text;
                Response.Redirect("Homepage.aspx");
            }
            else
            {
                Response.Write("username and password doesn't match");
            }
            Session["Username"] = txtuname.Text;

            HttpCookie userCookie = new HttpCookie("userinfo");
            userCookie["Userinfo"] = txtuname.Text;
            userCookie.Expires = DateTime.Now.AddDays(1);
            Response.Redirect("Homepage.aspx");

            
        }
    }
}