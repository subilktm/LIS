using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Exception : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request["msgid"] == "1")
        {
            lblMessage.Text = "Session failed, Please login again";
        }
        else if (Request["msgid"] == "2")
        {
            lblMessage.Text = "Form authorization failed";
        }
    }
}