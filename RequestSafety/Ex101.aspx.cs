using RequestSafety.App_Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Techcon;

namespace RequestSafety
{
    public partial class Ex101 : System.Web.UI.Page
    {
        /*protected override void OnInit(EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.MinValue);
            Response.AppendHeader("pragma", "no-cache");
            base.OnInit(e);
        }*/

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!SessionOk())
            {
                goBack();
            }
            if (!IsPostBack)
            {
                dispSt();
                if((Session["qdno"].ToString() == "0")&&(Session["newqdno"].ToString() == "0"))
                {
                    PgQdNo.Value = Session["qdno"].ToString();
                    long examid = genRandExam();
                    genPage(examid);
                }
            }
        }

        private long genRandExam()
        {
            long examid = SaveHd();
            string qhid = Session["qhid"].ToString();
            string randstr = Session["isrand"].ToString();
            string randchstr = Session["israndch"].ToString();

            Boolean isrand = false, israndch = false;
            if (randstr == "1") isrand = true;
            if (randchstr == "1") israndch = true;
            var xqd = new List<long>();
            var xno = new List<int>();
            var xnorand = new List<int>();

            using (SqlConnection con = MyFunction.GetDbConnection())
            {
                SqlCommand cmd = new SqlCommand("select QDID,QHID,No from EX_QuestionDet "+
                                                "where QHID = @qhid "+
                                                "order by no", con);
                cmd.Parameters.AddWithValue("@qhid", Convert.ToInt64(qhid));
                SqlDataReader rd = cmd.ExecuteReader();
                if(rd.HasRows)
                {
                    while(rd.Read())
                    {
                        xqd.Add(MyFunction.SaveGetInt64(rd, "qdid"));
                        xno.Add(MyFunction.SaveGetInt32(rd, "no"));
                    }
                }
                rd.Close();

                if (isrand)
                {
                    Random rand = new Random();
                    while(xno.Count>0)
                    {
                        int idx = rand.Next(xno.Count);
                        xnorand.Add(xno[idx]);
                        xno.RemoveAt(idx);
                    }
                } else
                {
                    xnorand = xno;
                }

                cmd.Parameters.Clear();
                cmd.CommandText = "delete from EX_Random " +
                                "where examid = @examid ";
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@examid", examid);
                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();
                cmd.CommandText = "delete from EX_RandomChoice " +
                                "where examid = @examid ";
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@examid", examid);
                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                cmd.CommandText = "insert into EX_Random(ExamID,QDID,NO) " +
                                  "values(@ExamID, @QDID, @NO)";
                cmd.CommandType = CommandType.Text;

                for (int i = 0; i < xqd.Count; i++)
                { 
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@ExamID",examid);
                    cmd.Parameters.AddWithValue("@QDID",xqd[i]);
                    cmd.Parameters.AddWithValue("@NO",xnorand[i]);
                    cmd.ExecuteNonQuery();
                    genRandChoice(examid, xqd[i], israndch);
                }

                con.Close();
            }
            return examid;
        }

        private void genRandChoice(long examid, long qdid, bool israndch)
        {
            var xcid = new List<long>();
            var xcno = new List<int>();
            var xnorand = new List<int>();

            using (SqlConnection con = MyFunction.GetDbConnection())
            {
                SqlCommand cmd = new SqlCommand(@"select CID,CNo,Choice,Score 
                                                    from EX_QuestionChoice 
                                                    where QDID = @qdid order by CNo", con);
                cmd.Parameters.AddWithValue("@qdid", Convert.ToInt64(qdid));
                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.HasRows)
                {
                    while (rd.Read())
                    {
                        xcid.Add(MyFunction.SaveGetInt64(rd, "cid"));
                        xcno.Add(MyFunction.SaveGetInt32(rd, "cno"));
                    }
                }
                rd.Close();

                if (israndch)
                {
                    Random rand = new Random();
                    while (xcno.Count > 0)
                    {
                        int idx = rand.Next(xcno.Count);
                        xnorand.Add(xcno[idx]);
                        xcno.RemoveAt(idx);
                    }
                }
                else
                {
                    xnorand = xcno;
                }

                cmd.Parameters.Clear();

                cmd.CommandText = "insert into EX_RandomChoice(ExamID,CID,CNO,QDID) " +
                                  "values(@ExamID, @CID, @CNO, @QDID)";
                cmd.CommandType = CommandType.Text;

                for (int i = 0; i < xcid.Count; i++)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@ExamID", examid);
                    cmd.Parameters.AddWithValue("@CID", xcid[i]);
                    cmd.Parameters.AddWithValue("@CNO", xnorand[i]);
                    cmd.Parameters.AddWithValue("@QDID", qdid);

                    cmd.ExecuteNonQuery();
                }

                con.Close();
            }
        }

        private void goBack()
        {
            string parm = "";
            if (Session["saveQry"] != null)
            {
                parm = "?" + Session["saveQry"].ToString();
            }

            Response.Redirect("~/Request.aspx" + parm);
        }

        private void genPage(long examid)
        {
            using (SqlConnection con = MyFunction.GetDbConnection())
            {
                string qhid = Session["qhid"].ToString();
                string qdno = Session["qdno"].ToString();

                //SqlCommand cmd = new SqlCommand("select QDID,QHID,No,Question from EX_QuestionDet where QHID = @QHID and No>@NO order by no", con);
                SqlCommand cmd = new SqlCommand("select rd.QDID,qd.QHID,rd.NO,qd.Question from EX_Random rd "+
                                                "left outer join EX_QuestionDet qd on qd.QDID = rd.QDID "+
                                                "where rd.ExamID = @examid and rd.no > @no "+
                                                "order by rd.NO", con);

                cmd.Parameters.AddWithValue("@examid", examid);
                cmd.Parameters.AddWithValue("@no", Convert.ToInt64(qdno));
                SqlDataReader rd = cmd.ExecuteReader();
                Int64 lqd = -1;
                int lno = -1;

                if (rd.HasRows)
                {
                    if (rd.Read())
                    {
                        
                        lqd = MyFunction.SaveGetInt64(rd, "QDID");
                        lno = MyFunction.SaveGetInt32(rd, "No");
                        lb1.Text = lno.ToString() + ".  " + MyFunction.SaveGetString(rd, "Question");
                        hd1.Value = lqd.ToString();
                        ReadChoice(1, examid, lqd);
                    }
                    else
                    {
                        hd1.Value = "";
                        Panel1.Visible = false;
                        lqd = -1;
                        lno = -1;
                    }


                    if (rd.Read())
                    {
                        lqd = MyFunction.SaveGetInt64(rd, "QDID");
                        lno = MyFunction.SaveGetInt32(rd, "No");
                        lb2.Text = lno.ToString() + ".  " + MyFunction.SaveGetString(rd, "Question");
                        hd2.Value = lqd.ToString();
                        ReadChoice(2, examid, lqd);
                    }
                    else
                    {
                        hd2.Value = "";
                        Panel2.Visible = false;
                        lqd = -1;
                        lno = -1;
                    }


                    if (rd.Read())
                    {
                        lqd = MyFunction.SaveGetInt64(rd, "QDID");
                        lno = MyFunction.SaveGetInt32(rd, "No");
                        lb3.Text = lno.ToString() + ".  " + MyFunction.SaveGetString(rd, "Question");
                        hd3.Value = lqd.ToString();
                        ReadChoice(3, examid, lqd);
                    }
                    else
                    {
                        hd3.Value = "";
                        Panel3.Visible = false;
                        lqd = -1;
                        lno = -1;
                    }

                    if (!rd.Read())
                    {
                        lqd = -1;
                        lno = -1;
                    }

                    Session["newqdno"] = lno.ToString();

                }
                else
                {

                }

                rd.Close();
                con.Close();
            }
        }

        private void ReadChoice(int qno, long examid, long qdid)
        {
            switch (qno)
            {
                case 1: rl1.Items.Clear(); break;
                case 2: rl2.Items.Clear(); break;
                case 3: rl3.Items.Clear(); break;
            }
            using (SqlConnection con = MyFunction.GetDbConnection())
            {
                //SqlCommand cmd = new SqlCommand("select CID,CNo,Choice,Score from EX_QuestionChoice where QDID = @QDID order by CNo", con);
                SqlCommand cmd = new SqlCommand(@"select rc.CID,rc.CNO,qc.Choice,qc.Score from EX_RandomChoice rc 
                                                    left outer join EX_QuestionChoice qc on qc.CID = rc.CID 
                                                    where rc.ExamID = @examid and rc.QDID = @qdid 
                                                    order by rc.CNO", con);
                cmd.Parameters.AddWithValue("@examid", examid);
                cmd.Parameters.AddWithValue("@qdid", qdid);
                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.HasRows)
                {
                    while (rd.Read())
                    {
                        string txt = "", val = "";
                        //txt = MyFunction.SaveGetInt32(rd, "CNo").ToString()+".  ";
                        txt = MyFunction.SaveGetString(rd, "Choice");

                        val = MyFunction.SaveGetInt64(rd, "CID").ToString();
                        switch (qno)
                        {
                            case 1: rl1.Items.Add(new ListItem(txt, val)); break;
                            case 2: rl2.Items.Add(new ListItem(txt, val)); break;
                            case 3: rl3.Items.Add(new ListItem(txt, val)); break;
                        }
                    }
                }
                rd.Close();
                con.Close();
            }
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

        private bool SessionOk()
        {
            if (Session["rid"] == null || Session["qhid"] == null || Session["boa"] == null) return false;
            else return true;
        }
    
        protected void btnnext_Click(object sender, EventArgs e)
        {
            Boolean okGo = true;
            string testStr = "";

            if ((Panel1.Visible) && (rl1.SelectedIndex == -1))
            {
                testStr += "ans1:null ";
                okGo = false;
            }
            else
            {
                testStr += "ans1:" + rl1.SelectedValue;
            }

            if ((Panel2.Visible) && (rl2.SelectedIndex == -1))
            {
                testStr += "ans2:null ";
                okGo = false;
            }
            else
            {
                testStr += "ans2:" + rl2.SelectedValue;
            }
            if ((Panel3.Visible) && (rl3.SelectedIndex == -1))
            {
                testStr += "ans3:null ";
                okGo = false;
            }
            else
            {
                testStr += "ans3:" + rl3.SelectedValue;
            }

            //Label1.Text = testStr;
            if (!okGo) Label1.Text = "เลือกคำตอบไม่ครบทุกข้อ";
            else Label1.Text = "";

            if (okGo)
            {
                long examid = SaveHd();
                string tst1 = Session["qdno"].ToString();
                string tst2 = PgQdNo.Value.ToString();
                if (Session["qdno"].ToString() == PgQdNo.Value.ToString())
                {
                    SaveAllDet(examid);
                    Session["qdno"] = Session["newqdno"];
                    PgQdNo.Value = Session["qdno"].ToString();
                    if (Session["qdno"].ToString() == "-1")
                    {
                        SaveScore(examid);
                        goBack();
                    }
                    else
                    {
                        genPage(examid);
                    }
                } else
                {
                    genPage(examid);
                }
            }
        }

        public void alert(string message)
        {
            alert(message, "");
        }
        public void alert(string message, string redirect_url, bool newtab = false)
        {
            ScriptManager sm = ScriptManager.GetCurrent(this);
            if (sm != null)
            {
                String source = string.Format(@"$().ready(function(){{alert('{0}');}});", message);

                if (!string.IsNullOrEmpty(redirect_url)) source = string.Format(@"alert('{0}');window.location.href='{1}'; ", message, redirect_url);


                ScriptManager.RegisterStartupScript(this, GetType(), "Alert",
                            source, true);
            }
            else
            {
                ClientScriptManager cs = Page.ClientScript;

                // Check to see if the startup script is already registered.
                if (!cs.IsStartupScriptRegistered(this.GetType(), "Alert"))
                {
                    String source = string.Format(@"$().ready(function(){{alert('{0}');}});", message);

                    if (!string.IsNullOrEmpty(redirect_url))
                        if (message != "" && !newtab)
                            source = string.Format(@"alert('{0}');window.location.href='{1}'; ", message, redirect_url);
                        else if (message != "" && newtab)
                            source = string.Format(@"alert('{0}');window.open('{1}'); ", message, redirect_url);
                        else if (message == "" && newtab)
                            source = string.Format(@"window.open('{1}'); ", message, redirect_url);
                        else
                            source = string.Format(@"window.location.href='{1}'; ", message, redirect_url);

                    cs.RegisterStartupScript(this.GetType(), "Alert", source, true);

                }
            }

        }

        private void SaveScore(long examid)
        {
            Int64 rid = Convert.ToInt64(Session["rid"]);
            Int64 qhid = Convert.ToInt64(Session["qhid"]);
            Int32 boa = Convert.ToInt32(Session["boa"]);
            string sqlstr;
            int score = calScore(examid);
            int passSc = GetPassSc(qhid);
            Boolean isPass = score >= passSc;

            if (boa == 1) sqlstr = "update TRN_RequestSafety set ex1 = 1, ex1score=@score, ex1ispass=@ispass, ex1dt=getdate() where id=@id";
            else sqlstr = "update TRN_RequestSafety set ex2 = 1, ex2score=@score, ex2ispass=@ispass, ex2dt=getdate() where id=@id";

            using (SqlConnection con = MyFunction.GetDbConnection())
            {
                SqlCommand cmd = new SqlCommand(sqlstr, con);
                cmd.Parameters.AddWithValue("@score", score);
                cmd.Parameters.AddWithValue("@ispass", isPass);
                cmd.Parameters.AddWithValue("@id", rid);
                cmd.ExecuteNonQuery();
                con.Close();
            }
            if(boa==1) Session["dispEx1"] = "1";
            else Session["dispEx2"] = "1";
        }

        private int GetPassSc(long qhid)
        {
            int retval = 0;
            using (SqlConnection con = MyFunction.GetDbConnection())
            {
                SqlCommand cmd = new SqlCommand("select PassSC from EX_QuestionHd "+
                                                "where QHID = @qhid", con);
                cmd.Parameters.AddWithValue("@qhid", qhid);
                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.HasRows)
                {
                    rd.Read();
                    retval = MyFunction.SaveGetInt32(rd, "PassSC");
                }
                rd.Close();
                con.Close();
            }
            return retval;
        }

        private int calScore(long examid)
        {
            int retval = 0;
            using (SqlConnection con = MyFunction.GetDbConnection())
            {
                SqlCommand cmd = new SqlCommand("select ec.examid,sum(qc.Score) as score from EX_ExamChoice ec "+
                                                "left outer join EX_QuestionChoice qc on qc.CID = ec.CID "+
                                                "where ec.examid = @examid "+
                                                "group by ec.ExamID", con);
                cmd.Parameters.AddWithValue("@examid", examid);
                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.HasRows)
                {
                    rd.Read();
                    retval = MyFunction.SaveGetInt32(rd, "score");
                }
                rd.Close();
                con.Close();
            }
            return retval;
        }

        private void SaveAllDet(Int64 examid)
        {
            Int64 qdid;
            Int64 cid;
            if (Panel1.Visible)
            {
                qdid = Convert.ToInt64(hd1.Value);
                cid = Convert.ToInt64(rl1.SelectedValue);
                SaveADet(examid, qdid, cid);
            }
            if (Panel2.Visible)
            {
                qdid = Convert.ToInt64(hd2.Value);
                cid = Convert.ToInt64(rl2.SelectedValue);
                SaveADet(examid, qdid, cid);
            }
            if (Panel3.Visible)
            {
                qdid = Convert.ToInt64(hd3.Value);
                cid = Convert.ToInt64(rl3.SelectedValue);
                SaveADet(examid, qdid, cid);
            }
        }

        private void SaveADet(long examid, long qdid, long cid)
        {
            Int64 examchoiceid = -1;

            SqlConnection con = MyFunction.GetDbConnection();
            SqlCommand cmd = new SqlCommand("select ExamChoiceID from EX_ExamChoice where examid = @examid and qdid = @qdid", con);
            cmd.Parameters.AddWithValue("@examid", examid);
            cmd.Parameters.AddWithValue("@qdid", qdid);

            SqlDataReader rd = cmd.ExecuteReader();
            if (rd.HasRows)
            {
                rd.Read();
                examchoiceid = rd.GetInt64(0);
            }
            rd.Close();

            if (examchoiceid == -1)
            {
                SqlCommand cmd2 = new SqlCommand("insert into EX_ExamChoice(examid,qdid,cid,score) values(@examid, @QDID, @CID, null)", con);
                cmd2.Parameters.AddWithValue("@examid", examid);
                cmd2.Parameters.AddWithValue("@QDID", qdid);
                cmd2.Parameters.AddWithValue("@CID", cid);
                cmd2.ExecuteNonQuery();
            }
            else
            {
                SqlCommand cmd3 = new SqlCommand("update EX_ExamChoice set CID = @CID, Score=null where ExamChoiceID = @ExamChoiceID", con);
                cmd3.Parameters.AddWithValue("@CID", cid);
                cmd3.Parameters.AddWithValue("@ExamChoiceID", examchoiceid);
                cmd3.ExecuteNonQuery();
            }
            con.Close();
        }

        private Int64 SaveHd()
        {
            Int64 rid = Convert.ToInt64(Session["rid"]);
            Int32 boa = Convert.ToInt32(Session["boa"]);
            Int64 qhid = Convert.ToInt64(Session["qhid"]);
            Int64 examid = -1;
            SqlConnection con = MyFunction.GetDbConnection();
            SqlCommand cmd = new SqlCommand("select examid from EX_Exam where RID=@rid and BOA=@boa and QHID=@qhid", con);
            cmd.Parameters.AddWithValue("@rid", rid);
            cmd.Parameters.AddWithValue("@boa", boa);
            cmd.Parameters.AddWithValue("@qhid", qhid);

            SqlDataReader rd = cmd.ExecuteReader();
            if (rd.HasRows)
            {
                rd.Read();
                examid = rd.GetInt64(0);
            }
            rd.Close();

            if (examid == -1)
            {
                SqlCommand cmd2 = new SqlCommand("procInsertEX_Exam", con);
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.Parameters.AddWithValue("@RID", rid);
                cmd2.Parameters.AddWithValue("@BOA", boa);
                cmd2.Parameters.AddWithValue("@QHID", qhid);
                examid = Convert.ToInt64(cmd2.ExecuteScalar());
            }
            con.Close();
            return examid;
        }
    }
}