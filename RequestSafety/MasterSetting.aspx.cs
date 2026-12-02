using AutoPage;
using RequestSafety.App_Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Techcon;

namespace RequestSafety
{
    public partial class MasterSetting : PageAutomation
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Database db = new Database();

                string code = "";
                if (Request.QueryString["c"] != null)
                    code = Request.QueryString["c"];

                DataTable dt_config = db.DoGetQuery(string.Format("select top 1 * from MST_MasterConfig where master_code='{0}' order by id desc", code));


                if (db.chktable(dt_config))
                {
                    registerData(dt_config, true);
                    DataRow dr = getRow();

                    string[] roles = Authorize.getRole(Authorize.getLogin());
                    if (Authorize.checkRole(roles, new string[] { "Admin" })
                            || (dr["RequiredRoles"].ToString().Contains("BU") && Authorize.checkRole(roles, new string[] { "BU Compliance" }))
                            || (dr["RequiredRoles"].ToString().Contains("Legal") && Authorize.checkRole(roles, new string[] { "Approval Update law", "Requestor/SCG Legal" }))
                            || (dr["RequiredRoles"].ToString().Contains("Company") && Authorize.checkRole(roles, new string[] { "Focal point Company" }))
                            )
                    {

                    }
                    else
                    {
                        Redirect("NoAuthorize.aspx", false);
                    }
                    string filter = "";
                    //if (Authorize.checkRole(roles, new string[] { "Admin" }))
                    //{ }
                    //else
                    //{
                    //    if (dr["RequiredRoles"].ToString().Contains("BU") && Authorize.checkRole(roles, new string[] { "BU Compliance" }))
                    //        filter += dr["BUFilter"].ToString().Replace("{BU}", Authorize.getBU(Authorize.getLogin()));



                    //    if (dr["RequiredRoles"].ToString().Contains("Company") && Authorize.checkRole(roles, new string[] { "Focal point Company" }))
                    //    {
                    //        if (filter != "") filter += " OR ";
                    //        filter += dr["CompanyFilter"].ToString().Replace("{Company}", Authorize.getCompany(Authorize.getLogin()));
                    //    }
                    //}

                    if (filter != "") filter = "and (" + filter + ")";

                    string sql = string.Format("select * from {0} where Status!='D' {1}", dr["masterview"].ToString(), filter);
                    DataTable dt = db.DoGetQuery(sql);

                    modifyData(dt, dr["fieldlist"].ToString(), dr["grouplist"].ToString(), dr["typelist"].ToString());
                    setTable("dataview_source", dt, true);

                    registerGridView(gDataView.ID, "dataview_source", dr["grouplist"].ToString());
                    setupGridView(gDataView, dr["headerlist"].ToString(), dr["fieldlist"].ToString(), dr["widthlist"].ToString(), dr["alignlist"].ToString(), dr["typelist"].ToString(), dr["pk"].ToString(), dr["autokey"].ToString()
                        , dr["lookupname"].ToString(), dr["lookupview"].ToString(), dr["lookupkey"].ToString(), dr["lookupvalue"].ToString()
                        );

                    lblTopic.Text = dr["master_name"].ToString();

                }
                else
                {
                    Redirect("NoAuthorize.aspx", false);
                }
            }
            else
            {
                DataRow dr = getRow();
                setupGridView(gDataView, dr["headerlist"].ToString(), dr["fieldlist"].ToString(), dr["widthlist"].ToString(), dr["alignlist"].ToString(), dr["typelist"].ToString(), dr["pk"].ToString(), dr["autokey"].ToString()
                       , dr["lookupname"].ToString(), dr["lookupview"].ToString(), dr["lookupkey"].ToString(), dr["lookupvalue"].ToString()
                       );

            }

        }

        public void modifyData(DataTable dt, string fieldlist, string grouplist, string typelist)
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


        }

        public void setupGridView(GridView gv, string header, string fieldname, string width, string align, string type, string pk, string autokey, string lookupname, string lookupview, string lookupkey, string lookupvalue)
        {
            gv.PageSize = 10;
            gv.Columns.Clear();
            //for (int i = gv.Columns.Count - 1; i > 0; i--)
            //{
            //    gv.Columns.RemoveAt(i);
            //}

            gv.DataKeyNames = new string[] { pk };
            TemplateField cf = new TemplateField();
            cf.ItemTemplate = new CommandColumn();
            cf.HeaderTemplate = new CommandHeaderColumn();
            cf.EditItemTemplate = new CommandUpdateColumn();
            //CommandField cf = new CommandField();
            //cf.HeaderStyle.Width = Unit.Pixel(20);
            //cf.ShowDeleteButton = true;
            //cf.ShowEditButton = true;
            //cf.CausesValidation = false;
            //cf.InsertVisible = true;
            //cf.CancelImageUrl = "Content/images/cancel.png";
            //cf.UpdateImageUrl = "Content/images/yes.png";
            //cf.DeleteImageUrl = "Content/images/if__18ui_2303123.png";
            //cf.EditImageUrl = "Content/images/if__3ui_2303108.png";
            //cf.InsertImageUrl = "Content/images/if__25ui_2303130.png";
            //cf.ButtonType = ButtonType.Image;
            //cf.ShowCancelButton = true;

            cf.HeaderStyle.Width = Unit.Pixel(50);
            gv.Columns.Add(cf);


            string[] h = header.Split(',');
            string[] f = fieldname.Split(',');
            string[] w = width.Split(',');
            string[] a = align.Split(',');
            string[] t = type.Split(',');
            string[] ln = lookupname.Split(',');
            string[] lt = lookupview.Split(',');
            string[] lk = lookupkey.Split(',');
            string[] lv = lookupvalue.Split(',');

            Database db = new Database();

            for (int i = 0; i < ln.Length; i++)
            {
                if (lt[i] != "")
                {
                    DataTable dt = db.LoadTable(lt[i]);
                    setTable("Lookup_" + lt[i], dt);
                }
            }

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
                else
                {
                    TemplateField bf = new TemplateField();
                    //bf.HeaderText = h[i];


                    if (t[i] == "text")
                    {
                        bf.ItemTemplate = new LabelColumn("field_" + f[i], f[i], null, "", "");
                        bf.HeaderTemplate = new FilterHeaderColumn("header_" + f[i], f[i], h[i], null, "", "");
                    }
                    else if (t[i] == "password")
                    {
                        bf.ItemTemplate = new LabelColumn("field_" + f[i], f[i], null, "", "", true);
                        bf.HeaderTemplate = new FilterHeaderColumn("header_" + f[i], f[i], h[i], null, "", "");
                    }
                    else
                    {
                        int x = 0;
                        for (int j = 0; j < ln.Length; j++)
                        {
                            if (ln[j] == t[i])
                            {
                                x = j;
                                break;
                            }
                        }
                        bf.ItemTemplate = new LabelColumn("field_" + f[i], f[i], getTable("Lookup_" + lt[x]), lk[x], lv[x]);
                        bf.HeaderTemplate = new FilterHeaderColumn("header_" + f[i], f[i], h[i], getTable("Lookup_" + lt[x]), lk[x], lv[x]);
                    }
                    if (t[i] == "text")
                        bf.EditItemTemplate = new TextboxColumn("edit_" + f[i], f[i], false);
                    else if (t[i] == "password")
                        bf.EditItemTemplate = new TextboxColumn("edit_" + f[i], f[i], true);
                    else
                    {
                        int x = 0;
                        for (int j = 0; j < ln.Length; j++)
                        {
                            if (ln[j] == t[i])
                            {
                                x = j;
                                break;
                            }
                        }
                        bf.EditItemTemplate = new LookupColumn("lookup_" + f[i], f[i], getTable("Lookup_" + lt[x]), lk[x], lv[x]);
                    }
                    //bf.DataField = f[i];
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

            TemplateField bfx = new TemplateField();
            bfx.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
            bfx.ItemTemplate = new LabelColumn("field_modifydate", "ModifyDate", null, "", "");
            bfx.HeaderText = "Modify Date";
            gv.Columns.Add(bfx);

            TemplateField bfx2 = new TemplateField();
            bfx2.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
            bfx2.ItemTemplate = new LabelColumn("field_modifyby", "ModifyBy", null, "", "");
            bfx2.HeaderText = "Modify By";
            gv.Columns.Add(bfx2);

            gv.DataSource = getTable("dataview_source");
            gv.DataBind();
        }


        protected void gDataView_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void gDataView_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gDataView.PageIndex = e.NewPageIndex;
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
                newsort = exp + " ASC";
            }
            setSort(gDataView.ID, newsort);

        }

        class CommandColumn : ITemplate
        {


            public CommandColumn()
            {

            }

            public void InstantiateIn(System.Web.UI.Control container)
            {
                HtmlGenericControl createDiv = new HtmlGenericControl("DIV");
                createDiv.ID = "createDiv";
                createDiv.Attributes["style"] = "text-align:center";
                container.Controls.Add(createDiv);


                ImageButton lb1 = new ImageButton();
                lb1.ID = "lnkDelete";
                lb1.ToolTip = "Delete";
                lb1.CommandName = "Delete";
                lb1.OnClientClick = "return confirm('คุณต้องการลบหรือไม่');";
                lb1.ImageUrl = "Content/images/if__18ui_2303123.png";

                ImageButton lb2 = new ImageButton();
                lb2.ID = "lnkEdit";
                lb2.CommandName = "Edit";
                lb2.ToolTip = "Edit";
                lb2.ImageUrl = "Content/images/if__3ui_2303108.png";


                if (Authorize.checkRole(Authorize.getRole(Authorize.getLogin()), new string[] { "Admin" }))
                    createDiv.Controls.Add(lb1);
                createDiv.Controls.Add(lb2);


            }


        }

        class CommandUpdateColumn : ITemplate
        {


            public CommandUpdateColumn()
            {

            }

            public void InstantiateIn(System.Web.UI.Control container)
            {
                HtmlGenericControl createDiv = new HtmlGenericControl("DIV");
                createDiv.ID = "createDiv";
                createDiv.Attributes["style"] = "text-align:center";
                container.Controls.Add(createDiv);


                ImageButton lb1 = new ImageButton();
                lb1.ID = "lnkUpdate";
                lb1.ToolTip = "Update";
                lb1.CommandName = "Update";
                lb1.ImageUrl = "Content/images/yes.png";

                ImageButton lb2 = new ImageButton();
                lb2.ID = "lnkCancel";
                lb2.CommandName = "Cancel";
                lb2.ToolTip = "Cancel";
                lb2.ImageUrl = "Content/images/cancel.png";


                createDiv.Controls.Add(lb1);
                createDiv.Controls.Add(lb2);


            }


        }

        class FilterHeaderColumn : ITemplate
        {
            public string _label = "label";
            public string _fieldname = "field";
            public string _header = "";
            public DataTable _lookupview = null;
            public string _lookupkey = "";
            public string _lookupvalue = "";

            public FilterHeaderColumn(string name, string fieldname, string header, DataTable lookupview, string lookupkey, string lookupvalue)
            {
                _label = name;
                _fieldname = fieldname;
                _header = header;
                _lookupview = lookupview;
                _lookupvalue = lookupvalue;
                _lookupkey = lookupkey;
            }

            public void InstantiateIn(System.Web.UI.Control container)
            {
                HtmlGenericControl createDiv = new HtmlGenericControl("DIV");
                createDiv.ID = "d_" + _label;
                createDiv.Attributes["style"] = "text-align:center";
                container.Controls.Add(createDiv);

                Panel panel = new Panel();
                panel.ID = "p_" + _label;
                panel.DefaultButton = "b_" + _label;

                Label lbl = new Label();
                lbl.ID = "l_" + _label;
                lbl.Text = _header;

                TextBox txt = new TextBox();
                txt.ID = "t_" + _label;
                txt.Width = Unit.Percentage(100);

                LinkButton ln = new LinkButton();
                ln.ID = "b_" + _label;
                ln.Click += new EventHandler(default_search);

                panel.Controls.Add(lbl);
                panel.Controls.Add(txt);
                panel.Controls.Add(ln);

                createDiv.Controls.Add(panel);
                container.DataBinding += new EventHandler(default_DataBinding);
            }

            protected void default_search(object sender, EventArgs e)
            {
                MasterSetting p = ((MasterSetting)((LinkButton)sender).Page);

                TextBox txt = (TextBox)p.searchID(p, "t_" + _label);

                Database db = new Database();

                DataRow dr = p.getRow();

                string sql = $@"select * from {dr["masterview"].ToString()} where {_fieldname} like '%{txt.Text}%'";

                if (_lookupview != null && txt.Text != "")
                {
                    try
                    {
                        DataRow[] dts = _lookupview.Select(_lookupvalue + " like '%" + txt.Text + "%'");
                        if (dts.Length > 0)
                        {
                            string filter = "";

                            foreach (DataRow drx in dts)
                            {
                                if (filter != "") filter += ",";

                                filter += $@"'{ drx[_lookupkey] }'";
                            }

                            sql = $@"select * from {dr["masterview"].ToString()} where {_fieldname} in ( {filter})";
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }

                DataTable dt = db.DoGetQuery(sql);

                p.modifyData(dt, dr["fieldlist"].ToString(), dr["grouplist"].ToString(), dr["typelist"].ToString());
                p.setTable("dataview_source", dt, true);

                p.setValue("filterfield", _fieldname);
                p.setValue("filtervalue", txt.Text);

            }

            private void default_DataBinding(object sender, EventArgs e)
            {
                MasterSetting p = ((MasterSetting)((Control)sender).Page);

                TextBox txt = (TextBox)p.searchID(p, "t_" + _label);
                if (p.getValue("filterfield") != null)
                {
                    if (p.getValue("filterfield").ToString() == _fieldname)
                    {
                        txt.Text = p.getValue("filtervalue").ToString();
                    }
                }
            }
        }

        class CommandHeaderColumn : ITemplate
        {


            public CommandHeaderColumn()
            {

            }

            public void InstantiateIn(System.Web.UI.Control container)
            {
                HtmlGenericControl createDiv = new HtmlGenericControl("DIV");
                createDiv.ID = "createDiv2";
                createDiv.Attributes["style"] = "text-align:center";
                container.Controls.Add(createDiv);


                ImageButton lb1 = new ImageButton();
                lb1.ID = "lnkNew";
                lb1.ToolTip = "Add";
                lb1.ImageUrl = "Content/images/if__25ui_2303130.png";
                lb1.Click += new ImageClickEventHandler(default_Click);


                createDiv.Controls.Add(lb1);


            }

            protected void default_Click(object sender, ImageClickEventArgs e)
            {
                MasterSetting p = ((MasterSetting)((ImageButton)sender).Page);

                DataRow dr = p.getRow();

                DataTable dt = p.getTable("dataview_source");

                DataRow newdr = dt.NewRow();

                if (dr["autokey"].ToString() != "")
                {
                    dt.Columns[dr["autokey"].ToString()].ReadOnly = false;
                    newdr[dr["autokey"].ToString()] = PageAutomation.randomID() * -1;
                }
                else
                {
                    dt.Columns[dr["pk"].ToString()].ReadOnly = false;
                    newdr[dr["pk"].ToString()] = 0;
                }

                dt.Rows.InsertAt(newdr, 0);

                DataView dv = dt.DefaultView;
                dv.Sort = p.getSort("gDataView");
                DataTable sortedDT = dv.ToTable();
                int count = 0;
                foreach (DataRow drx in sortedDT.Rows)
                {
                    if (newdr[dr["pk"].ToString()].ToString() == drx[dr["pk"].ToString()].ToString())
                    {
                        p.gDataView.EditIndex = count;
                        break;

                    }

                    count++;
                }

                p.setupGridView(p.gDataView, dr["headerlist"].ToString(), dr["fieldlist"].ToString(), dr["widthlist"].ToString(), dr["alignlist"].ToString(), dr["typelist"].ToString(), dr["pk"].ToString(), dr["autokey"].ToString()
                       , dr["lookupname"].ToString(), dr["lookupview"].ToString(), dr["lookupkey"].ToString(), dr["lookupvalue"].ToString()
                       );
                p.setValue("InsertState", "1");
            }


        }


        class LabelColumn : ITemplate
        {
            public string _label = "label";
            public string _fieldname = "field";
            public DataTable _lookupview = null;
            public string _lookupkey = "";
            public string _lookupvalue = "";
            public bool _password = false;

            public LabelColumn(string name, string fieldname, DataTable lookupview, string lookupkey, string lookupvalue, bool password = false)
            {
                _label = name;
                _fieldname = fieldname;
                _lookupview = lookupview;
                _lookupvalue = lookupvalue;
                _lookupkey = lookupkey;
                _password = password;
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

                if (_lookupview != null)
                {
                    try
                    {
                        DataRow[] dts = _lookupview.Select(_lookupkey + "='" + data + "'");
                        if (dts.Length > 0)
                        {
                            l.Text = dts[0][_lookupvalue].ToString();
                        }
                        else
                        {
                            l.Text = data;
                        }
                    }
                    catch
                    {

                    }
                }
                else if (_password)
                {
                    string output = "";
                    for (int i = 0; i < data.Length; i++)
                    {
                        output += "*";
                    }
                    l.Text = output;
                }
                else
                    l.Text = data;
            }
        }

        class TextboxColumn : ITemplate
        {
            public string _label = "label";
            public string _fieldname = "field";
            public bool _password = false;
            public TextboxColumn(string name, string fieldname, bool password)
            {
                _label = name;
                _fieldname = fieldname;
                _password = password;
            }

            public void InstantiateIn(System.Web.UI.Control container)
            {
                TextBox lb = new TextBox();
                lb.ID = _label;
                lb.DataBinding += new EventHandler(default_DataBinding);
                container.Controls.Add(lb);
            }

            private void default_DataBinding(object sender, EventArgs e)
            {
                TextBox l = (TextBox)sender;
                GridViewRow row = (GridViewRow)l.NamingContainer;
                l.Text = DataBinder.Eval(row.DataItem, _fieldname).ToString();
                if(_password)
                {
                    l.Text = MyFunction.Decrypt(l.Text);
                }
            }
        }

        class LookupColumn : ITemplate
        {
            public string _label = "label";
            public string _fieldname = "field";
            public DataTable _lookupview = null;
            public string _lookupkey = "";
            public string _lookupvalue = "";


            public LookupColumn(string name, string fieldname, DataTable lookupview, string lookupkey, string lookupvalue)
            {
                _label = name;
                _fieldname = fieldname;
                _lookupview = lookupview.Copy();
                _lookupvalue = lookupvalue;
                _lookupkey = lookupkey;

                DataRow dr = _lookupview.NewRow();
                dr[lookupvalue] = "";
                if (_lookupview.Columns[lookupkey].DataType.ToString() == "System.String")
                    dr[lookupkey] = "0";
                else
                    dr[lookupkey] = 0;

                _lookupview.Rows.InsertAt(dr, 0);
            }

            public void InstantiateIn(System.Web.UI.Control container)
            {
                DropDownList lb = new DropDownList();
                lb.ID = _label;
                lb.DataTextField = _lookupvalue;
                lb.DataValueField = _lookupkey;

                container.Controls.Add(lb);
                lb.DataSource = _lookupview;
                lb.DataBind();

                lb.DataBinding += new EventHandler(default_DataBinding);


            }

            private void default_DataBinding(object sender, EventArgs e)
            {
                DropDownList l = (DropDownList)sender;
                GridViewRow row = (GridViewRow)l.NamingContainer;
                try
                {

                    string data = DataBinder.Eval(row.DataItem, _fieldname).ToString();
                    if (l.Items.FindByValue(data) != null)
                        l.SelectedValue = data;
                }
                catch
                {

                }


            }
        }


        protected void gDataView_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gDataView.EditIndex = e.NewEditIndex;
            gDataView.DataBind();
            setValue("SelecetdRowIndex", e.NewEditIndex);
            setValue("InsertState", "0");
        }

        protected void gDataView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            //int id = Convert.ToInt32(gDataView.DataKeys[e.RowIndex].Value.ToString());


            DataRow dr = getRow();
            DataTable dt = getTable("dataview_source");
            //DataView dv = dt.DefaultView;
            //dv.Sort = getSort(gDataView.ID);
            //DataTable sortedDT = dv.ToTable();
            //string id = sortedDT.Rows[e.RowIndex][dr["pk"].ToString()].ToString();
            string id = gDataView.DataKeys[e.RowIndex].Value.ToString();
            string fieldlist = dr["fieldlist"].ToString();

            string[] fields = fieldlist.Split(',');

            DataRow[] dts = dt.Select(dr["pk"].ToString() + "='" + id.ToString() + "'");

            if (dts.Length > 0)
            {


                Database db = new Database();
                dts[0]["Status"] = "D";
                dts[0].AcceptChanges();

                db.Update(dts[0], dr["masterview"].ToString(), "", dr["pk"].ToString(), dr["pk"].ToString());
                //db.Delete(dts[0], dr["masterview"].ToString(),  dr["pk"].ToString());

                //dts[0].Delete();
                //dt.AcceptChanges();
                string[] roles = Authorize.getRole(Authorize.getLogin());
                string filter = "";
                //if (Authorize.checkRole(roles, new string[] { "Admin" }))
                //{ }
                //else
                //{
                //    if (dr["RequiredRoles"].ToString().Contains("BU") && Authorize.checkRole(roles, new string[] { "BU Compliance" }))
                //        filter += dr["BUFilter"].ToString().Replace("{BU}", Authorize.getBU(Authorize.getLogin()));



                //    if (dr["RequiredRoles"].ToString().Contains("Company") && Authorize.checkRole(roles, new string[] { "Focal point Company" }))
                //    {
                //        if (filter != "") filter += " OR ";
                //        filter += dr["CompanyFilter"].ToString().Replace("{Company}", Authorize.getCompany(Authorize.getLogin()));
                //    }
                //}

                if (filter != "") filter = "and (" + filter + ")";

                string sql = string.Format("select * from {0} where Status!='D' {1}", dr["masterview"].ToString(), filter);
                //string sql = string.Format("select * from {0} where 1=1 and Status!='D'", dr["masterview"].ToString());
                dt = db.DoGetQuery(sql);

                modifyData(dt, dr["fieldlist"].ToString(), dr["grouplist"].ToString(), dr["typelist"].ToString());
                setTable("dataview_source", dt, true);

            }

            setupGridView(gDataView, dr["headerlist"].ToString(), dr["fieldlist"].ToString(), dr["widthlist"].ToString(), dr["alignlist"].ToString(), dr["typelist"].ToString(), dr["pk"].ToString(), dr["autokey"].ToString()
                       , dr["lookupname"].ToString(), dr["lookupview"].ToString(), dr["lookupkey"].ToString(), dr["lookupvalue"].ToString()
                       );

        }

        protected void gDataView_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {

            if (getValue("InsertState").ToString() == "1")
            {
                DataRow dr = getRow();
                DataTable dt = getTable("dataview_source");
                DataView dv = dt.DefaultView;
                dv.Sort = getSort(gDataView.ID);
                DataTable sortedDT = dv.ToTable();
                string id = sortedDT.Rows[e.RowIndex][dr["pk"].ToString()].ToString();


                DataRow[] dts = dt.Select(dr["pk"].ToString() + "='" + id.ToString() + "'");

                if (dts.Length > 0)
                {
                    dts[0].Delete();
                    dt.AcceptChanges();
                }
            }
            gDataView.EditIndex = -1;
            gDataView.DataBind();
            setValue("SelecetdRowIndex", -1);
            setValue("InsertState", "0");
        }

        protected void gDataView_RowUpdating1(object sender, GridViewUpdateEventArgs e)
        {



            DataRow dr = getRow();
            DataTable dt = getTable("dataview_source");

            //DataView dv = dt.DefaultView;
            //dv.Sort = getSort(gDataView.ID);
            //DataTable sortedDT = dv.ToTable();
            //string id = sortedDT.Rows[e.RowIndex][dr["pk"].ToString()].ToString();
            string id = gDataView.DataKeys[e.RowIndex].Value.ToString();
            string fieldlist = dr["fieldlist"].ToString();

            string[] fields = fieldlist.Split(',');

            DataRow[] dts = dt.Select(dr["pk"].ToString() + "='" + id.ToString() + "'");

            if (dts.Length > 0)
            {
                int count = 0;
                foreach (string field in fields)
                {
                    GridViewRow row = gDataView.Rows[e.RowIndex];
                    string field_value = "";
                    Control c = row.FindControl("edit_" + field);

                    if (c != null)
                    {
                        string fval = ((TextBox)row.FindControl("edit_" + field)).Text;
                        if (field == "Password") field_value = MyFunction.Encrypt(fval);
                        else field_value = fval;
                    }

                    c = row.FindControl("lookup_" + field);

                    if (c != null)
                    {
                        field_value = ((DropDownList)row.FindControl("lookup_" + field)).SelectedValue;
                    }

                    dts[0][field] = field_value;

                    count++;
                }
                dts[0].AcceptChanges();

                Database db = new Database();
                if (getValue("InsertState").ToString() == "0")
                {
                    if (dts[0].Table.Columns.Contains("ModifyDate"))
                        dts[0]["ModifyDate"] = DateTime.Now;
                    if (dts[0].Table.Columns.Contains("ModifyBy"))
                        dts[0]["ModifyBy"] = Authorize.getLogin();
                    dts[0].AcceptChanges();

                    db.Update(dts[0], dr["masterview"].ToString(), "", dr["pk"].ToString(), dr["pk"].ToString());
                }
                else
                {
                    if (dts[0].Table.Columns.Contains("ModifyDate"))
                        dts[0]["ModifyDate"] = DateTime.Now;
                    if (dts[0].Table.Columns.Contains("CreateDate"))
                        dts[0]["CreateDate"] = DateTime.Now;
                    if (dts[0].Table.Columns.Contains("CreateBy"))
                        dts[0]["CreateBy"] = Authorize.getLogin();
                    if (dts[0].Table.Columns.Contains("ModifyBy"))
                        dts[0]["ModifyBy"] = Authorize.getLogin();
                    dts[0].AcceptChanges();

                    int idx = db.Insert(dts[0], dr["masterview"].ToString(), "", dr["autokey"].ToString() != "" ? dr["pk"].ToString() : "", dr["autokey"].ToString() != "");
                    if (dr["autokey"].ToString() != "")
                    {
                        dts[0][dr["autokey"].ToString()] = idx;
                        dts[0].AcceptChanges();
                    }
                }


            }


            setValue("InsertState", "0");
            gDataView.EditIndex = -1;
            setupGridView(gDataView, dr["headerlist"].ToString(), dr["fieldlist"].ToString(), dr["widthlist"].ToString(), dr["alignlist"].ToString(), dr["typelist"].ToString(), dr["pk"].ToString(), dr["autokey"].ToString()
                       , dr["lookupname"].ToString(), dr["lookupview"].ToString(), dr["lookupkey"].ToString(), dr["lookupvalue"].ToString()
                       );
        }


    }
}