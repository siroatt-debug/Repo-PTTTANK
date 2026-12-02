using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using RequestSafety.App_Code;

namespace RequestSafety
{
    public partial class ExQuestionHd : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bindGrid();
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index;
            if (e.CommandName.Equals("ExDet"))
            {
                index = Convert.ToInt32(e.CommandArgument);
                Int64 QhID = Convert.ToInt64(GridView1.DataKeys[index].Value.ToString());
                Response.Redirect("ExQuestionDet.aspx?qhid=" + QhID.ToString());
            }
            if (e.CommandName.Equals("ExVdo"))
            {
                index = Convert.ToInt32(e.CommandArgument);
                Int64 QhID = Convert.ToInt64(GridView1.DataKeys[index].Value.ToString());
                SqlDataSource2.SelectParameters["QhID"].DefaultValue = QhID.ToString();
                FormView1.ChangeMode(FormViewMode.Edit);
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            SqlDataSource2.SelectParameters["QhID"].DefaultValue = 0.ToString();
            FormView1.ChangeMode(FormViewMode.Insert);
        }

        protected void FormView1_ItemInserted(object sender, FormViewInsertedEventArgs e)
        {
            bindGrid();
        }

        private void bindGrid()
        {
            GridView1.DataBind();
            if (GridView1.Rows.Count > 0) GridView1.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        protected void FormView1_ItemUpdated(object sender, FormViewUpdatedEventArgs e)
        {
            bindGrid();
        }

        protected void FormView1_ItemCommand(object sender, FormViewCommandEventArgs e)
        {

            if (e.CommandName.Equals("vdoUpdate"))
            {
                string vdopath = "";
                int vdow = 0, vdoh = 0;

                if(!hasfile(out vdopath))
                {
                    dispErr("กรุณา upload vdo!");
                    return;
                }
                if (!wok(out vdow) || !hok(out vdoh))
                {
                    dispErr("กรุณากรอกความกว้างและความสูงของ vdo เป็นเลขจำนวนเต็ม");
                    return;
                }
                long qhid = Convert.ToInt64(FormView1.DataKey["QHID"].ToString());
                using (SqlConnection con = MyFunction.GetDbConnection())
                {
                    SqlCommand cmd = new SqlCommand(@"update EX_QuestionHd 
                                                            set VdoPath = @vdopath, VdoW = @vdow, VdoH = @vdoh  
                                                            where QHID = @qhid", con);
                    cmd.Parameters.AddWithValue("@vdopath", vdopath);
                    cmd.Parameters.AddWithValue("@vdow", vdow);
                    cmd.Parameters.AddWithValue("@vdoh", vdoh);
                    cmd.Parameters.AddWithValue("@qhid", qhid);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                FormView1.DataBind();
                //FormView1.ChangeMode(FormViewMode.ReadOnly);
            }
        }

        private void dispErr(string str)
        {
            Label lberr = (Label)FormView1.FindControl("lbErr");
            if (lberr != null) lberr.Text = str;
        }

        private Boolean hok(out int vdoh)
        {
            Boolean res = false;
            vdoh = 0;
            TextBox tbvdoh = (TextBox)FormView1.FindControl("tbVdoH");
            if (tbvdoh != null)
            {
                res = Int32.TryParse(tbvdoh.Text, out vdoh);
            }
            return res;
        }

        private Boolean wok(out int vdow)
        {
            Boolean res = false;
            vdow = 0;
            TextBox tbvdow = (TextBox)FormView1.FindControl("tbVdoW");
            if(tbvdow!=null)
            {
                res = Int32.TryParse(tbvdow.Text, out vdow);
            }
            return res;
        }

        private Boolean hasfile(out string vdopath)
        {
            vdopath = "";
            Boolean res = false;
            FileUpload fvdo = (FileUpload)FormView1.FindControl("FileUpload1");
            if (fvdo != null)
            {
                if (fvdo.HasFile)
                {
                    long qhid = Convert.ToInt64(FormView1.DataKey["QHID"].ToString());
                    fvdo.SaveAs(Server.MapPath("~/vdo/") + qhid.ToString() + Path.GetFileName(fvdo.FileName));
                    vdopath = "vdo/" + qhid.ToString() + Path.GetFileName(fvdo.FileName);
                    res = true;
                }
                else
                {
                    Label labVdo = (Label)FormView1.FindControl("labVdo");
                    if(labVdo!=null)
                    {
                        if (labVdo.Text != "")
                        {
                            vdopath = labVdo.Text;
                            res = true;
                        }
                    }
                }
            }
            return res;
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if(e.Row.RowType == DataControlRowType.DataRow)
            {
                Image img = (Image)e.Row.FindControl("Image1");
                ImageButton ib = (ImageButton)e.Row.FindControl("ImageButton4");
                if(ib!=null)
                {
                    if (img.ImageUrl == "~/Content/images/yes.png")
                    {
                        ib.Enabled = false;
                    }
                }
            }
        }
    }
}