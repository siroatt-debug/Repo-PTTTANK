using AutoPage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Techcon
{
    public class Authorize : BusinessBase
    {
        public static string getLogin()
        {
            return HttpContext.Current.User.Identity.Name;
        }

        public static bool checkRole(string[] roles,string[] selectdrole)
        {
            foreach(string li in roles)
            {
                foreach(string li2 in selectdrole)
                {
                    if (li.ToLower() == li2.ToLower())
                        return true;
                }
            }

            return false;
        }

        public static string getFullName()
        {
            return getFullName(getLogin());
        }

        public static string getFullName(string loginname)
        {
            Database db = new Database();

            DataTable dt=db.DoGetQuery("select FullName from MST_Employee where Username='" + loginname + "'");

            if(db.chktable(dt))
            {
                return dt.Rows[0][0].ToString();
            }

            return "ผู้รับเหมา";
        }

        public static string[] getUnit()
        {
            return getUnit(getLogin());
        }

        public static string[] getUnit(string loginname)
        {
            Database db = new Database();

            string[] list = new string[2];

            DataTable dt = db.DoGetQuery("select b.UnitCode,b.UnitName from MST_Employee a INNER JOIN MST_Unit b ON a.UnitCode=b.UnitCode  where Username='" + loginname + "'");

            if (db.chktable(dt))
            {
                list[0]= dt.Rows[0][0].ToString();
                list[1] = dt.Rows[0][1].ToString();
                
            }
            else
            {
                list[0] = "";
                list[1] = "";
            }

            return list;
        }

        public static string getEmail()
        {
            Database db = new Database();

            DataTable dt = db.DoGetQuery("select Email from MST_Employee where Username='" + getLogin() + "'");

            if (db.chktable(dt))
            {
                return dt.Rows[0][0].ToString();
            }

            return "";
        }

        public static string getMenu(string Username)
        {
            Database db = new Database();

            DataTable dt = db.DoGetQuery(string.Format("select distinct RoleName from MST_MappingRoles where Username='{0}' and Status='A'", Username));


            string[] roles = getRole(getLogin());
            string output = "";
            string menu = "";
            if (checkRole(roles, new string[] { "ผู้ควบคุมงาน" }))
            {
                menu += @"
                    <li class=""nav-item dropdown"" id=""menu1"">
                         <a class=""nav-link dropdown-toggle"" href=""#"" id=""navbarDropdown2"" role=""button"" data-toggle=""dropdown"" aria-haspopup=""true"" aria-expanded=""false"">Create
                        </a>
                            <div class=""dropdown-menu"" aria-labelledby=""navbarDropdown"">
                                <a class=""dropdown-item"" href=""CreateLink.aspx"">Create Link<span class=""sr-only"">(current)</span></a>
                                <a class=""dropdown-item"" href=""Request.aspx"">Create Request<span class=""sr-only"">(current)</span></a>
                               
                            </div>
                      
                    </li>
                    <li style=""width:20px;"" >
                        &nbsp;
                    </li>
                    
                    ";
            }
            
            if (checkRole(roles, new string[] { "ผู้ควบคุมงาน", "ผู้จัดอบรม" }))
            {
                menu += @"
                    <li class=""nav-item active"" id=""menu2"">
                        <a class=""nav-link"" href=""WorkList.aspx"">Work List<span class=""sr-only"">(current)</span></a>
                    </li>
                    <li style = ""width:20px;"" >
                        &nbsp;
                    </li>";
            }
            if (checkRole(roles, new string[] { "ผู้ควบคุมงาน", "ผู้จัดอบรม", "รปภ.", "Admin" }))
            {
                menu += @"
                    <li class=""nav-item active"" id=""menu3"">
                        <a class=""nav-link"" href=""Search.aspx"">Search<span class=""sr-only"">(current)</span></a>
                    </li>
                    <li style = ""width:20px;"" >
                        &nbsp;
                    </li>";
            }


            if (checkRole(roles, new string[] { "ผู้ควบคุมงาน", "ผู้จัดอบรม" , "Admin" }))
            {
                menu += @"
                    <li class=""nav-item dropdown"" id=""menu4"">
                        <a class=""nav-link dropdown-toggle"" href=""#"" id=""navbarDropdown2"" role=""button"" data-toggle=""dropdown"" aria-haspopup=""true"" aria-expanded=""false"">Report
                        </a>
                            <div class=""dropdown-menu"" aria-labelledby=""navbarDropdown"">";

                DataTable dtconfig = db.DoGetQuery("select * from MST_DataView order by id");

                foreach (DataRow dr in dtconfig.Rows)
                {

                    menu += string.Format(@"<a class=""dropdown-item"" href=""Export.aspx?c={0}"" >{1}</a>", dr["dataview_code"].ToString(), dr["dataview_name"].ToString());
                }

                menu += @"
                            </div>
                    </li>
                   
            ";
            }

            

            if(checkRole(roles, new string[] { "Admin" }))
            {
                menu += @"<li style=""width:20px;"">
                                        &nbsp;
                                    </li>
                                <li class=""nav-item dropdown"" id=""menu7"">
                                        <a class=""nav-link dropdown-toggle"" href=""#"" id=""navbarDropdown2"" role=""button"" data-toggle=""dropdown"" aria-haspopup=""true"" aria-expanded=""false"">Config
                                        </a>
                                           <div class=""dropdown-menu"" aria-labelledby=""navbarDropdown"">";

                DataTable dtconfig = db.DoGetQuery("select * from MST_MasterConfig where active='A' order by OrderID");

                foreach (DataRow dr in dtconfig.Rows)
                {
                   
                        menu += string.Format(@"<a class=""dropdown-item"" href=""MasterSetting.aspx?c={0}"" >{1}</a>", dr["master_code"].ToString(), dr["master_name"].ToString());
                }
                menu += @"<a class=""dropdown-item"" href=""ExQuestionHd.aspx"" >เพิ่ม-แก้ไข แบบทดสอบ</a>";
                menu += @"<a class=""dropdown-item"" href=""ExConfig.aspx"" >ตั้งค่า แบบทดสอบ</a>";
                menu += @"</div>
                                    </li>";
            }

            if (checkRole(roles, new string[] { "ผู้จัดอบรม" }))
            {
                menu += @"<li style=""width:20px;"">
                                        &nbsp;
                                    </li>
                                <li class=""nav-item dropdown"" id=""menu7"">
                                        <a class=""nav-link dropdown-toggle"" href=""#"" id=""navbarDropdown2"" role=""button"" data-toggle=""dropdown"" aria-haspopup=""true"" aria-expanded=""false"">Config
                                        </a>
                                           <div class=""dropdown-menu"" aria-labelledby=""navbarDropdown"">";

                menu += @"<a class=""dropdown-item"" href=""ExQuestionHd.aspx"" >เพิ่ม-แก้ไข แบบทดสอบ</a>";
                menu += @"<a class=""dropdown-item"" href=""ExConfig.aspx"" >ตั้งค่า แบบทดสอบ</a>";
                menu += @"</div>
                                    </li>";
            }

            output = string.Format(@"<ul class=""navbar-nav"">{0}</ul>", menu);

            return output;
        }

        public static void setSecure(bool check)
        {
            if (page == null) return;
            page.setSecureMode(check);
        }

        public static string[] getRole(string Username)
        {
            List<string> list = new List<string>();
            Database db = new Database();
            DataTable dt = db.DoGetQuery(string.Format("select distinct RoleName from MST_MappingRoles where Username='{0}' and Status='A'", Username));
            
            foreach (DataRow role in dt.Rows)
            {
                list.Add(role["RoleName"].ToString());
            }

            DataTable dtuser = db.DoGetQuery(string.Format("select * from MST_Employee where Username='{0}' and Status='A'", Username));
            if (!list.Contains("รปภ.") &&db.chktable(dtuser))
                list.Add("ผู้ควบคุมงาน");


            return list.ToArray();

        }

  
        public static bool getAuthorize(string Username)
        {
            if (page == null) return true;

            //Database db = new Database();

            string[] roles = getRole(getLogin());
            if (roles.Length >0) return true;
            if (roles.Length == 0&&page.PageName=="request") return true;
            

            //DataTable dt = db.DoGetQuery(string.Format("select distinct RoleName from MST_MappingRoles where Username='{0}' and Status='A'", Username));


            //if (page.PageName == "dataview")
            //{
            //    if (page.Request.QueryString["c"] == "legal" && dt.Select("RoleId=1 or RoleId=2").Length > 0)
            //        return true;
            //    if (page.Request.QueryString["c"] == "bu" && dt.Select("RoleId=1 or RoleId=2 or RoleId=3 or RoleId=8").Length > 0)
            //        return true;
            //    else if (page.Request.QueryString["c"] == "company" && dt.Select("RoleId=1 or RoleId=2 or RoleId=3 or RoleId=5 or RoleId=8").Length > 0)
            //        return true;
            //    else if (page.Request.QueryString["c"] == "assessment")
            //        return true;
            //    else if (page.Request.QueryString["c"] == "lawlist")
            //        return true;
            //    else
            //        return false;

            //}
            //if(page.PageName == "master" )
            //    return true;
            //else if (page.PageName == "report1a" && dt.Select("RoleId=1 or RoleId=2 or RoleId=3 or RoleId=5 or RoleId=8").Length > 0)
            //    return true;
            //else if (page.PageName == "dashboard1" || page.PageName == "dashboard2" || page.PageName == "dashboard3")
            //    return true;
            //else if (page.PageName == "lawupdate" || page.PageName == "worklist" || page.PageName == "search" || page.PageName == "download"
            //    || page.PageName == "export" || page.PageName == "report5" || page.PageName == "contact" )
            //    return true;

            return false;
        }

        
    }

}