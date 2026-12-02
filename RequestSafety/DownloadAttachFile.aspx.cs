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
    public partial class DownloadAttachFile : PageAutomation
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string id = Request.QueryString["attach_id"];
            if (!string.IsNullOrEmpty(id) && Convert.ToInt32(id) > 0)
            {
                Database db = new Database();
                DataTable dt = db.DoGetQuery(string.Format("SELECT * FROM TRN_Attach WHERE AttachID={0}", id));
                if (db.chktable(dt))
                {
                    DataRow dr = dt.Rows[0];
                    ReturnFile2(dr, "FileData", "FileName");
                }

            }
            else if (!string.IsNullOrEmpty(id))
            {
                DataTable dresult = getTable("request", "TRN_Attach");

                if (dresult != null)
                {

                    DataRow[] dts = dresult.Select("AttachID=" + id);
                    if (dts != null && dts.Length > 0)
                    {
                        DataRow dr = dts[0];
                        ReturnFile2(dr, "FileData", "FileName");

                    }
                }

            }
        }
    }
}