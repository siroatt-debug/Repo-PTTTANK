using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using RequestSafety.App_Code;
using AutoPage;

namespace RequestSafety
{
    public partial class ExQuestionDet : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bindGrid();
            } 
        }

        private void bindGrid()
        {
            GridView1.DataBind();
            if (GridView1.Rows.Count > 0) GridView1.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            SqlDataSource2.SelectParameters["QdID"].DefaultValue = 0.ToString();
            FormView1.ChangeMode(FormViewMode.Insert);
            if (GridView1.EditIndex > -1) GridView1.EditIndex = -1;
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index;
            if (e.CommandName.Equals("Ed")|| e.CommandName.Equals("ExCh"))
            {
                index = Convert.ToInt32(e.CommandArgument);
                Int64 QdID = Convert.ToInt64(GridView1.DataKeys[index].Value.ToString());
                SqlDataSource2.SelectParameters["QdID"].DefaultValue = QdID.ToString();
                FormView1.ChangeMode(FormViewMode.Edit);
                if (GridView1.EditIndex > -1) GridView1.EditIndex = -1;
            }
        }

        protected void FormView1_ItemInserted(object sender, FormViewInsertedEventArgs e)
        {
            bindGrid();
        }

        protected void FormView1_ItemUpdated(object sender, FormViewUpdatedEventArgs e)
        {
            bindGrid();
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Int64 QdID = Convert.ToInt64(SqlDataSource2.SelectParameters["QdID"].DefaultValue);
            using (SqlConnection con = MyFunction.GetDbConnection())
            {
                SqlCommand cmd = new SqlCommand(@"insert into EX_QuestionChoice(QDID,CNo,Choice,Score)
                                                    values(@QDID,0,'',0)", con);
                cmd.Parameters.AddWithValue("@QDID", QdID);
                cmd.ExecuteNonQuery();
                con.Close();
            }
            GridView gv = (GridView)FormView1.FindControl("GridView2");
            if (gv != null)
            {
                gv.DataBind();
                gv.EditIndex = 0;
                HiddenField1.Value = "2";
                BtnEnable(false);
            }
        }

        protected void GridView2_RowEditing(object sender, GridViewEditEventArgs e)
        {
            BtnEnable(false);
        }

        private void BtnEnable(bool v)
        {
            LinkButton lb1 = (LinkButton)FormView1.FindControl("UpdateButton");
            if (lb1 != null)
            {
                lb1.Enabled = v;
            }
            LinkButton lb2 = (LinkButton)FormView1.FindControl("UpdateCancelButton");
            if (lb2 != null)
            {
                lb2.Enabled = v;
            }
            LinkButton lb3 = (LinkButton)FormView1.FindControl("LinkButton2");
            if (lb3 != null)
            {
                lb3.Enabled = v;
            }
        }

        private void BtnEnableMain(bool v)
        {
            LinkButton1.Enabled = v;
        }
        protected void GridView2_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            HiddenField1.Value = "1";
            BtnEnable(true);
        }

        protected void GridView2_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            if(HiddenField1.Value=="2")
            {
                //GridViewRow row = (sender as GridView).Rows[e.RowIndex];
                Int64 cid=Convert.ToInt64((sender as GridView).DataKeys[e.RowIndex].Value);
                using (SqlConnection con = MyFunction.GetDbConnection())
                {
                    SqlCommand cmd = new SqlCommand(@"delete from EX_QuestionChoice where cid=@cid", con);
                    cmd.Parameters.AddWithValue("@cid", cid);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                GridView gv = (GridView)sender;
                if (gv != null)
                {
                    gv.DataBind();
                }
                HiddenField1.Value = "1";
            }
            BtnEnable(true);
        }

        protected void FormView1_DataBound(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)FormView1.FindControl("NoTextBoxIns");
            if (tb != null) tb.Text = getMaxNo().ToString();
        }

        protected Int64 getMaxNo()
        {
            Int64 no = 1;
            if (Request.Params["qhid"] != null)
            {
                string qhid = Request.Params["qhid"].ToString();
                Database db = new Database();
                DataTable dt=db.DoGetQuery(string.Format("select max(no) as no from EX_QuestionDet where qhid={0}",qhid));
                if (dt != null && dt.Rows.Count > 0 && dt.Rows[0][0]!=DBNull.Value)
                {
                    no = Convert.ToInt64(dt.Rows[0][0].ToString())+1;
                }
            }
            return no;
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if(this.GridView1.EditIndex>-1)
            {
                LinkButton lb = (LinkButton)e.Row.FindControl("btExCh");
                if (lb != null) lb.Enabled = false;
            }
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            BtnEnableMain(false);
        }

        protected void GridView1_RowUpdated(object sender, GridViewUpdatedEventArgs e)
        {
            BtnEnableMain(true);
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            BtnEnableMain(true);
        }
    }
}