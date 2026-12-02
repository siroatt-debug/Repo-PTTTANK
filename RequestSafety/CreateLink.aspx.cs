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
    public partial class CreateLink : PageAutomation
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!Page.IsPostBack)
            {
                string[] unit = Authorize.getUnit();
                txt_Unit.Text = unit[1];
                txt_OwnerName.Text = Authorize.getFullName();
                Database db = new Database();
                registerFieldLookup(ddl_TypeOfRequest.ID, db.LoadTable("MST_TypeofRequest"), "TypeName", "TypeID");
            }
        }

        protected void btnCreateSubmit_Click(object sender, EventArgs e)
        {
            //Validate
            if (txt_RequestName.Text == "") { alertfocus("กรุณากรอกชื่อผู้ขอ", txt_RequestName.ID); return; }
            if (ddl_TypeOfRequest.SelectedValue == "0") { alertfocus("ประเภทคำร้อง", ddl_TypeOfRequest.ID); return; }
            if (txt_EMail.Text == "") { alertfocus("กรุณากรอกอีเมล์", txt_EMail.ID); return; }
            if (txt_Phone.Text == "") { alertfocus("กรุณากรอกหมายเลขโทรศัพท์", txt_Phone.ID); return; }
            if (txt_Objective.Text == "") { alertfocus("กรุณากรอกวัตถุประสงค์ในการขออบรม", txt_Objective.ID); return; }
            string[] unit = Authorize.getUnit();
            Workflow.CreateLinkMail(txt_RequestName.Text,1,txt_EMail.Text, txt_Phone.Text, Authorize.getLogin(), Authorize.getEmail(), txt_Objective.Text, Convert.ToInt32(getConfig("ExpireEmail")), unit, Convert.ToInt32(getConfig("MaxRequestPerEmail")));

            alert("ดำเนินการเสร็จสิ้น", "WorkList.aspx");
        }
    }
}