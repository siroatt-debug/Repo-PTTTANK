using AutoPage;
using Techcon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RequestSafety
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Authorize.setSecure(true);
                txtLogin.Text = Authorize.getFullName();

                

                div_Menu.InnerHtml = Authorize.getMenu(Authorize.getLogin());
                if (!Authorize.getAuthorize(Authorize.getLogin()))
                    Response.Redirect("NoAuthorize.aspx");

            }


            ScriptManager.RegisterStartupScript(Page, typeof(Page), "DatePicker", "setDatePicker();", true);
        }

        protected void btnSignOut_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Database db = new Database();
            db.DoGetQuery(string.Format("sp_logout '{0}'", Authorize.getLogin()));
            Response.Redirect("login.aspx");

        }
    }
}