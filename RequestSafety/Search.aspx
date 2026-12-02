<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Search.aspx.cs" Inherits="RequestSafety.Search"  pagename="search"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <div id="wrapper">
                <div id="main-wrapper" class="col-lg-12 pull-left">
                    <div class="container">
                         <img src="Content/images/ptt-tank-logo.jpg" style="width:170px"/><br /><br />
     <div class="row">
        <div class="col-lg-12">
            <h3>Search</h3>
        </div>
         <br />
         <br />
        <div class="row" style="width:100%;padding-bottom:10px;margin-left:20px;">
            <div class="col-lg-9" > <div style="width:40px;display:inline-block" class="lbl_TH">ค้นหา</div>
                <asp:DropDownList runat="server" ID="ddl_filter" Width="200px" CssClass="custom-select" >
                                <asp:ListItem Text="ทั้งหมด" Value="" />
                                    <asp:ListItem Text="ชื่อ-นามสกุล" Value="TraineeName" />
                                    <asp:ListItem Text="ชื่อบริษัท" Value="CompanyName" />
                                    <asp:ListItem Text="เลขที่บัตรประชาชน" Value="TraineeDocument" />
                                    <asp:ListItem Text="สถานะ" Value="Status" />
                                   
                                </asp:DropDownList>
                                      <asp:TextBox runat="server" ID="txt_Keyword" CssClass="form-control" style="display:inline-block" Width="60%"  Text="" />
                                </div>
            <div class="col-lg-3" style="text-align:right" >
                                    <asp:Button Text="Search" type="button" ID="btnSearch" CssClass="btn btn-success" Width="100px" OnClick="btnSearch_Click" runat="server" />
                                 <asp:Button Text="Export" type="button" ID="btnExport" CssClass="btn btn-success" Width="100px" OnClick="btnExport_Click" runat="server" />
                                </div>
        </div>
    </div>
    <br />
      <div id="worklist" class="row mb-1" >
                            <div class="col-12">
		                        <div class="table-responsive">
			                        <asp:GridView runat="server" ID="gvWorklist" AutoGenerateColumns="false"
				                        AllowPaging="true" PageSize="10" RowStyle-Wrap="false" ShowHeaderWhenEmpty="true" OnRowDataBound="gvWorklist_RowDataBound"
				                        CssClass="table table-hover table-striped  table-bordered table-condensed header-center" EmptyDataRowStyle-HorizontalAlign="Center" OnPageIndexChanging="gvWorklist_PageIndexChanging">
				                        <Columns>

					                    
                                          
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
						                        <HeaderTemplate>
							                        <div class="lbl_TH" style="text-align: center; padding: 0px 0; min-width: 120px;">
								                        <span>เลขที่เอกสาร<br/>(Request No.)</span><br />
                                                        <asp:TextBox runat="server" ID="txt_RequestNo2" Width="95%" MaxLength="20" CssClass="form-control textfilter" ></asp:TextBox>
							                        </div>
						                        </HeaderTemplate>
						                        <ItemTemplate>
                                                    <%--<asp:Label ID="lbl_RequestNo" Text='<%# Eval("RequestNo") %>' runat="server" CssClass="lbl_TH"></asp:Label>--%>
                                                    <%-- <a href='LawUpdate.aspx?pid=<%# Eval("WorkflowNo") %>'><%# Eval("RequestNo") %> </a>--%>
							                         <a href='Request.aspx?i=<%# Eval("id") %>'><%# Eval("DocNo") %> </a>
						                        </ItemTemplate>
					                        </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left">
						                        <HeaderTemplate>
							                        <div class="lbl_TH" style="text-align: center; padding: 0px 0; min-width: 120px;">
								                        <span>ชื่อผู้ขอเข้ารับอบรม<br/>(Training Name.)</span><br />
                                                        <asp:TextBox runat="server" ID="txt_TraineeName" Width="95%" MaxLength="20" CssClass="form-control textfilter" ></asp:TextBox>
							                        </div>
						                        </HeaderTemplate>
						                        <ItemTemplate>
                                                    <asp:Label ID="lbl_MainLawCategory" Text='<%# Eval("TraineeName") %>' runat="server" CssClass="lbl_TH"></asp:Label>
                                                    <%-- <a href='LawUpdate.aspx?pid=<%# Eval("WorkflowNo") %>'><%# Eval("RequestNo") %> </a>--%>
							                        
						                        </ItemTemplate>
					                        </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left">
						                        <HeaderTemplate>
							                        <div class="lbl_TH" style="text-align: center; padding: 0px 0; min-width: 120px;">
								                        <span>ประเภทคำร้อง<br/>(Types of Request)</span><br />
                                                        <asp:TextBox runat="server" ID="txt_NameOfLaw" Width="95%" MaxLength="20" CssClass="form-control textfilter" ></asp:TextBox>
							                        </div>
						                        </HeaderTemplate>
						                        <ItemTemplate>
                                                      <asp:Label ID="lbl_NameOfLaw" Text='<%# Eval("RequestTypeName") %>' runat="server" CssClass="lbl_TH"></asp:Label>
						                        </ItemTemplate>
					                        </asp:TemplateField>

                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
						                        <HeaderTemplate>
							                        <div class="lbl_TH" style="text-align: center; padding: 0px 0; min-width: 120px;">
								                        <span>สถานะ<br />Status</span><br />
                                                        <asp:TextBox runat="server" ID="txt_ActivityName" Width="95%" MaxLength="50" CssClass="form-control textfilter"></asp:TextBox>
							                        </div>
						                        </HeaderTemplate>
						                        <ItemTemplate>
							                        <asp:Label ID="lbl_ActivityName" Text='<%# Eval("Status") %>' runat="server" CssClass="lbl_TH"></asp:Label>
						                        </ItemTemplate>
					                        </asp:TemplateField>

                                           

                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left">
						                        <HeaderTemplate>
							                        <div class="lbl_TH" style="text-align: center; padding: 0px 0; min-width: 120px;">
								                        <span>พนักงานบริษัท<br/>(Company's Name.)</span><br />
                                                           <asp:TextBox runat="server" ID="txt_CompanyName" Width="95%" MaxLength="50" CssClass="form-control textfilter"></asp:TextBox>
							                        </div>
						                        </HeaderTemplate>
						                        <ItemTemplate>
							                        <asp:Label ID="lbl_ActionBy" Text='<%# Eval("CompanyName") %>' runat="server" CssClass="lbl_TH"></asp:Label>
						                        </ItemTemplate>
					                        </asp:TemplateField>
					
                                           

                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
						                        <HeaderTemplate>
							                        <div class="lbl_TH" style="text-align: center; padding: 0px 0; min-width: 120px;">
								                        <span>วันที่อบรม<br/>(Trainning Date.)</span><br />
                                                        <asp:TextBox runat="server" ID="txt_AssignDate"  Width="95%" AutoPostBack="true" MaxLength="50" CssClass="form-control" ></asp:TextBox>
							                        </div>
						                        </HeaderTemplate>
						                        <ItemTemplate>
							                        <asp:Label ID="lbl_AssignDate" Text='<%# Eval("AssignDate", "{0:dd/MM/yyyy}") %>' runat="server" CssClass="lbl_TH" ></asp:Label>
						                        </ItemTemplate>
					                        </asp:TemplateField>

                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
						                        <HeaderTemplate>
							                        <div class="lbl_TH" style="text-align: center; padding: 0px 0; min-width: 120px;">
								                        <span>วันที่หมดอายุ<br/>(Expire Date.)</span><br />
                                                        <asp:TextBox runat="server" ID="txt_ExpireDate"  Width="95%" AutoPostBack="true" MaxLength="50" CssClass="form-control" ></asp:TextBox>
							                        </div>
						                        </HeaderTemplate>
						                        <ItemTemplate>
							                        <asp:Label ID="lbl_AssignDate" Text='<%# Eval("ExpireDate", "{0:dd/MM/yyyy}") %>' runat="server" CssClass="lbl_TH"></asp:Label>
						                        </ItemTemplate>
					                        </asp:TemplateField>

				                        </Columns>
				                        <EmptyDataTemplate>
					                        <span class="lbl_TH">No Data.</span>
				                        </EmptyDataTemplate>
				                        <PagerStyle CssClass="pager-container" Wrap="true" />
				                        <PagerSettings Mode="Numeric" PageButtonCount="20" PreviousPageText="previous" NextPageText="next" FirstPageText="<" LastPageText=">" Position="Bottom" />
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
