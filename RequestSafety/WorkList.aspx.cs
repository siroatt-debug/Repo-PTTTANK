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
    public partial class WorkList : PageAutomation
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!Page.IsPostBack)
            {
                registerGridView(gvWorklist.ID, Workflow.GetWorkList("My task",Authorize.getLogin()));
                
            }
            
        }

        protected void ddl_Status_SelectedIndexChanged(object sender, EventArgs e)
        {
            setTable(gvWorklist.ID, Workflow.GetWorkList(ddl_Status.SelectedValue, Authorize.getLogin()),true);
        }

        protected void gvWorklist_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if ((e.Row.RowType == DataControlRowType.DataRow))
            {

                //string workflowNo = DataBinder.Eval(e.Row.DataItem, "id").ToString();
                //string navigateURL = ResolveUrl($"Request.aspx?i={workflowNo}");
                //e.Row.Attributes.Add("onClick", string.Format("javascript:window.location=\'{0}\';", navigateURL));
                e.Row.Style.Add("cursor", "pointer");
            }
        }

        protected void gvWorklist_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvWorklist.PageIndex = e.NewPageIndex;
        }
    }
}