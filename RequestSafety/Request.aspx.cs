using AutoPage;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Techcon;
using System.Data.SqlClient;
using RequestSafety.App_Code;
using System.Net;

namespace RequestSafety
{
    public partial class Request : PageAutomation
    {
        public string ExName = "";
        public string ExDate = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!Page.IsPostBack)
            {
                setupPage();
                serializePage();
            }

        }

        public void serializePage()
        {
            registerField(txt_RequestNo.ID, "DocNo");
            registerField(txt_OwnerName.ID, "RequestorUserName");
            registerField(ddl_TypeOfRequest.ID, "RequestType", "RequestTypeName");
            registerField(txt_CreateDate.ID, "RequestDate");
            registerField(txt_RequestName.ID, "TraineeName");
            registerField(txt_Phone.ID, "TraineeTel");
            registerField(txt_Objective.ID, "TraineeObjective");
            registerField(txt_EMail.ID, "TraineeEmail");

            registerField(txt_DocumentNo.ID, "TraineeDocument");
            registerField(ddl_Period.ID, "Period", "PeriodName");
            registerField(rbl_Sex.ID,  "Sex");
            registerField(rbl_Marital.ID, "MaritalStatus");
            registerField(txt_BirthDate.ID, "BirthDate");
            registerField(txt_Origin.ID, "Origin");
            registerField(txt_Nationality.ID, "Nationality");
            registerField(txt_Religion.ID, "Religion");
            registerField(txt_CompanyName.ID, "CompanyName");
            registerField(txt_PositionName.ID, "PositonName");
            registerField(txt_RefName.ID, "RefName");
            registerField(txt_CompanyTel.ID, "CompanyTel");
            registerField(txt_Unit.ID, "UnitName");
            registerField(txtTrainingDate.ID, "AssignDate");
            registerField(txtExpireDate.ID, "ExpireDate");


            Database db = new Database();
            registerFieldLookup(ddl_Period.ID, db.LoadTable("MST_Period"), "PeriodName", "PeriodID");
            registerFieldLookup(ddl_TypeOfRequest.ID, db.LoadTable("MST_TypeofRequest"), "TypeName", "TypeID");

            registerGridView(gvTrnHistory.ID, "TRN_History");
            registerGridView(gv_AttachFile.ID, "TRN_Attach");

            registerFieldRule(ddl_TypeOfRequest.ID, "require", "กรุณากรอก ประเภทคำร้อง");
            registerFieldRule(txt_RequestName.ID, "require", "กรุณากรอก ชื่อผู้ขอเข้ารับอบรม");
            registerFieldRule(txt_EMail.ID, "require", "กรุณากรอก อีเมล์");
            registerFieldRule(txt_Phone.ID, "require", "กรุณากรอก หมายเลขโทรศัพท์");
            registerFieldRule(txt_Objective.ID, "require", "กรุณากรอก วัตถุประสงค์ในการขออบรม");
            registerFieldRule(ddl_Period.ID, "require", "กรุณากรอก ระยะเวลาทำงาน");
            registerFieldRule(rbl_Sex.ID, "require", "กรุณากรอก เพศ");
            registerFieldRule(rbl_Marital.ID, "require", "กรุณากรอก สถานะภาพ");
            registerFieldRule(txt_BirthDate.ID, "require", "กรุณากรอก วัน/เดือน/ปีเกิด");
            registerFieldRule(txt_Origin.ID, "require", "กรุณากรอก เชื้อชาติ");
            registerFieldRule(txt_Nationality.ID, "require", "กรุณากรอก สัญชาติ");
            registerFieldRule(txt_Religion.ID, "require", "กรุณากรอก ศาสนา");
            registerFieldRule(txt_DocumentNo.ID, "require", "กรุณากรอก หมายเลขประจำตัวประชาชน/พาสปอร์ต");
            registerFieldRule(txt_CompanyName.ID, "require", "กรุณากรอก ชื่อบริษัท");
            registerFieldRule(txt_PositionName.ID, "require", "กรุณากรอก ตำแหน่ง");
            registerFieldRule(txt_RefName.ID, "require", "กรุณากรอก ชื่อบุคคลที่สามารถติดต่อได้ ");
            registerFieldRule(txt_CompanyTel.ID, "require", "กรุณากรอก เบอร์โทรศัพท์บริษัท");
         
        }

        public void setupPage(string id="")
        {
            string param=Request.QueryString["m"] != null ? Request.QueryString["m"] : "";
            string mode = "";

            if (id == "")
                id = Request.QueryString["i"] != null ? Request.QueryString["i"] : "";
            //else if (id == "0")
            //    id = "";
            
            
            Database db = new Database();

            if(Authorize.getFullName() == "ผู้รับเหมา") //New ผู้รับเหมา
            {
                pnlSave.Visible = true;
                DataTable list = db.DoGetQuery($"select * from TRN_RequestSafety where  Status in (N'กรอกเอกสาร',N'เอกสารไม่สมบูรณ์') and KeyID=N'{Authorize.getLogin()}'");

                setTable("ListOwner", list, true);

                if (db.chktable(list))
                {
                    string setdefault = "0";
                    if (id == "0")
                    {
                        id = "";
                    }
                    else if (id == "")
                    {
                        id = list.Rows[0]["id"].ToString();
                        setValue("selectlast", id);
                    }
                    else
                    {
                        setdefault = id;
                    }
   
                    if (getValue("selectlast") != null)
                        setdefault = getValue("selectlast").ToString();
                    registerFieldLookup(ddl_Save.ID, "ListOwner", "DocNo", "id", setdefault);
                   
                }
            }


            if (Authorize.getFullName() == "ผู้รับเหมา"&&id=="") //New ผู้รับเหมา
            {
                DataTable dttoken=db.DoGetQuery($"select * from TRN_Token where KeyID='{Authorize.getLogin()}'");
                
                mode = "กรอกเอกสาร";
                
                if(db.chktable(dttoken))
                {
                    DataRow dr = dttoken.Rows[0];

                    registerData(db.LoadTableEmpty("TRN_RequestSafety", true, "ExVdo,Ex1,Ex2,Ex1IsPass,Ex2IsPass"),true);
                    DataRow drmain = getRow();

                    DataTable dtrunning=db.DoGetQuery("sp_getruning");

                    drmain.Table.Columns["id"].ReadOnly = false ;
                    drmain["id"] = -1;
                    drmain["DocNo"] = dtrunning.Rows[0][0];
                    drmain["RequestorCode"] = dr["CreateUser"];
                    drmain["RequestorUserName"] = Authorize.getFullName(dr["CreateUser"].ToString());
                    drmain["TraineeTel"]= dr["RequestTel"];
                    drmain["TraineeObjective"] = dr["Objective"];
                    drmain["TraineeEmail"] = dr["RequestTel"];
                    drmain["RequestType"] = dr["RequestType"];
                    drmain["Status"] = "กรอกเอกสาร";
                    drmain["CurrentActivity"] = "กรอกเอกสาร";
                    drmain["KeyID"] = Authorize.getLogin();
                    drmain["CreateDate"] = DateTime.Now;
                    drmain["RequestDate"] = DateTime.Today;
                    drmain["UnitCode"] = dr["UnitCode"];
                    drmain["UnitName"] = dr["UnitName"];
                    drmain.AcceptChanges();
                    
                }

            }
            else if (Authorize.getFullName() == "ผู้รับเหมา" && id != "") //แก้ไข ผู้รับเหมา
            {
                DataTable dt = db.DoGetQuery($"select * from TRN_RequestSafety where id={id}");

                if (db.chktable(dt))
                {
                    DataRow dr = dt.Rows[0];

                    if ((new string[] { "กรอกเอกสาร", "เอกสารไม่สมบูรณ์" }).Contains(dr["Status"].ToString()))
                    {
                        mode = "กรอกเอกสาร";
                        registerData(dt, true);
                        //setTable("TRN_Attach", db.DoGetQuery($"select * from TRN_Attach where RequestSafetyID={id}"), true);
                    }
                    else if ((new string[] { "อบรมOnline" }).Contains(dr["Status"].ToString()))
                    {
                        mode = "อบรม Online";
                        registerData(dt, true);
                    }
                    else if ((new string[] { "ผ่าน", "ผ่านโดยการซ่อม" }).Contains(dr["Status"].ToString()))
                    {
                        mode = "พิมพ์ใบรับรอง";
                        registerData(dt, true);
                    }
                    else
                        Redirect("NoAuthorize.aspx", false);

                }
                else
                {
                    Redirect("lostsession.aspx", false);
                }

            }
            else if (Authorize.getFullName() != "ผู้รับเหมา" &&id!="") //แก้ไข 
            {
                DataTable dt = db.DoGetQuery($"select * from TRN_RequestSafety where id={id}");



                if (db.chktable(dt))
                {
                    registerData(dt,true);

                    setTable("TRN_Attach", db.DoGetQuery($"select * from TRN_Attach where RequestSafetyID={id} and FileType=N'อื่นๆ' "),true);

                    DataRow dr = getRow();
                    mode = dr["CurrentActivity"].ToString();
                }
                else
                {
                    Redirect("lostsession.aspx", false);
                }

            }
            else
            {
                mode = "กรอกเอกสาร";

                registerData(db.LoadTableEmpty("TRN_RequestSafety",true, "ExVdo,Ex1,Ex2,Ex1IsPass,Ex2IsPass"),true);
                DataRow drmain = getRow();

                DataTable dtrunning = db.DoGetQuery("sp_getruning");
                drmain.Table.Columns["id"].ReadOnly = false;
                drmain["id"] = -1;
                drmain["DocNo"] = dtrunning.Rows[0][0];
                drmain["RequestorCode"] = Authorize.getLogin();
                drmain["RequestorUserName"] = Authorize.getFullName(Authorize.getLogin());
                drmain["Status"] = "กรอกเอกสาร";
                drmain["CurrentActivity"] = "กรอกเอกสาร";
                drmain["CreateDate"] = DateTime.Now;
                drmain["RequestDate"] = DateTime.Today;
                string[] unit = Authorize.getUnit();
                drmain["UnitCode"] = unit[0];
                drmain["UnitName"] = unit[1];
                drmain["ResponseUser"] = Authorize.getLogin();
                drmain.AcceptChanges();

            }

            DataRow drmain2 = getRow();
            setValue("RequestID", drmain2["id"].ToString());


            setState(mode);
            if (mode == "กรอกเอกสาร")
            {
                pnlCreateNew.Visible = false;
                pnlApprove1.Visible = false;
                pnlApprove2.Visible = false;
                pnlApprove3.Visible = false;
                lblActivityName.Text = "สถานะ : กรอกข้อมูล";
                pnlTraining.Visible = false;

                if (!Authorize.checkRole(Workflow.GetUserRole(drmain2["id"].ToString(), Authorize.getLogin()), new string[] { "ผู้ควบคุมงาน", "ผู้รับเหมา" }))
                {
                    pnlSubmit.Visible = false;
                    pnlApprove1.Visible = false;
                    pnlApprove2.Visible = false;
                    pnlApprove3.Visible = false;
                    pnlCreate.Enabled = false;
                    pnlAddition.Enabled = false;
                    //pnlAttach.Enabled = false;
                    //pnlTraining.Enabled = false;
                    FileUpload1.Enabled = false;
                    FileUpload2.Enabled = false;
                    FileUpload3.Enabled = false;
                    FileUpload4.Enabled = false;
                    txtTrainingDate.Enabled = false;
                    txtExpireDate.Enabled = false;
                    setState("ReadOnly");
                }

                pnlTrainOnline.Visible = false;
            }
            else if (mode == "ตรวจสอบเอกสาร")
            {
                pnlCreateNew.Visible = false;
                pnlSubmit.Visible = false;
                pnlApprove2.Visible = false;
                pnlApprove3.Visible = false;
                lblActivityName.Text = "สถานะ : ตรวจสอบเอกสาร";
                pnlTraining.Visible = false;

                if (!Authorize.checkRole(Workflow.GetUserRole(drmain2["id"].ToString(), Authorize.getLogin()), new string[] { "ผู้ควบคุมงาน" }))
                {
                    pnlSubmit.Visible = false;
                    pnlApprove1.Visible = false;
                    pnlApprove2.Visible = false;
                    pnlApprove3.Visible = false;
                    pnlCreate.Enabled = false;
                    pnlAddition.Enabled = false;
                    FileUpload1.Enabled = false;
                    FileUpload2.Enabled = false;
                    FileUpload3.Enabled = false;
                    FileUpload4.Enabled = false;
                    txtTrainingDate.Enabled = false;
                    txtExpireDate.Enabled = false;
                    setState("ReadOnly");
                    //pnlAttach.Enabled = false;
                    //pnlTraining.Enabled = false;
                }

                pnlTrainOnline.Visible = false;
            }
            else if (mode == "อบรม")
            {
                pnlCreateNew.Visible = false;
                pnlSubmit.Visible = false;
                pnlApprove1.Visible = false;
                pnlApprove2.Visible = false;
                lblActivityName.Text = "สถานะ : อบรม";
                DataRow drmain = getRow();
                drmain["AssignDate"] = DateTime.Today;
                drmain.AcceptChanges();

                if(!Authorize.checkRole(Workflow.GetUserRole(drmain2["id"].ToString(), Authorize.getLogin()),new string[] { "ผู้จัดอบรม" }))
                {
                    pnlSubmit.Visible = false;
                    pnlApprove1.Visible = false;
                    pnlApprove2.Visible = false;
                    pnlApprove3.Visible = false;
                    pnlCreate.Enabled = false;
                    pnlAddition.Enabled = false;
                    FileUpload1.Enabled = false;
                    FileUpload2.Enabled = false;
                    FileUpload3.Enabled = false;
                    FileUpload4.Enabled = false;
                    txtTrainingDate.Enabled = false;
                    txtExpireDate.Enabled = false;
                    setState("ReadOnly");

                    //pnlAttach.Enabled = false;
                    //pnlTraining.Enabled = false;
                }

                pnlTrainOnline.Visible = true;
                genTrainOnline(mode);
            }else if (mode == "อบรม Online")
            {
                pnlSave.Visible = false;
                lblActivityName.Text = "สถานะ : อบรม Online";
                pnlCreateNew.Visible = false;
                pnlSubmit.Visible = false;
                pnlApprove1.Visible = false;
                pnlApprove2.Visible = false;
                
                DataRow drmain = getRow();
                //drmain["AssignDate"] = DateTime.Today;
                //drmain.AcceptChanges();

                    pnlSubmit.Visible = false;
                    pnlApprove1.Visible = false;
                    pnlApprove2.Visible = false;
                    pnlApprove3.Visible = false;
                    pnlAddition.Visible = false;
                pnlAttach.Visible = false;
                pnlTraining.Visible = false;
                    txtTrainingDate.Enabled = false;
                    txtExpireDate.Enabled = false;
                pnlRemark.Visible = false;
                    setState("ReadOnly");

                pnlTrainOnline.Visible = true;
                genTrainOnline(mode);
            }
            else if (mode == "พิมพ์ใบรับรอง")
            {
                pnlSave.Visible = false;
                lblActivityName.Text = "สถานะ : พิมพ์ใบรับรอง";
                pnlCreateNew.Visible = false;
                pnlSubmit.Visible = false;
                pnlApprove1.Visible = false;
                pnlApprove2.Visible = false;

                DataRow drmain = getRow();
                //drmain["AssignDate"] = DateTime.Today;
                //drmain.AcceptChanges();

                pnlSubmit.Visible = false;
                pnlApprove1.Visible = false;
                pnlApprove2.Visible = false;
                pnlApprove3.Visible = false;
                pnlAddition.Visible = false;
                pnlAttach.Visible = false;
                pnlTraining.Visible = false;
                txtTrainingDate.Enabled = false;
                txtExpireDate.Enabled = false;
                pnlRemark.Visible = false;
                setState("ReadOnly");

                pnlTrainOnline.Visible = true;
                genTrainOnline(mode);
            }
            else
            {
                lblActivityName.Text = "สถานะ : เสร็จสิ้น";
                pnlCreateNew.Visible = false;
                pnlAddition.Visible = false;
                pnlSubmit.Visible = false;
                pnlApprove1.Visible = false;
                pnlApprove2.Visible = false;
                pnlApprove3.Visible = false;
                Label17.Visible = true;
                txtExpireDate.Visible = true;
                pnlCreate.Enabled = false;
                pnlAddition.Enabled = false;
                FileUpload1.Enabled = false;
                FileUpload2.Enabled = false;
                FileUpload3.Enabled = false;
                FileUpload4.Enabled = false;
                txtTrainingDate.Enabled = false;
                txtExpireDate.Enabled = false;
                setState("ReadOnly");

                //pnlAttach.Enabled = false;
                //pnlTraining.Enabled = false;

                pnlTrainOnline.Visible = false;
            }

            setTable("TRN_History", db.DoGetQuery($"select * from TRN_History where RequestID={getValue("RequestID")}"), true);
            setTable("TRN_Attach", db.DoGetQuery($"select * from TRN_Attach where FileType=N'อื่นๆ' and  RequestSafetyID={getValue("RequestID")}"), true);
            setTable("TRN_Attach2", db.DoGetQuery($"select * from TRN_Attach where FileType!=N'อื่นๆ' and  RequestSafetyID={getValue("RequestID")}"), true);


            DataTable dtattach = db.DoGetQuery($"select * from TRN_Attach where FileType!=N'อื่นๆ' and  RequestSafetyID={getValue("RequestID")}");
            foreach (DataRow dr in dtattach.Rows)
            {
                if (dr["FileType"].ToString() == "สำเนาบัตรประชาชน")
                {
                    txtFileUpload1.Text = dr["FileName"].ToString();
                    txtFileUpload1.NavigateUrl = $"~/DownloadAttachFile.aspx?attach_id={dr["AttachID"].ToString()}";
                }
                if (dr["FileType"].ToString() == "สำเนาบัตรรับรองสิทธิ์ประกันสังคม")
                {
                    txtFileUpload2.Text = dr["FileName"].ToString();
                    txtFileUpload2.NavigateUrl = $"~/DownloadAttachFile.aspx?attach_id={dr["AttachID"].ToString()}";
                }
                if (dr["FileType"].ToString() == "ใบรับรองแพทย์")
                {
                    txtFileUpload3.Text = dr["FileName"].ToString();
                    txtFileUpload3.NavigateUrl = $"~/DownloadAttachFile.aspx?attach_id={dr["AttachID"].ToString()}";
                }
                if (dr["FileType"].ToString() == "เอกสารรับรองการผ่านการอบรมความปลอดภัยทั่วไป")
                {
                    txtFileUpload4.Text = dr["FileName"].ToString();
                    txtFileUpload4.NavigateUrl = $"~/DownloadAttachFile.aspx?attach_id={dr["AttachID"].ToString()}";
                }
            }
        }

        private void genTrainOnline(string mode)
        {
            Boolean ExVdo = false, Ex1 = false, Ex1IsPass = false, Ex2 = false, Ex2IsPass = false;
            int Ex1Score = 0, Ex2Score = 0;
            DateTime dt1 = DateTime.MinValue, dt2 = DateTime.MinValue;
            long id = Convert.ToInt64(Request.QueryString["i"]);
            using(SqlConnection con = MyFunction.GetDbConnection())
            {
                SqlCommand cmd = new SqlCommand("select TraineeName,ExVdo,Ex1,Ex1Score,Ex1IsPass,Ex2,Ex2Score,Ex2IsPass,Ex1Dt,Ex2Dt,AssignDate,ExpireDate from TRN_RequestSafety " +
                                                "where id = @id", con);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.HasRows)
                {
                    rd.Read();
                    ExName = MyFunction.SaveGetString(rd, "TraineeName");
                    ExVdo = MyFunction.SaveGetBoolean(rd, "ExVdo");
                    Ex1 = MyFunction.SaveGetBoolean(rd, "Ex1");
                    Ex1Score = MyFunction.SaveGetInt32(rd, "Ex1Score");
                    Ex1IsPass = MyFunction.SaveGetBoolean(rd, "Ex1IsPass");
                    Ex2 = MyFunction.SaveGetBoolean(rd, "Ex2");
                    Ex2Score = MyFunction.SaveGetInt32(rd, "Ex2Score");
                    Ex2IsPass = MyFunction.SaveGetBoolean(rd, "Ex2IsPass");
                    dt1 = MyFunction.SaveGetDateTime(rd, "AssignDate");
                    dt2 = MyFunction.SaveGetDateTime(rd, "ExpireDate");
                }
                rd.Close();
                con.Close();
            }

            if (ExVdo)
            {
                LbVdo.Text = "ดูวีดีโอแล้ว";
                //btnVdo.Visible = false;
            }
            string resEx1 = "", resEx2 = "";
            if (Ex1)
            {
                LabEx1.Text = string.Format("ได้คะแนน : {0}       ผลการสอบ : {1}", Ex1Score, (Ex1IsPass ? "ผ่าน" : "<span class=\"text-red\">ไม่ผ่าน</span>"));
                resEx1 = string.Format("ได้คะแนน : {0}       ผลการสอบ : {1}", Ex1Score, (Ex1IsPass ? "ผ่าน" : "ไม่ผ่าน"));
            }
            if (Ex2)
            {
                LabEx2.Text = string.Format("ได้คะแนน : {0}       ผลการสอบ : {1}", Ex2Score, (Ex2IsPass ? "ผ่าน" : "<span class=\"text-red\">ไม่ผ่าน</span>"));
                resEx2 = string.Format("ได้คะแนน : {0}       ผลการสอบ : {1}", Ex2Score, (Ex2IsPass ? "ผ่าน" : "ไม่ผ่าน"));
            }

            btnEx1.Enabled = false;
            btnEx2.Enabled = false;         
            btnCerPrn.Enabled = false;
            btnCerPrn.OnClientClick = null;

            if (Ex1IsPass || Ex2IsPass)
            {
                if (mode == "พิมพ์ใบรับรอง")
                {
                    btnCerPrn.Enabled = true;
                    btnCerPrn.OnClientClick = "downloadPDF()";
                    ExDate = MyFunction.thaiDate(dt1);
                }
            }
            else if (Ex1 && !Ex1IsPass && !Ex2)
            {
                btnEx2.Enabled = true;
            }
            else if (ExVdo && !Ex1)
            {
                btnEx1.Enabled = true;
            }

            if (mode== "อบรม Online")
            {
                string alstr = "";
                if (Session["dispEx1"] != null)
                {
                    Session["dispEx1"] = null;
                    alstr = resEx1;
                }
                if (Session["dispEx2"] != null)
                {
                    Session["dispEx2"] = null;
                    alstr = resEx2;
                }
                if (Ex1IsPass || Ex2)
                {
                    bool check = Workflow.SubmitWorkflow(id.ToString(), "ทำข้อสอบ", "", Authorize.getLogin());

                    if (!check)
                    {
                        alert("ไม่สามารถดำเนินการได้");
                        return;
                    }

                    alert("ดำเนินการเสร็จสิ้น "+alstr);
                } else
                {
                    if (alstr != "") alert(alstr);
                }
                

            }
            if (btnEx1.Enabled) btnEx1.CssClass = "btn btn-primary";
            else btnEx1.CssClass = "btn btn-secondary";
            if (btnEx2.Enabled) btnEx2.CssClass = "btn btn-primary";
            else btnEx2.CssClass = "btn btn-secondary";
            if (btnCerPrn.Enabled) btnCerPrn.CssClass = "btn btn-primary";
            else btnCerPrn.CssClass = "btn btn-secondary";

        }

        public void Save()
        {
            SaveAttachFile();
            Database db = new Database();

            DataRow dr = getRow();

            if (((int)dr["id"]) > -1)
                db.Update(dr, "TRN_RequestSafety", "", "id", "id");
            else
                db.Insert(getData(), "TRN_RequestSafety", "", "id", "id");

            DataTable dtu = getTable("TRN_Attach");
            DataTable dtu2 = getTable("TRN_Attach2");

            foreach (DataRow dru in dtu.Rows)
            {
                dru["RequestSafetyID"] = getRow()["id"];
                dru.AcceptChanges();
            }

            foreach (DataRow dru in dtu2.Rows)
            {
                dru["RequestSafetyID"] = getRow()["id"];
                dru.AcceptChanges();
            }
            //db.DoGetQuery($"delete from TRN_Attach where RequestSafetyID={dr["id"].ToString()}");
            db.InsertAndUpdate(dtu, "TRN_Attach", "", "AttachID", "AttachID");
            db.InsertAndUpdate(dtu2, "TRN_Attach", "", "AttachID", "AttachID");

            string list = "";
            foreach(DataRow drx in dtu.Rows)
            {
                if (list != "") list += ",";
                list += $"'{drx["AttachID"].ToString()}'";
            }

            if (list != "") list = $"and AttachID not in ({list})";
            db.DoGetQuery($"delete from TRN_Attach where FileType=N'อื่นๆ' and RequestSafetyID={dr["id"].ToString()} {list}");

            list = "";
            foreach (DataRow drx in dtu2.Rows)
            {
                if (list != "") list += ",";
                list += $"'{drx["AttachID"].ToString()}'";
            }

            if (list != "") list = $"and AttachID not in ({list})";
            db.DoGetQuery($"delete from TRN_Attach where FileType!=N'อื่นๆ' and RequestSafetyID={dr["id"].ToString()} {list}");

            
        }

        public void SaveAttachFile()
        {
            Database db = new Database();
            DataRow dr = getRow();
            if (FileUpload1.HasFile)
            {
                DataTable dtx = getTable("TRN_Attach2");
                dtx.Columns["AttachID"].ReadOnly = false;
                DataRow drx = dtx.NewRow();
                drx["AttachID"] = randomID() * -1;
                drx["RequestSafetyID"] = getRow()["id"];
                drx["FileType"] = "สำเนาบัตรประชาชน";
                //drx["Description"] = txtDescription.Text;
                //fud_AttachFile.SaveAs("c:\\" + fud_AttachFile.FileName);
                string filename = Path.GetFileName(FileUpload1.PostedFile.FileName);

                drx["FileName"] = filename;
                string contentType = FileUpload1.PostedFile.ContentType;
                using (Stream fs = FileUpload1.PostedFile.InputStream)
                {
                    using (BinaryReader br = new BinaryReader(fs))
                    {
                        byte[] bytes = br.ReadBytes((Int32)fs.Length);
                        drx["FileData"] = setFile(bytes);
                    }
                }
                DataRow[] dts = dtx.Select($"FileType='{drx["FileType"].ToString()}'");
                if(dts.Length>0)
                {
                    dts[0].Delete();
                    dtx.AcceptChanges();
                }               
                dtx.Rows.Add(drx);
                //db.DoGetQuery($"delete from TRN_Attach where RequestSafetyID={dr["id"].ToString()} and FileType='{drx["FileType"].ToString()}'");
                //db.Insert(dtx, "TRN_Attach", "", "AttachID", "AttachID");

                txtFileUpload1.Text = filename;
                txtFileUpload1.NavigateUrl = $"~/DownloadAttachFile.aspx?attach_id={drx["AttachID"].ToString()}&tsid={getSessionID()}";
            }

            if (FileUpload2.HasFile)
            {
                DataTable dtx = getTable("TRN_Attach2");
                dtx.Columns["AttachID"].ReadOnly = false;
                DataRow drx = dtx.NewRow();
                drx["AttachID"] = randomID() * -1;
                drx["RequestSafetyID"] = getRow()["id"];
                drx["FileType"] = "สำเนาบัตรรับรองสิทธิ์ประกันสังคม";
                //drx["Description"] = txtDescription.Text;
                //fud_AttachFile.SaveAs("c:\\" + fud_AttachFile.FileName);
                string filename = Path.GetFileName(FileUpload2.PostedFile.FileName);
                drx["FileName"] = filename;
                txtFileUpload2.Text = filename;
                string contentType = FileUpload2.PostedFile.ContentType;
                using (Stream fs = FileUpload2.PostedFile.InputStream)
                {
                    using (BinaryReader br = new BinaryReader(fs))
                    {
                        byte[] bytes = br.ReadBytes((Int32)fs.Length);
                        drx["FileData"] = setFile(bytes);
                    }
                }
                DataRow[] dts = dtx.Select($"FileType='{drx["FileType"].ToString()}'");
                if (dts.Length > 0)
                {
                    dts[0].Delete();
                    dtx.AcceptChanges();
                }
                dtx.Rows.Add(drx);
                //db.DoGetQuery($"delete from TRN_Attach where RequestSafetyID={dr["id"].ToString()} and FileType='{drx["FileType"].ToString()}'");
                //db.Insert(dtx, "TRN_Attach", "", "AttachID", "AttachID");

                txtFileUpload2.Text = filename;
                txtFileUpload2.NavigateUrl = $"~/DownloadAttachFile.aspx?attach_id={drx["AttachID"].ToString()}&tsid={getSessionID()}";
            }

            if (FileUpload3.HasFile)
            {
                DataTable dtx = getTable("TRN_Attach2");
                dtx.Columns["AttachID"].ReadOnly = false;
                DataRow drx = dtx.NewRow();
                drx["AttachID"] = randomID() * -1;
                drx["RequestSafetyID"] = getRow()["id"];
                drx["FileType"] = "ใบรับรองแพทย์";
                //drx["Description"] = txtDescription.Text;
                //fud_AttachFile.SaveAs("c:\\" + fud_AttachFile.FileName);
                string filename = Path.GetFileName(FileUpload3.PostedFile.FileName);
                drx["FileName"] = filename;
                txtFileUpload3.Text = filename;
                string contentType = FileUpload3.PostedFile.ContentType;
                using (Stream fs = FileUpload3.PostedFile.InputStream)
                {
                    using (BinaryReader br = new BinaryReader(fs))
                    {
                        byte[] bytes = br.ReadBytes((Int32)fs.Length);
                        drx["FileData"] = setFile(bytes);
                    }
                }
                DataRow[] dts = dtx.Select($"FileType='{drx["FileType"].ToString()}'");
                if (dts.Length > 0)
                {
                    dts[0].Delete();
                    dtx.AcceptChanges();
                }
                dtx.Rows.Add(drx);
                //db.DoGetQuery($"delete from TRN_Attach where RequestSafetyID={dr["id"].ToString()} and FileType='{drx["FileType"].ToString()}'");
                //db.Insert(dtx, "TRN_Attach", "", "AttachID", "AttachID");

                txtFileUpload3.Text = filename;
                txtFileUpload3.NavigateUrl = $"~/DownloadAttachFile.aspx?attach_id={drx["AttachID"].ToString()}&tsid={getSessionID()}";
            }

            if (FileUpload4.HasFile)
            {
                DataTable dtx = getTable("TRN_Attach2");
                dtx.Columns["AttachID"].ReadOnly = false;
                DataRow drx = dtx.NewRow();
                drx["AttachID"] = randomID() * -1;
                drx["RequestSafetyID"] = getRow()["id"];
                drx["FileType"] = "เอกสารรับรองการผ่านการอบรมความปลอดภัยทั่วไป";
                //drx["Description"] = txtDescription.Text;
                //fud_AttachFile.SaveAs("c:\\" + fud_AttachFile.FileName);
                string filename = Path.GetFileName(FileUpload4.PostedFile.FileName);
                drx["FileName"] = filename;
                txtFileUpload4.Text = filename;
                string contentType = FileUpload4.PostedFile.ContentType;
                using (Stream fs = FileUpload4.PostedFile.InputStream)
                {
                    using (BinaryReader br = new BinaryReader(fs))
                    {
                        byte[] bytes = br.ReadBytes((Int32)fs.Length);
                        drx["FileData"] = setFile(bytes);
                    }
                }
                DataRow[] dts = dtx.Select($"FileType='{drx["FileType"].ToString()}'");
                if (dts.Length > 0)
                {
                    dts[0].Delete();
                    dtx.AcceptChanges();
                }
                dtx.Rows.Add(drx);
                //db.DoGetQuery($"delete from TRN_Attach where RequestSafetyID={dr["id"].ToString()} and FileType='{drx["FileType"].ToString()}'");
                //db.Insert(dtx, "TRN_Attach", "", "AttachID", "AttachID");

                txtFileUpload4.Text = filename;
                txtFileUpload4.NavigateUrl = $"~/DownloadAttachFile.aspx?attach_id={drx["AttachID"].ToString()}&tsid={getSessionID()}";
            }
        }

        protected void btnCreateSubmit_Click(object sender, EventArgs e)
        {
            
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Save();
            string controlname = "";
            string output = validate(out controlname);

            if (output != "")
            {
                alertfocus(output, controlname);
                return;
            }

            if(getTable("TRN_Attach2").Rows.Count<4)
            {
                alert("กรุณา ใส่เอกสารแนบให้ครบถ้วน");
                return;
            }

            DataRow dr = getRow();
            bool check=Workflow.SubmitWorkflow(dr["id"].ToString(), "ส่ง", txt_StateRemark.Text, Authorize.getLogin());

            if(!check)
            {
                alert("ไม่สามารถดำเนินการได้");
                return;
            }

            if (Authorize.getFullName() == "ผู้รับเหมา")
                alert("ดำเนินการเสร็จสิ้น", "Request.aspx");
            else
                alert("ดำเนินการเสร็จสิ้น", "WorkList.aspx");
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            DataRow dr = getRow();
            bool check=Workflow.SubmitWorkflow(dr["id"].ToString(), "อนุมัติ", txt_StateRemark.Text, Authorize.getLogin());

            if (!check)
            {
                alert("ไม่สามารถดำเนินการได้");
                return;
            }

            alert("ดำเนินการเสร็จสิ้น", "WorkList.aspx");
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {
            if(txt_StateRemark.Text=="")
            {
                alertfocus("กรุณากรอก หมายเหตุ",txt_StateRemark.ID);
                return;

            }

            DataRow dr = getRow();
            bool check=Workflow.SubmitWorkflow(dr["id"].ToString(), "ไม่อนุมัติ", txt_StateRemark.Text, Authorize.getLogin());

            if (!check)
            {
                alert("ไม่สามารถดำเนินการได้");
                return;
            }
            alert("ดำเนินการเสร็จสิ้น", "WorkList.aspx");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Redirect("WorkList.aspx");
        }

        protected void btnApprove2_Click(object sender, EventArgs e)
        {
            Redirect("Request.aspx?m=Train");
        }

        protected void btnReject2_Click(object sender, EventArgs e)
        {
            Redirect("Request.aspx?m=Submit");
        }

        protected void gv_AttachFile_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "delete_attach_file")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string id = gv_AttachFile.DataKeys[index].Value.ToString();
                DataRow[] drs = getTable("TRN_Attach").Select("AttachID=" + id);
                if (drs.Length > 0)
                {
                    drs[0].Delete();
                }
                getTable("TRN_Attach").AcceptChanges();

                if (getTable("TRN_Attach").Rows.Count == 0)
                {
                    DataRow drx = getTable("TRN_Attach").NewRow();
                    getTable("TRN_Attach").Columns["AttachID"].ReadOnly = false;
                    drx["AttachID"] = randomID() * -1;
                    getTable("TRN_Attach").Rows.Add(drx);
                }

            }
            else if (e.CommandName == "edit_attach_file")
            {

                int index = Convert.ToInt32(e.CommandArgument);
                string id = gv_AttachFile.DataKeys[index].Value.ToString();
                setValue("Attach_ID", id);
                DataRow[] drs = getTable("TRN_Attach").Select("AttachID=" + id);
                if (drs.Length > 0)
                {
                    DataRow dr = drs[0];
                    ShowPopup("popup_AttachFile");

                    string script = string.Format(@"
                                        $('#{0}').val('{1}');
                            ", searchID(this.Page, "txtDescription").ClientID
                             , dr["Description"]
                             );

                    addScript("popup_AttachFile1", script, true);
                }
            }
            else if (e.CommandName == "addnew")
            {
                setValue("Attach_ID", 0);
                string script = string.Format(@"
                                        $('#{0}').val('{1}');
                            ", searchID(this.Page, "txtDescription").ClientID
                                 , ""
                                 );
                addScript("popup_AttachFile1", script, true);
                ShowPopup("popup_AttachFile");
            }
           
        }

        protected void gv_AttachFile_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {

        }

        protected void btn_AttachFile_OK_Click(object sender, EventArgs e)
        {

            ClosePopup("popup_AttachFile");

            DataTable dt = getTable("TRN_Attach");

            //clear blank
            if (dt.Rows.Count == 1)
            {
                if (dt.Rows[0]["RequestSafetyID"] == DBNull.Value)
                {
                    dt.Rows[0].Delete();
                    dt.AcceptChanges();
                }
            }
            if (getValue("Attach_ID").ToString() == "0")
            {
                dt.Columns["AttachID"].ReadOnly = false;
                DataRow dr = dt.NewRow();
                dr["AttachID"] = randomID() * -1;
                dr["RequestSafetyID"] = getRow()["id"];
                dr["FileType"] = "อื่นๆ";
                dr["Description"]=txtDescription.Text;
                if (fud_AttachFile.HasFile)
                {
                    string filename = Path.GetFileName(fud_AttachFile.PostedFile.FileName);
                    dr["FileName"] = filename;
                    string contentType = fud_AttachFile.PostedFile.ContentType;
                    using (Stream fs = fud_AttachFile.PostedFile.InputStream)
                    {
                        using (BinaryReader br = new BinaryReader(fs))
                        {
                            byte[] bytes = br.ReadBytes((Int32)fs.Length);
                            dr["FileData"] = setFile(bytes);
                        }
                    }
                }

                dt.Rows.Add(dr);
            }
            else
            {
                DataRow[] drs = dt.Select("AttachID=" + getValue("Attach_ID").ToString());

                DataRow dr = drs[0];
                dr["FileType"] = "อื่นๆ";
                dr["Description"] = txtDescription.Text;

                if (fud_AttachFile.HasFile)
                {
                    //fud_AttachFile.SaveAs("c:\\" + fud_AttachFile.FileName);
                    string filename = Path.GetFileName(fud_AttachFile.PostedFile.FileName);
                    dr["FileName"] = filename;
                    string contentType = fud_AttachFile.PostedFile.ContentType;
                    using (Stream fs = fud_AttachFile.PostedFile.InputStream)
                    {
                        using (BinaryReader br = new BinaryReader(fs))
                        {
                            byte[] bytes = br.ReadBytes((Int32)fs.Length);
                            dr["FileData"] = setFile(bytes);
                        }
                    }
                }

            }

            SaveAttachFile();
        }

        protected void btn_AttachFile_Cancel_Click(object sender, EventArgs e)
        {
            ClosePopup("popup_AttachFile");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Save();

            DataRow drmain = getRow();
            Database db = new Database();

            string Action = "บันทึก";
            string[] Roles = Workflow.GetUserRole(drmain["id"].ToString(), Authorize.getLogin());
            string ActionUser = Authorize.getLogin();

            db.DoGetQuery($@"insert into TRN_History(ActivityName,ActionName,ActionUserName,ActionFullName,ActionDate,ActionRoleName,Remark,RequestID)
                VALUES( N'{drmain["CurrentActivity"].ToString()}',N'{Action}',N'{ActionUser}',N'{Authorize.getFullName(ActionUser)}',GETDATE(),N'{Roles[0]}',N'{txt_StateRemark.Text.Replace("'", "''")}',{drmain["id"].ToString()} )
                ");

            alert("ดำเนินการเสร็จสิ้น");
            DataRow dr = getRow();
            setValue("selectlast", dr["id"].ToString());
            setupPage(dr["id"].ToString());
        }

        protected void btnPass_Click(object sender, EventArgs e)
        {
            DataRow dr = getRow();
            //dr["AssignDate"] = DateTime.Today;
            DateTime assignDate = (DateTime)dr["AssignDate"];
            Database db = new Database();

            DataTable dt = db.DoGetQuery($"select * from MST_Period where PeriodID={dr["Period"].ToString()}");

            if(db.chktable(dt))
            {
                if(dt.Rows[0]["AssignDay"]!=DBNull.Value)
                    dr["ExpireDate"] = assignDate.AddDays((int)dt.Rows[0]["AssignDay"]);
                if (dt.Rows[0]["AssginMonth"] != DBNull.Value)
                    dr["ExpireDate"] = assignDate.AddMonths((int)dt.Rows[0]["AssginMonth"]);
                if (dt.Rows[0]["AssignYear"] != DBNull.Value)
                    dr["ExpireDate"] = assignDate.AddYears((int)dt.Rows[0]["AssignYear"]);
            }
            else
            {
                dr["ExpireDate"] = assignDate.AddYears(1);
            }

            dr.AcceptChanges();
            Save();


            bool check =Workflow.SubmitWorkflow(dr["id"].ToString(), "ผ่าน", txt_StateRemark.Text, Authorize.getLogin());

            if (!check)
            {
                alert("ไม่สามารถดำเนินการได้");
                return;
            }
            alert("ดำเนินการเสร็จสิ้น", "WorkList.aspx");
        }

        protected void btnPasswithCon_Click(object sender, EventArgs e)
        {
            DataRow dr = getRow();
            //dr["AssignDate"] = DateTime.Today;
            DateTime assignDate = (DateTime)dr["AssignDate"];
            Database db = new Database();

            DataTable dt = db.DoGetQuery($"select * from MST_Period where PeriodID={dr["Period"].ToString()}");

            if (db.chktable(dt))
            {
                if (dt.Rows[0]["AssignDay"] != DBNull.Value)
                    dr["ExpireDate"] = assignDate.AddDays((int)dt.Rows[0]["AssignDay"]);
                if (dt.Rows[0]["AssginMonth"] != DBNull.Value)
                    dr["ExpireDate"] = assignDate.AddMonths((int)dt.Rows[0]["AssginMonth"]);
                if (dt.Rows[0]["AssignYear"] != DBNull.Value)
                    dr["ExpireDate"] = assignDate.AddYears((int)dt.Rows[0]["AssignYear"]);
            }
            else
            {
                dr["ExpireDate"] = assignDate.AddYears(1);
            }

            dr.AcceptChanges();
            Save();

            bool check=Workflow.SubmitWorkflow(dr["id"].ToString(), "ผ่านโดยการซ่อม", txt_StateRemark.Text, Authorize.getLogin());

            if (!check)
            {
                alert("ไม่สามารถดำเนินการได้");
                return;
            }
            alert("ดำเนินการเสร็จสิ้น", "WorkList.aspx");
        }

        protected void btnNotPass_Click(object sender, EventArgs e)
        {
            DataRow dr = getRow();
            bool check=Workflow.SubmitWorkflow(dr["id"].ToString(), "ไม่ผ่าน", txt_StateRemark.Text, Authorize.getLogin());
            if (!check)
            {
                alert("ไม่สามารถดำเนินการได้");
                return;
            }

            alert("ดำเนินการเสร็จสิ้น", "WorkList.aspx");
        }

        protected void ddl_Save_SelectedIndexChanged(object sender, EventArgs e)
        {
            setValue("selectlast", ddl_Save.SelectedValue);
            setupPage(ddl_Save.SelectedValue);
           
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            setValue("selectlast", "0");
            setupPage("0");
            
        }

        protected void gv_AttachFile_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (getState() == "ReadOnly")
                {
                    var cl = (ImageButton)e.Row.FindControl("lnkNew");

                    cl.Visible = false;

                    
                }


            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if(getState()=="ReadOnly")
                {
                    var cl = (LinkButton)e.Row.FindControl("lnkDelete");

                    cl.Visible = false;

                    cl = (LinkButton)e.Row.FindControl("lnkEdit");

                    cl.Visible = false;
                }

                
            }
        }

        

        private void saveQrystr()
        {
            string allk = "";
            foreach (String key in Request.QueryString.AllKeys)
            {
                if (allk != "") allk += "&";
                allk += key + "=" + Request.QueryString[key];
            }
            Session["saveQry"] = allk;
        }

        

        private void ExConfToSession()
        {
            using(SqlConnection con = MyFunction.GetDbConnection())
            {
                SqlCommand cmd = new SqlCommand("select * from Ex_Config", con);
                SqlDataReader rd = cmd.ExecuteReader();
                Int64 qhid = 101;
                Boolean rand = true, randc = true;
                if(rd.HasRows)
                {
                    rd.Read();
                    qhid = MyFunction.SaveGetInt64(rd, "QHID");
                    rand = MyFunction.SaveGetBoolean(rd, "Random");
                    randc = MyFunction.SaveGetBoolean(rd, "RandomChoice");
                }
                rd.Close();
                con.Close();
                Session["qhid"] = qhid.ToString();
                Session["qdno"] = "0";
                Session["newqdno"] = "0";
                if (rand) Session["isrand"] = "1"; else Session["isrand"] = "0";
                if (randc) Session["israndch"] = "1"; else Session["israndch"] = "0";
            }
        }


        protected void btnVdo_Click(object sender, EventArgs e)
        {
            saveQrystr();
            Session["rid"] = Request.QueryString["i"];
            ExConfToSession();
            Response.Redirect("Video.aspx");
        }

        protected void btnEx1_Click(object sender, EventArgs e)
        {
            saveQrystr();
            Session["rid"] = Request.QueryString["i"];
            ExConfToSession();
            Session["boa"] = "1";
            Response.Redirect("Ex101.aspx");
        }

        protected void btnEx2_Click(object sender, EventArgs e)
        {
            saveQrystr();
            Session["rid"] = Request.QueryString["i"];
            ExConfToSession();
            Session["boa"] = "2";
            Response.Redirect("Ex101.aspx");
        }

        protected void btnCerPrn_Click(object sender, EventArgs e)
        {
            /*saveQrystr();
            Session["rid"] = Request.QueryString["i"];
            Response.Redirect("ExCert.aspx");*/
        }
    }
}