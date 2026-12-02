<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CreateLink.aspx.cs" Inherits="RequestSafety.CreateLink" pagename="createlink"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <style type="text/css">
        .sidebar{
            position:fixed;
            top:100px;
            left:0px;
        }

        .sidebar ul{
            list-style: none;
            padding:5px;
        }
        .sidebar li{
            padding:5px;
        }

         .bg-bu .nav-item:hover, .bg-bu .nav-item:focus, .bg-bu .nav-link:hover, .bg-bu .nav-link:focus {
        background-color: white !important;
            color: #28a745 !important;
        }

        .bg-bu .nav-item > a.active {
            color: #28a745 !important;
            font-weight: bold;
        }
        .bg-law{
            background-color:#878785;
        }

       
        .header-topic{
                 font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif, "Apple Color Emoji", "Segoe UI Emoji", "Segoe UI Symbol";
                     font-weight: bold;
        }

        .btn.gray{
            background-color:#D4D4D4;
            color:#878785;
            border: 1px solid #878785;
        }

        .custom-combobox {
            position: relative !important;
            display: inline-block !important;
            width: 100% !important;
        }

        .custom-combobox-toggle {
            position: absolute !important;
            top: 0 !important;
            bottom: 0 !important;
            margin-left: -34px !important;
            padding: 0 !important;
        }

        .custom-combobox-input {
            margin: 0 !important;
            padding: 5px 10px !important;
            width: 100% !important;
        }

        .ui-state-default,
        .ui-widget-content .ui-state-default,
        .ui-widget-header .ui-state-default {
            background: #ffffff !important;
            font-weight: normal;
            color: #555555;
        }

        show-tab {
            display: block !important;
        }

        hide-tab {
            display: none !important;
        }

        .displaynone {
            display: none !important;
        }

        label {
            display: inline !important;
        }

        .state-name-lable {
            font-weight: bold;
            text-align: right;
        }

        .divWaiting{
   
        position: absolute;
        background-color: #FAFAFA;
        z-index: 2147483647 !important;
        opacity: 0.8;
        overflow: hidden;
        text-align: center; top: 0; left: 0;
        height: 100%;
        width: 100%;
        padding-top:20%;
        transition: 0.1s opacity;
        } 

        .bupanel{
            padding:10px;
        }

        body {
    opacity: 1;
    transition: 0.1s opacity;
        }
        body.fade-out {
            opacity: 0;
            transition: none;
        }
    </style>
    <script type="text/javascript">
        var addtopping = 0;

         function fScroll(val)
            {
                 var hidScroll = document.getElementById('<%=hidScroll.ClientID %>');
                 var elem = document.getElementById('main-wrapper');
                 if (elem !== null) {

                     hidScroll.value = elem.scrollTop;
                     //console.info(hidScroll.value);
                 }
               
            }

        function fScrollMove()
            {
                var hidScroll = document.getElementById('<%=hidScroll.ClientID %>');
          
                var elem = document.getElementById('main-wrapper');
                if (elem !== null && hidScroll.value!='') {
                    elem.scrollTop = hidScroll.value;
                   //alert('main ' + hidScroll.value);
                }
                $('body').removeClass('fade-out');
        }

        function alertandfocus(message,controlname)
        {
            if (Page_IsValid == false)
            {
                alert(message); focusitem(controlname);
            }
            
        }

        function SummaryFocus() {
            //Page_ClientValidate();
            if (Page_IsValid == false) {
                for (var i in Page_Validators) {
                    try {
                        var control = document.getElementById(Page_Validators[i].controltovalidate);
                        
                        if (!Page_Validators[i].isvalid) {
                            focusitem(Page_Validators[i].controltovalidate);
                            break;
                        } // no need to remove ErrorControl if valid
                    } catch (e) { }
                }
                
            }
           
        }
        
        //initMCE();

        <%--function initComboBox() {
            $(<%=ddl_NameOfTheAct.ClientID %>)[0].combobox();
        }--%>
        //initComboBox();
        var scrollTop;
        $(document).ready(function () {
            fScrollMove();
          
        });
       
        var validFilesTypes = ["bmp", "gif", "png", "jpg", "jpeg", "doc", "docx", "xls", "xlsx", "xlsm", "ppt", "pptx", "pdf"];

    
  
        function scrolltop(element)
        {
            try {
                
                if (element != '') {
                    var element = document.getElementById(element);

                    element.scrollIntoView();
                    document.getElementById('main-wrapper').scrollTop -= 50;
                    
                    
                }
                else {
                    $("#main-wrapper").animate({
                        scrollTop: 0
                    }, 200);

                }


            }
            catch (err) {
            }
        }

        function focusitem(element) {
            try {

                if (element != '') {
                    var element = document.getElementById(element);
                    element.scrollIntoView();
                    document.getElementById('main-wrapper').scrollTop -= 50;
                    element.focus();
                    

                }
                

            }
            catch (err) {
            }
        }

        var OwnerExpand = "";

        function autocollapse()
        {
            
                var allclass = OwnerExpand.split(".");

                for (i = 0; i < allclass.length; i++) {
                    if (allclass[i] != "") {
                        $('.' + allclass[i]).show();
                        $('.i' + allclass[i]).attr('class', 'fas fa-caret-up i'+ allclass[i]);
                    }
                }
            
        }

        function confirmbox(msg)
        {
            var div = $("<div>" + msg + "</div>");
            div.dialog({
                title: "Confirm",
                buttons: [
                            {
                                text: "Yes",
                                click: function () {
                                    __doPostBack('', 'confirmok');
                                }
                            },
                            {
                                text: "No",
                                click: function () {
                                    
                                    div.dialog("close");
                                    __doPostBack('', 'confirmcancel');
                                }
                            }
                ]
            });
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <script>
        
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(BeginRequestHandler);
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);

        function BeginRequestHandler(sender, args) {
            var elem = document.getElementById('main-wrapper');
            if (elem !== null) {
               
                scrollTop = elem.scrollTop;
                //alert('updatepanel ' + scrollTop);
               
            }
        }

        function EndRequestHandler(sender, args) {
           
            var elem = document.getElementById('main-wrapper');
            if (elem !== null) {
                elem.scrollTop = scrollTop-100;
                //alert('updatepanel ' + (scrollTop - 100));
            }
        }
        function clearallcheck(s) {
            if (!$(s).prop('checked'))
            {
                $('.allcompanycheck').each(function () {
                    $(this).children().first().prop('checked', false);

                });
            }
        }

        function checkallcompany(s) {
            if($(s).prop('checked'))
            {
                $('.companycheck').each(function () {
                    $(this).children().first().prop('checked', true);

                });

            }
            else
            {
                $('.companycheck').each(function () {
                    $(this).children().first().prop('checked', false);

                });
            }

        }
    </script>
    <asp:UpdatePanel ID="upContent" runat="server" UpdateMode="Always" >
        <ContentTemplate>
             <asp:HiddenField ID="hidScroll" runat="server" />
            
            <div id="wrapper">
                <div id="main-wrapper" class="col-lg-12 pull-left" onscroll="fScroll(this);">
                    <div id="scrollpage" class="container">

                        <img src="Content/images/ptt-tank-logo.jpg" style="width:170px"/><br /><br />
                        <div class="row mb-1">
                            <div class="col-lg-6">
                                <h3>ใบคำร้องขออบรมและขอบัตรผ่าน <span class="toggle-button" style="display: inline-block; cursor: pointer; display: none"
                                    data-toggle="tooltip" data-placement="right" title="Click to toggle sidebar"><i class="fa fa-question-circle-o"></i>
                                </span></h3>
                                <div class="alert alert-danger alert-dismissible" id="alertRequiredField" role="alert" style="display: none;">
                                    <strong class="alert-heading">Oops!</strong>
                                    <span>Please fill all Required fields.</span>
                                    <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                            </div>
                            <div class="col-lg-6" style="text-align:right">
                                
                                <asp:Label ID="lblActivityName" Text="" CssClass="state-name-lable" runat="server" /></label>
                            </div>
                        </div>
                        <asp:Panel ID="pnlOwner" runat="server">
                          <div class="card mb-4">
                                <div class="card-header bg-law" id="headingZero">
                                    <h5 class="mb-0">
                                        <%--<a href="#collapseOne" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">Law Update</a>--%>
                                        <asp:LinkButton ID="lbn_Collapse_Owner" runat="server" CssClass="fas fa-caret-up" > <span class="header-topic">ข้อมูลเอกสาร (Document Information)</span></asp:LinkButton>
                                    </h5>
                                </div>
                                <div id="collapseOwner" class="collapse show" aria-labelledby="headingZero" data-parent="#accordion" runat="server">
                                    <asp:Panel runat="server" ID="Panel2" CssClass="card-body">
                                         
                                        <div class="row mb-1">
                                            <div class="col-lg-2">
                                                <asp:Label ID="Label3" Text="ผู้ควบคุมงาน<br/>(Foreman.)" CssClass="lbl_TH" runat="server" /></label>
                                            </div>
                                            <div class="col-lg-4">
                                                <asp:TextBox runat="server" ID="txt_OwnerName" CssClass="form-control" Text=""  Enabled="false" />
                                            </div>
                                             <div class="col-lg-2">
                                               <asp:Label ID="Label15" Text="หน่วยงาน<br/>(Unit.)" CssClass="lbl_TH" runat="server" /></label>
                                            </div>
                                            <div class="col-lg-4">
                                               
                                              <asp:TextBox runat="server" ID="txt_Unit" CssClass="form-control" Text=""  Enabled="false" />
                                            </div>
                                        </div>
                                        
                                     </asp:Panel>
                                </div>
                        </asp:Panel>

                        <asp:Panel ID="pnlCreate" runat="server">
                          <div class="card mb-4">
                                <div class="card-header bg-law" id="headingOne">
                                    <h5 class="mb-0">
                                        <%--<a href="#collapseOne" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">Law Update</a>--%>
                                        <asp:LinkButton ID="lbn_Collapse_Create" runat="server" CssClass="fas fa-caret-up" > <span class="header-topic">ข้อมูลผู้ขออบรม (Trainee Information)</span></asp:LinkButton>
                                    </h5>
                                </div>
                                <div id="collapseCreate" class="collapse show" aria-labelledby="headingOne" data-parent="#accordion" runat="server">
                                    <asp:Panel runat="server" ID="pnlCreateIn" CssClass="card-body">
                                         <div class="row mb-1">
                                            <div class="col-lg-2">
                                                <asp:Label ID="lbl_RequestName" Text="ชื่อผู้ขอเข้ารับอบรม<br/>(Request Training Name.)" CssClass="lbl_TH" runat="server" /><span class="text-red">*</span></label>
                                            </div>
                                            <div class="col-lg-4">
                                                <asp:TextBox runat="server" ID="txt_RequestName" CssClass="form-control" Text=""  />
                                            </div>
                                            <div class="col-lg-2">
                                                <asp:Label Text="ประเภทคำร้อง<br/>(Types of Request)" ID="lbl_TypeofRegular" runat="server" CssClass="lbl_TH" /><span class="text-red">*</span>
                                            </div>
                                            <div class="col-lg-4">
                                                <asp:DropDownList runat="server" ID="ddl_TypeOfRequest" CssClass=" custom-select" >
                                                    <%--<asp:ListItem Text="Choose..." Value="" />
                                                    <asp:ListItem Text="Law & Regulations" />
                                                    <asp:ListItem Text="Public Commitment" />
                                                    <asp:ListItem Text="Financial Policies & Procedures" />
                                                    <asp:ListItem Text="Operational Policies & Procedures" />
                                                    <asp:ListItem Text="Business Conduct Standards" />
                                                    <asp:ListItem Text="Contract & Commitment" />--%>
                                                </asp:DropDownList>

                                              
                                            </div>
                                        </div>

                                        <div class="row mb-1">
                                            <div class="col-lg-2">
                                                <asp:Label ID="lbl_EMail" Text="อีเมล์<br/>(E-Mail.)" CssClass="lbl_TH" runat="server" /><span class="text-red">*</span></label>
                                            </div>
                                            <div class="col-lg-4">
                                                <asp:TextBox runat="server" ID="txt_EMail" CssClass="form-control" Text=""  />
                                            </div>
                                            <div class="col-lg-2">
                                                <asp:Label Text="หมายเลขโทรศัพท์<br/>(Tel.)" ID="lbl_Phone" runat="server" CssClass="lbl_TH" /><span class="text-red">*</span>
                                            </div>
                                            <div class="col-lg-4">
                                               <asp:TextBox runat="server" ID="txt_Phone" CssClass="form-control" Text=""  />

                                              
                                            </div>
                                        </div>
                                        <div class="row mb-1">
                                            <div class="col-lg-2">
                                                <asp:Label ID="lbl_Objective" Text="วัตถุประสงค์ในการขออบรม<br/>(Objective)" CssClass="lbl_TH" runat="server" /><span class="text-red">*</span></label>
                                            </div>
                                            <div class="col-lg-10">
                                                <asp:TextBox runat="server" ID="txt_Objective" CssClass="form-control" Text="" TextMode="MultiLine" />
                                                
                                            </div>
                                        </div>
                                     </asp:Panel>
                                </div>
                        </asp:Panel>

                    
                        <asp:Panel ID="pnlAction" runat="server" >
                            <div class="card mb-4">
	                            <div class="card-header bg-law" id="headingHistory">
		                            <h5 class="mb-0" style="color:white">
			                            <%--<a href="#collapseOne" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">การดำเนินการ</a>--%>
                                        <asp:LinkButton ID="lbn_TrnHistory" runat="server" CssClass="fas fa-caret-up" > <span class="header-topic">การดำเนินการ (Action)</span></asp:LinkButton>
		                            </h5>
	                            </div>

	                            <div id="collapseHistory" runat="server" class="collapse show" aria-labelledby="headingHistory" data-parent="#accordion">
		                            <asp:Panel runat="server" ID="div_TrxHistory" CssClass="card-body">


                                        <asp:Panel runat="server" ID="pnlCreateNew" CssClass="row justify-content-center mb-1 mt-3">
                                            <asp:Button Text="ส่งให้ผู้ขอ" type="button" ID="btnCreateSubmit" CssClass="btn btn-success" Width="180px" OnClick="btnCreateSubmit_Click" runat="server" />
                                        </asp:Panel>
                                        

                                  
                                </asp:Panel>
                                </div>
                            </div>
                        </asp:Panel>
                    
                    
                    
                    </div>

                    </div>
                </div>

             </div>
              
        </ContentTemplate>
    <Triggers>
       <%-- <asp:PostBackTrigger ControlID="btn_AttachFile_OK"  />
        <asp:AsyncPostBackTrigger ControlID="btn_ProcessData" />--%>
    </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="10" 

        runat="server" AssociatedUpdatePanelID="upContent">
        <ProgressTemplate>
          <div class="divWaiting">            
	        <%--<asp:Label ID="lblWait" runat="server" 

	        Text=" Please wait... " />--%>
	        <%--<asp:Image ID="imgWait" runat="server" 

	        ImageAlign="Middle" ImageUrl="~/Images/10.gif" />--%>
          </div>
        </ProgressTemplate>
        </asp:UpdateProgress>
</asp:Content>
