using AutoPage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RequestSafety
{
    public partial class Search : PageAutomation
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!Page.IsPostBack)
            {
                Database db = new Database();

                registerGridView(gvWorklist.ID,db.LoadTableEmpty("TRN_RequestSafety", false, "ExVdo,Ex1,Ex2,Ex1IsPass,Ex2IsPass"));
            }
            
        }

        protected void gvWorklist_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string status = DataBinder.Eval(e.Row.DataItem, "Status").ToString();
                DateTime expiredate = DateTime.Today;

                if(DataBinder.Eval(e.Row.DataItem, "ExpireDate")!=DBNull.Value)
                {
                    expiredate=(DateTime)DataBinder.Eval(e.Row.DataItem, "ExpireDate");
                }
                

                if (status=="ไม่ผ่าน")
                {
                    e.Row.BackColor = System.Drawing.Color.Red;
                }
                if(expiredate.CompareTo(DateTime.Today)<0)
                {
                    e.Row.BackColor = System.Drawing.Color.Red;
                }
            }
        }

        protected void gvWorklist_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvWorklist.PageIndex = e.NewPageIndex;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Database db = new Database();

            string filter = "";
            if (ddl_filter.SelectedValue == "")
                filter = string.Format(" where TraineeName like '%{0}%' or CompanyName like '%{0}%' or TraineeDocument like '%{0}%'  or Status like '%{0}%'", txt_Keyword.Text);
            else
            {
                filter = string.Format(" where {1} like '%{0}%' ", txt_Keyword.Text, ddl_filter.SelectedValue);
            }

            DataTable dt = db.DoGetQuery($"select * from TRN_RequestSafety {filter} order by AssignDate desc,CreateDate desc");

            setTable(gvWorklist.ID, dt, true);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            Redirect("ExportFile.aspx?mode=search");
        }
    }
}