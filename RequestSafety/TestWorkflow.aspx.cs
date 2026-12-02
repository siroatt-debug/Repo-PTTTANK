using AutoPage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Techcon;

namespace RequestSafety
{
    public partial class TestWorkflow : PageAutomation
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            //Workflow.CreateLinkMail("",1,"kanchit@techconsbiz.com", "0959235601", Authorize.getLogin(),"kanchit@techconsbiz.com", "", 7,new string[2]);
        }
    }
}