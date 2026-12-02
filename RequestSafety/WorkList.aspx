<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="WorkList.aspx.cs" Inherits="RequestSafety.WorkList" pagename="worklist" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
  
      <script>
        function registersearch()
        {
            $(document).ready(function () {
                $('.textfilter').on('change paste keyup', function (e) {
                    if ($(this).val().length > 1 || $(this).val().length == 0) {
                        var searchtext = $(this).val();
                        clearTimeout(delaytimer);
                        delaytimer = setTimeout(function () {
                            myPostBack('', 'search:' + e.target.id + '=' + searchtext);
                        }, 1000);

                    }
                });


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
                         <img src="Content/images/ptt-tank-logo.jpg" style="width:170px"/><br /><br />
                        <div class="row mb-1">
                            <div class="col-lg-6">
                                <h3>Worklist</h3>
                            </div>
                            <div class="col-lg-6" style="text-align:right">
                                <span>ประเภทงาน</span>
                                <asp:DropDownList runat="server" ID="ddl_Status" Width="200px" CssClass="custom-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_Status_SelectedIndexChanged">
                                    <asp:ListItem Text="งานที่ต้องทำ" Value="My task" />
                                    <asp:ListItem Text="งานที่กำลังดำเนินการ" Value="In process" />
                                    <asp:ListItem Text="งานที่เสร็จแล้ว" Value="Completed" />
                                   
                                </asp:DropDownList>
                            </div>
                        </div>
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
								                        <span>ชื่อผู้ขอเข้ารับอบรม<br/>(Request Training Name.)</span><br />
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
								                        <span>สถานะ<br />Activity Name</span><br />
                                                        <asp:TextBox runat="server" ID="txt_ActivityName" Width="95%" MaxLength="50" CssClass="form-control textfilter"></asp:TextBox>
							                        </div>
						                        </HeaderTemplate>
						                        <ItemTemplate>
							                        <asp:Label ID="lbl_ActivityName" Text='<%# Eval("CurrentActivity") %>' runat="server" CssClass="lbl_TH"></asp:Label>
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
								                        <span>วันที่สร้างเอกสาร<br/>(Create Date.)</span><br />
                                                        <asp:TextBox runat="server" ID="txt_AssignDate"  Width="95%" AutoPostBack="true" MaxLength="50" CssClass="form-control" ></asp:TextBox>
							                        </div>
						                        </HeaderTemplate>
						                        <ItemTemplate>
							                        <asp:Label ID="lbl_AssignDate" Text='<%# Eval("CreateDate") %>' runat="server" CssClass="lbl_TH"></asp:Label>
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
        $("#menu2").addClass("hilight");
    </script>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
