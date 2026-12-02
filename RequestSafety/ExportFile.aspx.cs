using AutoPage;
using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RequestSafety
{
    public partial class ExportFile : PageAutomation
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["mode"] == "search")
                search();
            if (Request.QueryString["mode"] == "dataview")
                dataview();
            if (Request.QueryString["mode"] == "dataviewpdf")
                dataviewpdf();
        }


        public void dataview()
        {
            try
            {
                DataRow dr = getRow("dataview");
                string sort = getSort("dataview", "gDataView");
                DataTable dtout = null;
                DataTable dt = getTable("dataview", "dataview_source");

                string fieldlist = dr["fieldlist"].ToString();
                string grouplist = dr["grouplist"].ToString();
                string first = "";
                string[] f = fieldlist.Split(',');
                string[] g = grouplist.Split(',');
                for (int i = 0; i < f.Length; i++)
                {
                    if (!g.Contains(f[i]))
                    {
                        first = f[i];
                        break;
                    }
                }
                dt.Columns[first].ReadOnly = false;
                foreach (DataRow drx in dt.Rows)
                {

                    drx[first] = drx[first].ToString().Replace("&nbsp;", "");
                    drx.AcceptChanges();
                }


                if (dt.Rows.Count > 0)
                    dtout = dt.DefaultView.ToTable().AsEnumerable().CopyToDataTable();
                else
                    dtout = dt.Clone();
                if (sort != "")
                    dtout.DefaultView.Sort = sort;


                ExcelPackage excel = new ExcelPackage();
                var workSheet = excel.Workbook.Worksheets.Add("Export");

                var totalRows = dt.Rows.Count;

                string headers = dr["headerlist"].ToString();
                string fields = dr["fieldlist"].ToString();

                string[] name_list = headers.Split(',');
                string[] field_list = fields.Split(',');
                for (var i = 0; i < name_list.Length; i++)
                {
                    workSheet.Cells[1, i + 1].Value = name_list[i];
                }

                for (var j = 0; j < totalRows; j++)
                {
                    for (var i = 0; i < field_list.Length; i++)
                    {

                        workSheet.Cells[j + 2, i + 1].Value = dtout.Rows[j][field_list[i]].ToString();
                    }
                }
                using (var memoryStream = new MemoryStream())
                {
                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;  filename=Export.xlsx");
                    excel.SaveAs(memoryStream);
                    memoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
            catch (ThreadAbortException exc)
            {
            }
            catch (Exception ex)
            {
            }
        }

        public void dataviewpdf()
        {
            try
            {
                DataRow dr = getRow("dataview");
                string sort = getSort("dataview", "gDataView");
                DataTable dtout = null;
                DataTable dt = getTable("dataview", "dataview_source");

                string fieldlist = dr["fieldlist"].ToString();
                string grouplist = dr["grouplist"].ToString();
                string first = "";
                string[] f = fieldlist.Split(',');
                string[] g = grouplist.Split(',');
                for (int i = 0; i < f.Length; i++)
                {
                    if (!g.Contains(f[i]))
                    {
                        first = f[i];
                        break;
                    }
                }
                dt.Columns[first].ReadOnly = false;
                foreach (DataRow drx in dt.Rows)
                {

                    drx[first] = drx[first].ToString().Replace("&nbsp;", "");
                    drx.AcceptChanges();
                }


                if (dt.Rows.Count > 0)
                    dtout = dt.DefaultView.ToTable().AsEnumerable().CopyToDataTable();
                else
                    dtout = dt.Clone();
                if (sort != "")
                    dtout.DefaultView.Sort = sort;

                // Bold
                BaseFont bf_bold = BaseFont.CreateFont(HttpContext.Current.Server.MapPath("~/fonts/THSarabunNewBold.ttf"), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                iTextSharp.text.Font h1 = new iTextSharp.text.Font(bf_bold, 18);
                iTextSharp.text.Font bold = new iTextSharp.text.Font(bf_bold, 16);
                iTextSharp.text.Font smallBold = new iTextSharp.text.Font(bf_bold, 14);

                // Normal
                BaseFont bf_normal = BaseFont.CreateFont(HttpContext.Current.Server.MapPath("~/fonts/THSarabunNew.ttf"), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                iTextSharp.text.Font normal = new iTextSharp.text.Font(bf_normal, 16);
                iTextSharp.text.Font smallNormal = new iTextSharp.text.Font(bf_normal, 14);

                //ExcelPackage excel = new ExcelPackage();
                //var workSheet = excel.Workbook.Worksheets.Add("Export");

                var totalRows = dt.Rows.Count;

                string headers = dr["headerlist"].ToString();
                string fields = dr["fieldlist"].ToString();

                string[] name_list = headers.Split(',');
                string[] field_list = fields.Split(',');


                PdfPTable table = new PdfPTable(name_list.Length);
                //table.TotalWidth = 530f;
                table.WidthPercentage = 100; //table width to 100per
                //table.SetTotalWidth(new float[] { name_list.Length, iTextSharp.text.PageSize.A4.Rotate().Width - 25 });// width of each column

                table.HorizontalAlignment = 0;
                PdfPCell cell;

                cell = new PdfPCell(new Phrase("รายงานผู้เข้ารับการอบรม", smallNormal));

                cell.Colspan = name_list.Length;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                cell.PaddingBottom = 10;
                table.AddCell(cell);

                for (var i = 0; i < name_list.Length; i++)
                {
                    //workSheet.Cells[1, i + 1].Value = name_list[i];

                    string cellText = name_list[i];

                    cell = new PdfPCell(new Phrase(cellText, smallNormal));
                    cell.BackgroundColor = new BaseColor(System.Drawing.ColorTranslator.FromHtml("#E0E0E0"));
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.AddCell(cell);

                }

                for (var j = 0; j < totalRows; j++)
                {
                    for (var i = 0; i < field_list.Length; i++)
                    {

                        //workSheet.Cells[j + 2, i + 1].Value = dtout.Rows[j][field_list[i]].ToString();

                        string cellText = dtout.Rows[j][field_list[i]].ToString();

                        cell = new PdfPCell(new Phrase(cellText, smallNormal));

                        //Set Color of Alternating row
                        if (j % 2 != 0)
                        {
                            cell.BackgroundColor = new BaseColor(System.Drawing.ColorTranslator.FromHtml("#EEEEEE "));
                        }
                        table.AddCell(cell);
                    }
                }

                //Document pdfDoc = new Document(PageSize.A4, 30, 30, 20, 20);
                Document pdfDoc = new Document(new iTextSharp.text.Rectangle(288f, 144f), 20, 20, 20, 20);
                pdfDoc.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());

                PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
                pdfDoc.Open();
                pdfDoc.Add(table);
                pdfDoc.Close();
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment;" +
                                               "filename=DynamicReport.pdf");
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.Write(pdfDoc);
                Response.End();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void search()
        {
            try
            {
                DataRow dr = getRow("search");
                DataTable dt = getTable("search", "gvWorklist");


                ExcelPackage excel = new ExcelPackage();
                var workSheet = excel.Workbook.Worksheets.Add("Export");

                var totalRows = dt.Rows.Count;

                string[] name_list = { "เลขที่เอกสาร", "ชื่อผู้ขอเข้ารับอบรม", "ประเภทคำร้อง", "สถานะ", "พนักงานบริษัท", "วันที่อบรม", "วันที่หมดอายุ" };
                string[] field_list = { "DocNo", "TraineeName", "RequestTypeName", "Status", "CompanyName", "AssignDate" , "ExpireDate" };
                for (var i = 0; i < name_list.Length; i++)
                {
                    workSheet.Cells[1, i + 1].Value = name_list[i];
                }

                for (var j = 0; j < totalRows; j++)
                {
                    for (var i = 0; i < field_list.Length; i++)
                    {

                        workSheet.Cells[j + 2, i + 1].Value = dt.Rows[j][field_list[i]].ToString();
                    }
                }
                using (var memoryStream = new MemoryStream())
                {
                    Response.Clear();
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;  filename=Export.xlsx");
                    excel.SaveAs(memoryStream);
                    memoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
            catch (ThreadAbortException exc)
            {
            }
            catch (Exception ex)
            {
            }
        }

    }
}