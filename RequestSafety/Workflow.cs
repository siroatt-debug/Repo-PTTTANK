using AutoPage;
using RequestSafety.App_Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Techcon;

namespace RequestSafety
{
    public class Workflow : BusinessBase
    {
        public static void CreateLinkMail(string RequestName,int RequestType,string Email,string RequestTel,string CreateUser,string CreateUserEmail,string Objective,int ExpireDay,string[] unit,int MaxRequestNumber)
        {
            Database db = new Database();
            DataTable dt = db.LoadTableEmpty("TRN_Token", false);
            
            DataRow newdr=dt.NewRow();

            Guid g = Guid.NewGuid();
            string GuidString = Convert.ToBase64String(g.ToByteArray());
            GuidString = GuidString.Replace("=", "");
            GuidString = GuidString.Replace("+", "");
            GuidString = GuidString.Replace("/", "");

            newdr["KeyID"] = GuidString;
            newdr["RequestType"] = RequestType;
            newdr["CreateUser"] = CreateUser;
            newdr["CreateDate"] = DateTime.Now;
            newdr["ExpiredDate"] = DateTime.Now.AddDays(ExpireDay);
            newdr["RequestTel"] = RequestTel;
            newdr["MaxRequestPerEmail"] = MaxRequestNumber;
            newdr["Email"] = Email;
            newdr["StatusID"] = "A";
            newdr["Objective"] = Objective;
            newdr["ReuquestName"] = RequestName;
            newdr["UnitCode"] = unit[0];
            newdr["UnitName"] = unit[1];

            dt.Rows.Add(newdr);

            db.Insert(dt, "TRN_Token", "", "ID", "ID");

            DataTable dtmailtemplate = db.DoGetQuery("select * from MST_EmailTemplate where MailCode='SENDLINK'");

            if(db.chktable(dtmailtemplate))
            {
                DataRow dr = dtmailtemplate.Rows[0];

                Dictionary<string, string> dname= new Dictionary<string, string>() { { "[[Email]]", Email }, { "[[CreateUserEmail]]", CreateUserEmail }, { "[[Link]]", $@"<a href=""{page.getConfig("URL")+"tokenlogin.aspx?k="+ GuidString}"" >คลิ๊กเพื่อเปิดใบคำขอ</a>" } };

                string to = page.ReplaceBracket(dr["ToRole"].ToString(),dname);
                string cc = page.ReplaceBracket(dr["CCRole"].ToString(),dname);
                
                string subject = page.ReplaceBracket(dr["Subject"].ToString(), dname);
                string body = page.ReplaceBracket(dr["Body"].ToString(), dname);

                if(page.getConfig("Mode")=="O365")
                    page.sendEmail365(to, cc,"", subject, body);
                else
                    page.sendEmail(to, cc, "", subject, body);

            }
        }
        
        public static bool SubmitWorkflow(string PK,string Action,string Remark,string ActionUser)
        {
            Database db = new Database();

            DataTable dtmain= db.DoGetQuery($"select * from TRN_RequestSafety where id={PK}");
            if (!db.chktable(dtmain))
                return false;

            //Check Next State

            string[] Roles=GetUserRole(PK,ActionUser);

            string Role = "";
            foreach(string li in Roles)
            {
                if (Role != "") Role += ",";

                Role += $"'{li}'";
            }

            string nextrole = "";
            string nextactivity = "";
            string nextstatus = "";
            string emailcode = "";
            if (Role != "")
            {
                DataTable dt = db.DoGetQuery($"select top 1 * from MST_Workflow where ActionName='{Action}' and RoleName in ({Role}) and ActivityName='{dtmain.Rows[0]["CurrentActivity"].ToString()}'");

                if(db.chktable(dt))
                {

                    nextrole = dt.Rows[0]["NextRoleName"].ToString();
                    nextactivity = dt.Rows[0]["NextActivityName"].ToString();
                    emailcode= dt.Rows[0]["MailCode"].ToString();
                    nextstatus= dt.Rows[0]["NextStatus"].ToString();
                }
            }
            else
            {
                return false;
            }

            if(nextstatus=="")
            {
                return false;
            }

            string[] Users=GetUserByRole(PK, nextrole);

            string User = "";
            foreach(string li in Users)
            {
                if (User != "") User += ",";
                User += li;
            }
            //Insert History
            db.DoGetQuery($@"insert into TRN_History(ActivityName,ActionName,ActionUserName,ActionFullName,ActionDate,ActionRoleName,Remark,RequestID)
                VALUES( N'{dtmain.Rows[0]["CurrentActivity"].ToString()}',N'{Action}',N'{ActionUser}',N'{Authorize.getFullName(ActionUser)}',GETDATE(),N'{Roles[0]}',N'{Remark.Replace("'","''")}',{PK} )
                ");

            //Change State
            db.DoGetQuery($"update TRN_RequestSafety set CurrentActivity=N'{nextactivity}',ResponseUser='{User}',Status=N'{nextstatus}' where id={PK}");

            if (emailcode == "") return true;
            //Send Email
            DataTable dtmailtemplate = db.DoGetQuery($"select * from MST_EmailTemplate where MailCode='{emailcode}'");

            if (db.chktable(dtmailtemplate))
            {
                DataRow dr = dtmailtemplate.Rows[0];

                Dictionary<string, string> dname = new Dictionary<string, string>();
                if ((new string[] { "[[ผู้ควบคุมงาน]]", "[[ผู้จัดอบรม]]" }).Contains(dr["ToRole"].ToString()))
                    dname.Add("[[Link]]", $@"<a href=""{page.getConfig("URL") + "Request.aspx?i=" + PK}"" >คลิ๊กเพื่อเปิดใบคำขอ</a>");
                else
                    dname.Add("[[Link]]", $@"<a href=""{page.getConfig("URL") + "tokenlogin.aspx?k=" + dtmain.Rows[0]["KeyID"].ToString() + "&i=" + PK}"" >คลิ๊กเพื่อเปิดใบคำขอ</a>");

                Boolean Ex1 = false, Ex1IsPass = false, Ex2 = false, Ex2IsPass = false;
                int Ex1Score = 0, Ex2Score = 0;

                Ex1 = MyFunction.SaveGetBoolean(dtmain.Rows[0], "Ex1");
                Ex1IsPass = MyFunction.SaveGetBoolean(dtmain.Rows[0], "Ex1IsPass");
                Ex1Score = MyFunction.SaveGetInt32(dtmain.Rows[0], "Ex1Score");

                Ex2 = MyFunction.SaveGetBoolean(dtmain.Rows[0], "Ex2");
                Ex2IsPass = MyFunction.SaveGetBoolean(dtmain.Rows[0], "Ex2IsPass");
                Ex2Score = MyFunction.SaveGetInt32(dtmain.Rows[0], "Ex2Score");

                string scorestr = "";
                if (Ex1)
                {
                    scorestr += " สอบปกติ ได้คะแนน " + Ex1Score.ToString();
                    if (Ex1IsPass) scorestr += " ผ่าน ";
                    else scorestr += " ไม่ผ่าน ";
                    if(Ex2)
                    {
                        scorestr += " สอบซ่อม ได้คะแนน " + Ex2Score.ToString();
                        if (Ex2IsPass) scorestr += " ผ่าน ";
                        else scorestr += " ไม่ผ่าน ";
                    }
                }
                dname.Add("[[Score]]", scorestr);

                string resultstr = "";
                if ((new string[] { "ผ่าน", "ผ่านโดยการซ่อม", "ไม่ผ่าน" }).Contains(nextstatus))
                {
                    resultstr = nextstatus;
                    if (nextstatus != "ไม่ผ่าน") resultstr += $@"  กรุณาคลิ๊กตามลิ๊งค์นี้ <a href=""{page.getConfig("URL") + "tokenlogin.aspx?k=" + dtmain.Rows[0]["KeyID"].ToString() + "&i=" + PK}"" >คลิ๊กเพื่อเปิดใบคำขอ</a> เพื่อเข้าไปพิมพ์ใบรับรอง";
                }
                dname.Add("[[Result]]", resultstr);
                foreach (DataColumn dc in dtmain.Columns)
                {
                    dname.Add($"[[{dc.ColumnName}]]", dtmain.Rows[0][dc.ColumnName].ToString());
                }

                DataTable dtuser = db.DoGetQuery($"select top 1 * from MST_Employee where UserName='{dtmain.Rows[0]["RequestorCode"].ToString()}'");

                if (db.chktable(dtuser))
                {
                    dname.Add("[[ผู้ควบคุมงาน]]", dtuser.Rows[0]["Email"].ToString());
                    //dname.Add("[[ผู้จัดอบรม]]", dtuser.Rows[0]["Email"].ToString());
                }

                DataTable dtuser1 = db.DoGetQuery($@"select mr.Username,ep.Email,ep.Status from MST_MappingRoles mr
                                                        left outer join MST_Employee ep on ep.UserName = mr.Username
                                                        where mr.RoleName = 'ผู้จัดอบรม' and mr.Status='A' and ep.Status = 'A'");
                if(db.chktable(dtuser1))
                {
                    string str = "";
                    foreach(DataRow rowuser1 in dtuser1.Rows)
                    {
                        if (rowuser1["Email"].ToString() != "")
                        {
                            if (str != "") str += ";";
                            str += rowuser1["Email"].ToString();
                        }
                    }
                    dname.Add("[[ผู้จัดอบรม]]", str);
                }

                DataTable dttoken = db.DoGetQuery($"select top 1 * from TRN_Token where KeyID='{dtmain.Rows[0]["KeyID"].ToString()}'");
                if (db.chktable(dttoken))
                {
                    dname.Add("[[ผู้รับเหมา]]", dttoken.Rows[0]["Email"].ToString());
                }
                else
                {
                    if (db.chktable(dtuser))
                    {
                        dname.Add("[[ผู้รับเหมา]]", dtuser.Rows[0]["Email"].ToString());
                    }
                }

                dname.Add("[[ผู้เข้าอบรม]]", dtmain.Rows[0]["TraineeEmail"].ToString());

                string to = page.ReplaceBracket(dr["ToRole"].ToString(), dname);
                string cc = page.ReplaceBracket(dr["CCRole"].ToString(), dname);

                string subject = page.ReplaceBracket(dr["Subject"].ToString(), dname);
                string body = page.ReplaceBracket(dr["Body"].ToString(), dname);

                if (page.getConfig("Mode") == "O365")
                    page.sendEmail365(to, cc, "", subject, body);
                else
                    page.sendEmail(to, cc, "", subject, body);
            }

            return true;
        }
        
        public static string[] GetButton(string PK,string ActionUser)
        {
            List<string> list = new List<string>();
            Database db = new Database();

            DataTable dtmain = db.DoGetQuery($"select * from TRN_RequestSafety where id={PK}");


            string[] Roles = GetUserRole(PK, ActionUser);

            string Role = "";
            foreach (string li in Roles)
            {
                if (Role != "") Role += ",";

                Role += $"'{li}'";
            }

            if (Role != "")
            {
                DataTable dt = db.DoGetQuery($"select top 1 * from MST_Workflow where RoleName in ({Role}) and ActivityName='{dtmain.Rows[0]["CurrentActivity"].ToString()}'");

                if (db.chktable(dt))
                {

                    string button = dt.Rows[0]["ActionName"].ToString();

                    if (!list.Contains(button))
                        list.Add(button);
                    
                }
            }
            
            return list.ToArray();

        }

        public static DataTable GetSupplierWorkList(string KeyID)
        {
            Database db = new Database();

            DataTable dtmain = db.DoGetQuery($"select * from TRN_RequestSafety where status in ('กรอกเอกสาร') and KeyID='{KeyID}'");

            return dtmain;
        }

        public static DataTable GetWorkList(string Mode,string ActiveUser) 
        {
            Database db = new Database();
            DataTable dtmain = null;
            if (Mode== "My task")
                dtmain=db.DoGetQuery($"select * from TRN_RequestSafety where ResponseUser+',' like '%{ActiveUser},%'");
            else if (Mode == "In process")
                dtmain = db.DoGetQuery($"select * from TRN_RequestSafety where Status in ('กรอกเอกสาร','รอดำเนินการ','รอเข้ารับการอบรม','เอกสารไม่สมบูรณ์')");
            else if (Mode == "Completed")
                dtmain = db.DoGetQuery($"select * from TRN_RequestSafety where Status in ('ผ่าน','ไม่ผ่าน','ผ่านโดยการซ่อม')");


            return dtmain;
        }

        public static string[] GetUserByRole(string PK,string Role)
        {
            List<string> list = new List<string>();
            Database db = new Database();

            DataTable dtmain = db.DoGetQuery($"select * from TRN_RequestSafety where id={PK}");

            if (Role== "ผู้รับเหมา")
            {
                if(dtmain.Rows[0]["KeyID"].ToString()!="")
                    list.Add(dtmain.Rows[0]["KeyID"].ToString());
                else
                    list.Add(dtmain.Rows[0]["RequestorCode"].ToString());
            }
            else if (Role == "ผู้ควบคุมงาน")
            {
                list.Add(dtmain.Rows[0]["RequestorCode"].ToString());
            }
            else
            {
                DataTable dtrole = db.DoGetQuery($"select * from MST_MappingRoles where RoleName='{Role}'");

                foreach (DataRow dr in dtrole.Rows)
                    if (!list.Contains(dr["Username"].ToString()))
                        list.Add(dr["Username"].ToString());
            }

            return list.ToArray();
        }

        public static string[] GetUserRole(string PK,string ActionUser)
        {
            List<string> list = new List<string>();
            Database db = new Database();

            DataTable dtmain = db.DoGetQuery($"select * from TRN_RequestSafety where id={PK}");

            if (db.chktable(dtmain))
            {

                if (dtmain.Rows[0]["KeyID"].ToString() == ActionUser)
                {
                    list.Add("ผู้รับเหมา");
                }

                if (dtmain.Rows[0]["RequestorCode"].ToString() == ActionUser)
                {
                    list.Add("ผู้ควบคุมงาน");
                }
                
                DataTable dtrole = db.DoGetQuery($"select top 1 * from MST_MappingRoles where Username='{ActionUser}'");

                foreach (DataRow dr in dtrole.Rows)
                    if (!list.Contains(dr["RoleName"].ToString()))
                        list.Add(dr["RoleName"].ToString());
                
            }
            else
            {
                list.Add("ผู้ควบคุมงาน");
                
            }
            
            return list.ToArray();
        }
    }
}
 