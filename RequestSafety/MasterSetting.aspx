<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MasterSetting.aspx.cs" Inherits="RequestSafety.MasterSetting" PageName="master"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
                        <div id="worklist" class="row mb-1" >
                            <div class="col-12">
		                        <div class="table-responsive">
                                    <asp:GridView runat="server" ID="gDataView" AutoGenerateColumns="false"
				                        AllowPaging="true" AllowSorting="True"  PageSize="10" RowStyle-Wrap="false" ShowHeaderWhenEmpty="true" OnRowDataBound="gDataView_RowDataBound"
				                        CssClass="table table-hover table-striped  table-bordered table-condensed header-center" EmptyDataRowStyle-HorizontalAlign="Center" OnPageIndexChanging="gDataView_PageIndexChanging"
                                         OnSorting="gDataView_Sorting"
                                         OnRowEditing="gDataView_RowEditing" 
                                         OnRowUpdating="gDataView_RowUpdating1"
                                         OnRowDeleting="gDataView_RowDeleting"
                                         OnRowCancelingEdit="gDataView_RowCancelingEdit">
                                       
				                        <PagerStyle CssClass="paging" />
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                </div>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
</asp:Content>
