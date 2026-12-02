<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Export.aspx.cs" Inherits="RequestSafety.Export" PageName="dataview" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .table th{
            text-align:center;
        }
        .table th a{
            display:inline-block;
        }
        .collapse-row{
            cursor:pointer;
        }
    </style>
    <script>
        function collapse() {
            $('.collapse-row').click(function () {
                var mode = 'up';
                if ($(this).find('i').hasClass('fa-caret-down'))
                {
                    $(this).find('i').removeClass('fa-caret-down');
                    $(this).find('i').addClass('fa-caret-up');
                }
                else
                {
                    $(this).find('i').removeClass('fa-caret-up');
                    $(this).find('i').addClass('fa-caret-down');
                    mode = 'down';
                }
                var lv = '';
                if ($(this).hasClass('collapse0')) lv = 'tr.collapse0';
                if ($(this).hasClass('collapse1')) lv = 'tr.collapse0,tr.collapse1';
                if ($(this).hasClass('collapse2')) lv = 'tr.collapse0,tr.collapse1,tr.collapse2';
                if ($(this).hasClass('collapse3')) lv = 'tr.collapse0,tr.collapse1,tr.collapse2,tr.collapse3';
                if ($(this).hasClass('collapse4')) lv = 'tr.collapse0,tr.collapse1,tr.collapse2,tr.collapse3,tr.collapse4';
                if ($(this).hasClass('collapse5')) lv = 'tr.collapse0,tr.collapse1,tr.collapse2,tr.collapse3,tr.collapse4,tr.collapse5';
                if ($(this).hasClass('collapse6')) lv = 'tr.collapse0,tr.collapse1,tr.collapse2,tr.collapse3,tr.collapse4,tr.collapse5,tr.collapse6';

                if(mode=='up')
                    $(this).nextUntil(lv + ',tr.paging').hide();
                else
                    $(this).nextUntil(lv + ',tr.paging').show();
            });
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
             <div id="wrapper">
                <div id="main-wrapper" class="col-lg-12 pull-left">
                    <div class="container">
                        <div class="row mb-1">
                            <div class="col-lg-12">
                                <h3><asp:Label ID="lblTopic" runat="server" Text="Label"></asp:Label></h3>
                            </div>
                        </div>
                        <br />
                         <div class="row mb-1">
                             <div class="col-lg-2">
                                <asp:Label ID="Label1" runat="server" Text="วันที่อบรม"></asp:Label>
                            </div>
                            <div class="col-lg-2">
                                <asp:TextBox runat="server" ID="txt_StartDate" CssClass="form-control datepicker" Text=""  data-provide="datepicker" data-date-language="th-th" autocomplete="off" />
                            </div>
                             <div class="col-lg-1" style="text-align:center;">
                                <asp:Label ID="Label2" runat="server" Text="ถึง"></asp:Label>
                            </div>
                             <div class="col-lg-2">
                                 <asp:TextBox runat="server" ID="txt_StopDate"  CssClass="form-control datepicker" Text="" data-provide="datepicker" data-date-language="th-th" autocomplete="off"  />
                             </div>
                             <div class="col-lg-5" style="text-align:left;">
                                  <asp:Button Text="Search" type="button" ID="btnSearch" CssClass="btn btn-success" Width="100px" OnClick="btnSearch_Click" runat="server" />
                                 <asp:Button Text="Export xlsx" type="button" ID="btnExport" CssClass="btn btn-success" Width="100px" OnClick="btnExport_Click" runat="server" />
                                 <asp:Button Text="Export Pdf" type="button" ID="btnExportPdf" CssClass="btn btn-success" Width="100px" OnClick="btnExportPdf_Click" runat="server" />
                             </div>
                        </div>
                        <br />
                        <div id="worklist" class="row mb-1" >
                            <div class="col-12">
		                        <div class="table-responsive">
                                    <asp:GridView runat="server" ID="gDataView" AutoGenerateColumns="false"
				                        AllowPaging="true" AllowSorting="True"  PageSize="10" RowStyle-Wrap="false" ShowHeaderWhenEmpty="true" OnRowDataBound="gDataView_RowDataBound"
				                        CssClass="table table-hover table-striped  table-bordered table-condensed header-center" EmptyDataRowStyle-HorizontalAlign="Center" OnPageIndexChanging="gDataView_PageIndexChanging"
                                         OnSorting="gDataView_Sorting" 
                                        >
				                        <PagerStyle CssClass="paging" />
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                     </div>
                </div>
                </div>
             <script>
        $("#menu3").addClass("hilight");
    </script>
              </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
