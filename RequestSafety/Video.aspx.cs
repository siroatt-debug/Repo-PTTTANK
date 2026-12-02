using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using RequestSafety.App_Code;

namespace RequestSafety
{
    public partial class Video : System.Web.UI.Page
    {
        protected string vdoSrc = "";
        protected string vdoW = "";
        protected string vdoH = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            //Session["qhid"] = 101;
            readVdoData();
            if (!IsPostBack)
            {
                dispSt();
                //LinkButton1.Enabled = false;
                //LinkButton1.CssClass = "btn btn-secondary";
            }
        }

        private void readVdoData()
        {
            long qhid = Convert.ToInt64(Session["qhid"]);
            using(SqlConnection con=MyFunction.GetDbConnection())
            {
                SqlCommand cmd = new SqlCommand(@"select VdoPath,VdoW,VdoH from EX_QuestionHd 
                                                  where QHID = @qhid", con);
                cmd.Parameters.AddWithValue("@qhid", qhid);
                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.HasRows)
                {
                    rd.Read();
                    vdoSrc = MyFunction.SaveGetString(rd, "VdoPath");
                    vdoW = MyFunction.SaveGetInt32(rd, "VdoW").ToString();
                    vdoH = MyFunction.SaveGetInt32(rd, "VdoH").ToString();
                }
                con.Close();
            }
        }

        private string getVdoSrc()
        {
            return "";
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
                    SqlCommand cmd = new SqlCommand("select TraineeName from TRN_RequestSafety "+
                                                    "where id = @id", con);
                    cmd.Parameters.AddWithValue("@id", rid);
                    SqlDataReader rd = cmd.ExecuteReader();
                    if(rd.HasRows)
                    {
                        rd.Read();
                        name = MyFunction.SaveGetString(rd, "TraineeName");
                    }
                    con.Close();
                }
            }
            lbMsg.Text = "ผู้ทำแบบทดสอบ : "+name;
        }

        private void SaveVdoOk()
        {
            Int64 rid = Convert.ToInt64(Session["rid"]);
            string sqlstr = "update TRN_RequestSafety set exvdo = 1 where id=@id";

            using (SqlConnection con = MyFunction.GetDbConnection())
            {
                SqlCommand cmd = new SqlCommand(sqlstr, con);
                cmd.Parameters.AddWithValue("@id", rid);
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            SaveVdoOk();
            string parm = "";
            if (Session["saveQry"] != null)
            {
                parm = "?" + Session["saveQry"].ToString();
            }

            Response.Redirect("~/Request.aspx" + parm);
        }
    }
}