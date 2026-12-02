using AutoPage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RequestSafety
{
    public partial class tokenlogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string k = Request.QueryString["k"];
            if (k != null&&k!="")
            {
                Database db = new Database();
                DataTable dt=db.DoGetQuery(string.Format("sp_checktoken '{0}'", k));

                if (db.chktable(dt))
                {
                    FormsAuthentication.SetAuthCookie(k, true);

                    string i = Request.QueryString["i"];
                    if (i != null && i != "") Response.Redirect("Request.aspx?k=" + k + "&i=" + i);
                    else
                        Response.Redirect("Request.aspx?k=" + k);
                }
            }

            Response.Redirect("NoAuthorize.aspx");
        }
    }
}