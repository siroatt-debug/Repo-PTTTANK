using AutoPage;
using Techcon;
using System;
using System.Collections.Generic;
using System.Data;
using System.DirectoryServices;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using RequestSafety.App_Code;

namespace RequestSafety
{
    public partial class Login : PageAutomation
    {
        private string LDAPPATH = "LDAP://app.epsilonsolution.com/DC=epsilon,DC=com";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                Database db = new Database();

                LDAPPATH = getConfig("LDAP");
                string domain = getConfig("DomainName");
                if (AuthenticatebyDB(txtUserName.Text, txtPassword.Text))
                {
                    //DataTable dt2 = db.DoGetQuery(string.Format("sp_checklogon '{0}'", txtUserName.Text.ToLower()));

                    //if (!db.chktable(dt2))
                    //{
                    FormsAuthentication.SetAuthCookie(txtUserName.Text.ToLower(), true);

                    db.DoGetQuery(string.Format("sp_login '{0}'", txtUserName.Text.ToLower()));
                    string[] roles = Authorize.getRole(txtUserName.Text.ToLower());

                    if (Authorize.checkRole(roles, new string[] { "รปภ." }))
                    {
                        Redirect("Search.aspx", false);
                    }
                    else if (Authorize.checkRole(roles, new string[] { "ผู้ควบคุมงาน", "ผู้จัดอบรม" }))
                    {
                        Redirect("WorkList.aspx", false);
                    }
                    else
                    {
                        Redirect("Default.aspx", false);
                    }

                    //Redirect(FormsAuthentication.GetRedirectUrl(txtUserName.Text.ToLower(), false), true);
                    //Response.Redirect(FormsAuthentication.GetRedirectUrl(txtUserName.Text.ToLower(), false));
                    //}
                    //else
                    //{
                    //    alert("มีผู้ใช้งาน User Name นี้อยู่");
                    //}
                }
                else if (AuthenticateUser(domain, txtUserName.Text, txtPassword.Text))
                {
                    //DataTable dt2 = db.DoGetQuery(string.Format("sp_checklogon '{0}'", txtUserName.Text.ToLower()));

                    //if (!db.chktable(dt2))
                    //{
                    FormsAuthentication.SetAuthCookie(txtUserName.Text.ToLower(), true);

                    db.DoGetQuery(string.Format("sp_login '{0}'", txtUserName.Text.ToLower()));

                    string[] roles = Authorize.getRole(txtUserName.Text.ToLower());

                    if(Authorize.checkRole(roles,new string[] { "รปภ." }))
                    {
                        Redirect("Search.aspx", false);
                    }
                    else if (Authorize.checkRole(roles, new string[] { "ผู้ควบคุมงาน" , "ผู้จัดอบรม" }))
                    {
                        Redirect("WorkList.aspx", false);
                    }
                    else 
                    {
                        Redirect("Default.aspx", false);
                    }

                    //Response.Redirect(FormsAuthentication.GetRedirectUrl(txtUserName.Text.ToLower(), false));
                    //Redirect(FormsAuthentication.GetRedirectUrl(txtUserName.Text.ToLower(), false), true);
                    //}
                    //else
                    //{
                    //    alert("มีผู้ใช้งาน User Name นี้อยู่");
                    //}
                }
                else 
                {
                    alert("User Name หรือ Password ไม่ถูกต้อง");
                }
            }

        }

        public bool AuthenticatebyDB(string username, string password)
        {
            Database db = new Database();

            if (!checkSecure(username))
                return false;

            if (!checkSecure(password))
                return false;

            string penc = MyFunction.Encrypt(password);

            DataTable dt = db.DoGetQuery(string.Format("select * from MST_Employee where username='{0}' and password='{1}'", username, penc));

            if (db.chktable(dt))
            {
                return true;
            }

            return false;
        }

        public bool AuthenticateUser(string domain, string username, string password)
        {
            string domainAndUsername = domain + @"\" + username;
            DirectoryEntry entry = new DirectoryEntry(LDAPPATH, domainAndUsername, password);
            try
            {
                // Bind to the native AdsObject to force authentication.
                Object obj = entry.NativeObject;
                DirectorySearcher search = new DirectorySearcher(entry);
                search.Filter = "(SAMAccountName=" + username + ")";
                search.PropertiesToLoad.Add("cn");
                SearchResult result = search.FindOne();
                if (null == result)
                {
                    return false;
                }
                // Update the new path to the user in the directory
                LDAPPATH = result.Path;
            }
            catch (Exception ex)
            {
                return false;
                //throw new Exception("Error authenticating user." + ex.Message);
            }
            return true;
        }

    }
}