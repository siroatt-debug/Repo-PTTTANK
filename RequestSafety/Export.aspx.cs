using AutoPage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Techcon;

namespace RequestSafety
{
    public partial class Export : PageAutomation
    {
        public GridViewHelper helper = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                Database db = new Database();

                string code = "";
                if (Request.QueryString["c"] != null)
                    code = Request.QueryString["c"];

                DataTable dt_config = db.DoGetQuery(string.Format("select top 1 * from MST_DataView where dataview_code='{0}' order by id desc", code));

                if (db.chktable(dt_config))
                {

                    registerData(dt_config, true);
                    dt_config.Columns.Add("StartDate", Type.GetType("System.DateTime"));
                    dt_config.Columns.Add("StopDate", Type.GetType("System.DateTime"));
                    DataRow dr = getRow();

                    string[] selectedroles = dr["RequiredRoles"].ToString().Split(',');

                    string[] roles = Authorize.getRole(Authorize.getLogin());

                    if (dr["RequiredRoles"].ToString() != "" && !Authorize.checkRole(roles, selectedroles))
                    {
                        Redirect("NoAuthorize.aspx", false);
                        return;
                    }

                    //setTable("dataview_source", db.LoadTable(dr["tableview"].ToString()),true);
                    dr["StartDate"] = DateTime.Now.AddMonths(-3);
                    dr["StopDate"] = DateTime.Now;
                    dr.AcceptChanges();

                    string filter = "";


                    //if (!Authorize.checkRole(roles, new string[] { "Requestor/SCG Legal", "Approval Update law", "Admin" }))
                    //{

                    //    if (dr["BUFilter"].ToString() != "" && Authorize.checkRole(roles, new string[] { "BU Compliance" }))
                    //    {
                    //        filter = dr["BUFilter"].ToString().Replace("{BU}", Authorize.getBU(Authorize.getLogin()));
                    //    }

                    //    if (dr["CompanyFilter"].ToString() != "" && Authorize.checkRole(roles, new string[] { "Focal point Company" }))
                    //    {
                    //        if (filter != "") filter += " OR ";
                    //        filter += dr["CompanyFilter"].ToString().Replace("{Company}", Authorize.getCompany(Authorize.getLogin()));
                    //    }

                    //    if (dr["ViewerFilter"].ToString() != "" && Authorize.checkRole(roles, new string[] { "Viewer" }))
                    //    {
                    //        if (filter != "") filter += " OR ";
                    //        filter += dr["ViewerFilter"].ToString().Replace("{Company}", Authorize.getViewerCompany(Authorize.getLogin())).Replace("{BU}", Authorize.getViewerBU(Authorize.getLogin()));
                    //    }

                    //    if (dr["EmpFilter"].ToString() != "" && Authorize.getEmpDepartment(Authorize.getLogin()) != "")
                    //    {
                    //        if (filter != "") filter += " OR ";
                    //        filter += dr["EmpFilter"].ToString().Replace("{Department}", Authorize.getEmpDepartment(Authorize.getLogin()));
                    //    }

                    //    if (filter != "") filter = "or (" + filter + ")";
                    //}
                    //else
                    //{
                    //    filter += " or 1=1";
                    //}

                    string sql = string.Format("select * from {0} where 1=1 {1}", dr["tableview"].ToString(), filter);
                    if (dr["StartDate"] != DBNull.Value)
                        sql += " and AssignDate>='" + DateEng((DateTime)dr["StartDate"]) + "'";
                    if (dr["StopDate"] != DBNull.Value)
                        sql += " and AssignDate<= DATEADD(day ,1,'" + DateEng((DateTime)dr["StopDate"]) + "')";

                    if (dr["grouplist"].ToString() != "") sql += " order by " + dr["grouplist"].ToString();
                    DataTable dt = db.DoGetQuery(sql);

                    int padding = 0;

                    if (dr["grouplist"].ToString().IndexOf(',') > -1)
                    {
                        padding = dr["grouplist"].ToString().Split(',').Length;
                    }

                    modifyData(dt, padding, dr["fieldlist"].ToString(), dr["grouplist"].ToString(), dr["typelist"].ToString());
                    if (dr["mergefield"].ToString() != "")
                        dt = MergeTableByField(dt, dr["mergefield"].ToString(), dr["exceptfield"].ToString());
                    setTable("dataview_source", dt, true);

                    registerField(txt_StartDate.ID, "StartDate");
                    registerField(txt_StopDate.ID, "StopDate");
                    registerGridView(gDataView.ID, "dataview_source", dr["grouplist"].ToString());
                    setupGridView(gDataView, padding, dr["headerlist"].ToString(), dr["fieldlist"].ToString(), dr["widthlist"].ToString(), dr["alignlist"].ToString(), dr["typelist"].ToString(), dr["mergefield"].ToString());
                    lblTopic.Text = dr["dataview_name"].ToString();

                    addScript("collapse", "collapse();");
                }


                DataRow drx = getRow();
                if (drx != null)
                {
                    helper = new GridViewHelper(gDataView);
                    string sort = drx["grouplist"].ToString();
                    if (sort != "")
                    {
                        string[] sl = sort.Split(',');
                        //foreach (string s in sl)
                        //{

                        //}

                        helper.RegisterGroup(sl, true, true);
                        helper.GroupHeader += new GroupEventWithData(helper_GroupHeader);
                    }
                }
            }

            //DataRow drx = getRow();
            //if (drx != null)
            //{
            //    helper = new GridViewHelper(gDataView);
            //    string sort = drx["grouplist"].ToString();
            //    string[] sl = sort.Split(',');
            //    foreach (string s in sl)
            //    {
            //        helper.RegisterGroup(s, true, true);
            //    }
            //    helper.GroupHeader += new GroupEventWithData(helper_GroupHeader);
            //}
        }

        public DataTable MergeTableByField(DataTable dtOriginal, string mergefield, string exceptfield)
        {
            string exceptfield_ = exceptfield + ",";
            DataTable dtFinal = dtOriginal.Clone();
            dtFinal.Columns[mergefield].MaxLength = 4000;
            for (int i = 0; i < dtOriginal.Rows.Count; i++)
            {
                bool isDupe = false;
                for (int j = 0; j < dtFinal.Rows.Count; j++)
                {
                    isDupe = true;
                    foreach (DataColumn dc in dtFinal.Columns)
                    {
                        if (dc.ColumnName == mergefield) continue;
                        if (exceptfield_.Contains(dc.ColumnName + ",")) continue;

                        if (dtOriginal.Rows[i][dc.ColumnName].ToString() != dtFinal.Rows[j][dc.ColumnName].ToString())
                        {
                            isDupe = false;
                            break;
                        }
                    }

                    if (isDupe)
                    {
                        if (dtFinal.Rows[j][mergefield].ToString() != "") dtFinal.Rows[j][mergefield] = dtFinal.Rows[j][mergefield].ToString() + ",";
                        dtFinal.Rows[j][mergefield] = dtFinal.Rows[j][mergefield] + dtOriginal.Rows[i][mergefield].ToString();
                        dtFinal.Rows[j].AcceptChanges();
                    }
                    //if (dtOriginal.Rows[i][0].ToString() == dtFinal.Rows[j][0].ToString()
                    //    && dtOriginal.Rows[i][1].ToString() == dtFinal.Rows[j][1].ToString()
                    //    && dtOriginal.Rows[i][2].ToString() == dtFinal.Rows[j][2].ToString())
                    //{
                    //    dtFinal.Rows[j][3] = int.Parse(dtFinal.Rows[j][3].ToString()) + int.Parse(dtOriginal.Rows[i][3].ToString());
                    //    isDupe = true;
                    //    break;
                    //}
                }

                if (!isDupe)
                {
                    dtFinal.ImportRow(dtOriginal.Rows[i]);
                }
            }

            return dtFinal;
        }

        //public Color GetShade(Color start, Color end, byte intervals, byte index)
        //{
        //    var deltaR = end.R - start.R;
        //    var deltaG = end.G - start.G;
        //    var deltaB = end.B - start.B;

        //    var intervalR = deltaR / intervals;
        //    var intervalG = deltaG / intervals;
        //    var intervalB = deltaB / intervals;

        //    var finalR = start.R + (index * intervalR);
        //    var finalG = start.G + (index * intervalG);
        //    var finalB = start.B + (index * intervalB);

        //    return Color.FromArgb(finalR, finalG, finalB );
        //}

        private void helper_GroupHeader(string groupName, object[] values, GridViewRow row, Object Data)
        {
            DataRow drx = getRow();
            //GridViewHelper helper = new GridViewHelper(gDataView);
            string sort = drx["grouplist"].ToString();
            string[] sl = sort.Split(',');
            string padding = "&nbsp;&nbsp;";
            int count = 0;

            string filter = "";
            int count2 = 0;

            DataRowView drv = (DataRowView)Data;
            foreach (string s in sl)
            {
                if (filter != "")
                    filter += " and ";

                filter += s + "='" + drv.Row[s].ToString() + "'";
                count2++;
                if (groupName == s)
                {
                    break;
                }
            }

            DataRow[] ds = getTable("dataview_source").Select(filter);

            foreach (string s in sl)
            {
                if (groupName == s)
                {
                    row.CssClass = "collapse-row collapse" + count.ToString();
                    row.BackColor = Color.FromArgb(217, 236, 255);
                    //row.BackColor = GetShade(Color.Gray, Color.LightGray,3,(byte)count);

                    row.Cells[0].Text = padding + "<i class='fas fa-caret-down'></i>&nbsp;" + row.Cells[0].Text + " (" + ds.Length.ToString() + ")";
                }
                count++;
                padding += "&nbsp;&nbsp;";
            }


        }

        public void modifyData(DataTable dt, int padding, string fieldlist, string grouplist, string typelist)
        {
            string[] f = fieldlist.Split(',');
            string[] t = typelist.Split(',');
            string[] g = grouplist.Split(',');
            List<string> listdate = new List<string>();
            List<string> listdatetime = new List<string>();


            for (int i = 0; i < f.Length; i++)
            {
                foreach (DataColumn col in dt.Columns)
                {
                    if (col.DataType == Type.GetType("System.DateTime") && f[i] == col.ColumnName && t[i] == "date")
                    {
                        listdate.Add(col.ColumnName);
                    }
                    else if (col.DataType == Type.GetType("System.DateTime") && f[i] == col.ColumnName)
                    {
                        listdatetime.Add(col.ColumnName);
                    }
                }

            }

            foreach (string colname in listdate)
            {
                dt.Columns[colname].ColumnName = colname + "_fixdate";
                dt.Columns.Add(colname);
                foreach (DataRow dr in dt.Rows)
                {
                    if (dr[colname + "_fixdate"] != DBNull.Value)
                    {
                        DateTime dte = (DateTime)dr[colname + "_fixdate"];
                        dr[colname] = DateThai(dte, "dd/MM/yyyy");
                        dr.AcceptChanges();
                    }
                }
            }

            foreach (string colname in listdatetime)
            {
                dt.Columns[colname].ColumnName = colname + "_fixdate";
                dt.Columns.Add(colname);
                foreach (DataRow dr in dt.Rows)
                {
                    if (dr[colname + "_fixdate"] != DBNull.Value)
                    {
                        DateTime dte = (DateTime)dr[colname + "_fixdate"];
                        dr[colname] = DateThai(dte, "dd/MM/yyyy HH:mm");
                        dr.AcceptChanges();
                    }
                }
            }

            if (padding > 0)
            {
                string pad = "";
                for (int i = 0; i < padding + 1; i++)
                {
                    pad += "&nbsp;&nbsp;";
                }

                string first = "";

                for (int i = 0; i < f.Length; i++)
                {
                    if (!g.Contains(f[i]))
                    {
                        first = f[i];
                        break;
                    }
                }
                dt.Columns[first].ReadOnly = false;
                foreach (DataRow dr in dt.Rows)
                {

                    dr[first] = pad + dr[first];
                    dr.AcceptChanges();
                }
            }


        }

        public void setupGridView(GridView gv, int padding, string header, string fieldname, string width, string align, string type, string mergefield)
        {
            gv.PageSize = 10;
            gv.Columns.Clear();
            string[] h = header.Split(',');
            string[] f = fieldname.Split(',');
            string[] w = width.Split(',');
            string[] a = align.Split(',');
            string[] t = type.Split(',');
            for (int i = 0; i < h.Length; i++)
            {
                if (t[i].StartsWith("link"))
                {
                    string data = t[i].Replace("link(", "").Replace(")", "");
                    string[] d = data.Split(';');
                    HyperLinkField bf = new HyperLinkField();
                    string[] url = { d[1] };
                    bf.HeaderText = h[i];
                    bf.DataNavigateUrlFields = url;
                    bf.DataNavigateUrlFormatString = d[0];
                    bf.DataTextField = f[i];
                    bf.HeaderStyle.Width = Unit.Pixel(Convert.ToInt32(w[i]));
                    bf.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
                    if (a[i].ToLower() == "center")
                        bf.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                    else if (a[i].ToLower() == "left")
                        bf.ItemStyle.HorizontalAlign = HorizontalAlign.Left;
                    else if (a[i].ToLower() == "right")
                        bf.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                    bf.SortExpression = f[i];
                    bf.Target = "_blank";
                    gv.Columns.Add(bf);
                }
                else if (f[i] == mergefield)
                {
                    TemplateField bf = new TemplateField();
                    //if (i == padding)
                    //    bf.HtmlEncode = false;
                    bf.HeaderText = h[i];
                    //bf.DataField = f[i];
                    bf.ItemTemplate = new LabelColumn("field_" + f[i], f[i], null, "", "");
                    bf.HeaderStyle.Width = Unit.Pixel(Convert.ToInt32(w[i]));
                    bf.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
                    if (a[i].ToLower() == "center")
                        bf.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                    else if (a[i].ToLower() == "left")
                        bf.ItemStyle.HorizontalAlign = HorizontalAlign.Left;
                    else if (a[i].ToLower() == "right")
                        bf.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                    bf.SortExpression = f[i];
                    gv.Columns.Add(bf);
                }
                else
                {
                    BoundField bf = new BoundField();
                    if (i == padding)
                        bf.HtmlEncode = false;
                    bf.HeaderText = h[i];
                    bf.DataField = f[i];

                    bf.HeaderStyle.Width = Unit.Pixel(Convert.ToInt32(w[i]));
                    bf.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
                    if (a[i].ToLower() == "center")
                        bf.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                    else if (a[i].ToLower() == "left")
                        bf.ItemStyle.HorizontalAlign = HorizontalAlign.Left;
                    else if (a[i].ToLower() == "right")
                        bf.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                    bf.SortExpression = f[i];
                    gv.Columns.Add(bf);
                }
            }
        }

        protected void gDataView_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if ((e.Row.RowType == DataControlRowType.DataRow))
            {

                string workflowNo = DataBinder.Eval(e.Row.DataItem, "id").ToString();
                string navigateURL = ResolveUrl(("~/Request.aspx?i=" + workflowNo));
                e.Row.Attributes.Add("onClick", string.Format("javascript:window.location=\'{0}\';", navigateURL));
                e.Row.Style.Add("cursor", "pointer");
            }
        }

        protected void gDataView_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gDataView.PageIndex = e.NewPageIndex;
            DataRow drx = getRow();
            if (drx != null)
            {
                helper = new GridViewHelper(gDataView);
                string sort = drx["grouplist"].ToString();
                if (sort != "")
                {
                    string[] sl = sort.Split(',');
                    //foreach (string s in sl)
                    //{
                    //    helper.RegisterGroup(s, true, true);
                    //}
                    helper.RegisterGroup(sl, true, true);
                    helper.GroupHeader += new GroupEventWithData(helper_GroupHeader);
                }
            }
        }

        protected void gDataView_Sorting(object sender, GridViewSortEventArgs e)
        {
            DataRow dr = getRow();
            DataTable dt = getTable("dataview_source");
            string sort = getSort(gDataView.ID);
            string newsort = "";

            string exp = e.SortExpression;

            if (dt.Columns.Contains(exp + "_fixdate"))
                exp = exp + "_fixdate";

            if (sort.Contains(exp))
            {
                string[] sp = sort.Split(',');


                foreach (string s in sp)
                {
                    if (newsort != "") newsort += ",";
                    if (s.Contains(exp))
                    {
                        newsort += exp;
                        if (s.Contains(" ASC"))
                        {
                            newsort += " DESC";
                        }
                        else
                        {
                            newsort += " ASC";
                        }
                    }
                    else
                    {
                        newsort += s;
                    }
                }
            }
            else
            {
                newsort = dr["grouplist"].ToString() + "," + exp + " ASC";
            }
            setSort(gDataView.ID, newsort);

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DataRow dr = getRow();

            int padding = 0;

            if (dr["grouplist"].ToString().IndexOf(',') > -1)
            {
                padding = dr["grouplist"].ToString().Split(',').Length;
            }
            string[] roles = Authorize.getRole(Authorize.getLogin());
            Database db = new Database();
            string filter = "";
            //if (!Authorize.checkRole(roles, new string[] { "Requestor/SCG Legal", "Approval Update law", "Admin" }))
            //{
            //    if (dr["BUFilter"].ToString() != "" && Authorize.checkRole(roles, new string[] { "BU Compliance" }))
            //    {
            //        filter = dr["BUFilter"].ToString().Replace("{BU}", Authorize.getBU(Authorize.getLogin()));
            //    }

            //    if (dr["CompanyFilter"].ToString() != "" && Authorize.checkRole(roles, new string[] { "Focal point Company" }))
            //    {
            //        if (filter != "") filter += " OR ";
            //        filter += dr["CompanyFilter"].ToString().Replace("{Company}", Authorize.getCompany(Authorize.getLogin()));
            //    }

            //    if (dr["ViewerFilter"].ToString() != "" && Authorize.checkRole(roles, new string[] { "Viewer" }))
            //    {
            //        if (filter != "") filter += " OR ";
            //        filter += dr["ViewerFilter"].ToString().Replace("{Company}", Authorize.getViewerCompany(Authorize.getLogin())).Replace("{BU}", Authorize.getViewerBU(Authorize.getLogin()));
            //    }

            //    if (dr["EmpFilter"].ToString() != "" && Authorize.getEmpDepartment(Authorize.getLogin()) != "")
            //    {
            //        if (filter != "") filter += " OR ";
            //        filter += dr["EmpFilter"].ToString().Replace("{Department}", Authorize.getEmpDepartment(Authorize.getLogin()));
            //    }

            //    if (filter != "") filter = "or (" + filter + ")";
            //}
            //else
            //{
            //    filter += " or 1=1";
            //}

            string sql = string.Format("select * from {0} where 1=1 {1}", dr["tableview"].ToString(), filter);
            //string sql = string.Format("select * from {0} where 1=1", dr["tableview"].ToString());
            if (dr["StartDate"] != DBNull.Value)
                sql += " and AssignDate>='" + DateEng((DateTime)dr["StartDate"]) + "'";
            if (dr["StopDate"] != DBNull.Value)
                sql += " and AssignDate<=DATEADD(day ,1,'" + DateEng((DateTime)dr["StopDate"]) + "')";
            if (dr["grouplist"].ToString() != "") sql += " order by " + dr["grouplist"].ToString();

            DataTable dt = db.DoGetQuery(sql);
            modifyData(dt, padding, dr["fieldlist"].ToString(), dr["grouplist"].ToString(), dr["typelist"].ToString());
            if (dr["mergefield"].ToString() != "")
                dt = MergeTableByField(dt, dr["mergefield"].ToString(), dr["exceptfield"].ToString());
            setTable("dataview_source", dt, true);
            //gDataView.DataBind();
            setupGridView(gDataView, padding, dr["headerlist"].ToString(), dr["fieldlist"].ToString(), dr["widthlist"].ToString(), dr["alignlist"].ToString(), dr["typelist"].ToString(), dr["mergefield"].ToString());
            DataRow drx = getRow();
            if (drx != null)
            {
                helper = new GridViewHelper(gDataView);
                string sort = drx["grouplist"].ToString();
                if (sort != "")
                {
                    string[] sl = sort.Split(',');
                    //foreach (string s in sl)
                    //{
                    //    helper.RegisterGroup(s, true, true);
                    //}
                    helper.RegisterGroup(sl, true, true);
                    helper.GroupHeader += new GroupEventWithData(helper_GroupHeader);
                }
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            Redirect("ExportFile.aspx?mode=dataview");
        }

        class LabelColumn : ITemplate
        {
            public string _label = "label";
            public string _fieldname = "field";
            public DataTable _lookupview = null;
            public string _lookupkey = "";
            public string _lookupvalue = "";

            public LabelColumn(string name, string fieldname, DataTable lookupview, string lookupkey, string lookupvalue)
            {
                _label = name;
                _fieldname = fieldname;
                _lookupview = lookupview;
                _lookupvalue = lookupvalue;
                _lookupkey = lookupkey;
            }

            public void InstantiateIn(System.Web.UI.Control container)
            {
                Label lb = new Label();
                lb.ID = _label;
                lb.DataBinding += new EventHandler(default_DataBinding);
                container.Controls.Add(lb);
            }

            private void default_DataBinding(object sender, EventArgs e)
            {
                Label l = (Label)sender;
                GridViewRow row = (GridViewRow)l.NamingContainer;

                string data = DataBinder.Eval(row.DataItem, _fieldname).ToString();
                if (data != "" && data.Length > 30)
                    l.Text = data.Substring(0, 30);
                l.ToolTip = data;

            }
        }

        protected void btnExportPdf_Click(object sender, EventArgs e)
        {
            Redirect("ExportFile.aspx?mode=dataviewpdf");
        }
    }
}