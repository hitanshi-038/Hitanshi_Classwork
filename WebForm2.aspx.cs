using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Classwork1
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            Label2.Text  = "Trip Date Is : " + Calendar1.SelectedDate.ToString("dd-MMMM-yyyy") + " ** " + "Selected Day :" +Calendar1.SelectedDate.DayOfWeek.ToString();
            Label4.Text = "Current Date is:" + DateTime.Now.ToString("dd-MMMM-yyyy") + " ** " + "Current Day :" + DateTime.Now.DayOfWeek.ToString();
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string files = FileUpload1.FileName;
            string path = Server.MapPath("~\\Files\\") + files;
            FileUpload1.SaveAs(path);
            Label5.Text = "File Uploaded successfully!!!";

        }
    }
}