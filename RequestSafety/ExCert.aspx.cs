using RequestSafety.App_Code;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RequestSafety
{
    public partial class ExCert : System.Web.UI.Page
    {
        public string stfName;

        protected void Page_Load(object sender, EventArgs e)
        {
            stfName = "เชษ ปฐวี";
            if (!IsPostBack)
            {
                dispSt();
            }
        }

        

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            string parm = "";
            if (Session["saveQry"] != null)
            {
                parm = "?" + Session["saveQry"].ToString();
            }

            Response.Redirect("~/Request.aspx" + parm);
        }

        private void dispSt()
        {
            string name = "";
            int rid = -1;
            if (Session["rid"] != null) rid = Convert.ToInt32(Session["rid"]);
            if (rid != -1)
            {
                using (SqlConnection con = MyFunction.GetDbConnection())
                {
                    SqlCommand cmd = new SqlCommand("select TraineeName from TRN_RequestSafety " +
                                                    "where id = @id", con);
                    cmd.Parameters.AddWithValue("@id", rid);
                    SqlDataReader rd = cmd.ExecuteReader();
                    if (rd.HasRows)
                    {
                        rd.Read();
                        name = MyFunction.SaveGetString(rd, "TraineeName");
                    }
                    con.Close();
                }
            }
            lbMsg.Text = "ผู้ทำแบบทดสอบ : " + name;
        }

    }
}