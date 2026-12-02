<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Request.aspx.cs" Inherits="RequestSafety.Request" pagename="request" %>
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
        var hidScroll = 0;

         function fScroll(val)
            {
                 hidScroll = document.getElementById('<%=hidScroll.ClientID %>');
                 var elem = document.getElementById('main-wrapper');
                 if (elem !== null) {

                     hidScroll.value = elem.scrollTop;
                     //console.info(hidScroll.value);
                 }
               
            }

        function fScrollMove()
            {
               hidScroll = document.getElementById('<%=hidScroll.ClientID %>');
          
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
    <script src="Scripts/pdfmake.min.js"></script>
    <script src="Scripts/vfs_fonts.js"></script>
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
                            <div class="col-lg-4" style="text-align:right">
                                <asp:Panel ID="pnlSave" runat="server" Visible="false">
                                    <asp:Label ID="lblSave" runat="server" Text="รายการที่บันทึกไว้"></asp:Label>
                                    <asp:DropDownList ID="ddl_Save" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_Save_SelectedIndexChanged"></asp:DropDownList>
                                    <asp:Button Text="สร้าง" type="button" ID="btnCreate" CssClass="btn btn-success" Width="80px" OnClick="btnCreate_Click" runat="server" />
                                </asp:Panel>
                                
                            </div>
                            <div class="col-lg-2" style="text-align:right">
                               
                                <asp:Label ID="lblActivityName" Text="" CssClass="state-name-lable" runat="server"></asp:Label>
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
                                                <asp:Label ID="lbl_RequestNo" Text="เลขที่เอกสาร<br/>(Request No.)" CssClass="lbl_TH" runat="server" /></label>
                                            </div>
                                            <div class="col-lg-4">
                                                <asp:TextBox runat="server" ID="txt_RequestNo" CssClass="form-control" Text=""  Enabled="false" />
                                            </div>
                                             <div class="col-lg-2">
                                                <asp:Label Text="วันที่สร้างเอกสาร<br/>(Create Date.)" ID="Label4" runat="server" CssClass="lbl_TH" />
                                            </div>
                                            <div class="col-lg-4">
                                               <asp:TextBox runat="server" ID="txt_CreateDate" CssClass="form-control" Text="" Enabled="false" />

                                              
                                            </div>
                                           
                                        </div>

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


                        <asp:Panel ID="pnlAddition" runat="server">
                          <div class="card mb-4">
                                <div class="card-header bg-law" id="headingAddition">
                                    <h5 class="mb-0">
                                        <%--<a href="#collapseOne" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">Law Update</a>--%>
                                        <asp:LinkButton ID="lbn_Collapse_Addition" runat="server" CssClass="fas fa-caret-up" > <span class="header-topic">ข้อมูลผู้ขอเพิ่มเติม (Trainee Additional Information)</span></asp:LinkButton>
                                    </h5>
                                </div>
                                <div id="Div1" class="collapse show" aria-labelledby="headingAddition" data-parent="#accordion" runat="server">
                                    <asp:Panel runat="server" ID="Panel3" CssClass="card-body">
                                         <div class="row mb-1">
                                            <div class="col-lg-2">
                                                <asp:Label ID="Label1" Text="ระยะเวลาทำงาน<br/>(Work period of time.)" CssClass="lbl_TH" runat="server" /><span class="text-red">*</span></label>
                                            </div>
                                            <div class="col-lg-4">
                                                 <asp:DropDownList runat="server" ID="ddl_Period" CssClass=" custom-select" >
                                                    <%--<asp:ListItem Text="Choose..." Value="" />
                                                    <asp:ListItem Text="Law & Regulations" />
                                                    <asp:ListItem Text="Public Commitment" />
                                                    <asp:ListItem Text="Financial Policies & Procedures" />
                                                    <asp:ListItem Text="Operational Policies & Procedures" />
                                                    <asp:ListItem Text="Business Conduct Standards" />
                                                    <asp:ListItem Text="Contract & Commitment" />--%>
                                                </asp:DropDownList>
                                               
                                            </div>
                                            <div class="col-lg-2">
                                                <asp:Label Text="เพศ<br/>(Sex)" ID="Label2" runat="server" CssClass="lbl_TH" /><span class="text-red">*</span>
                                            </div>
                                            <div class="col-lg-4">
                                               <asp:RadioButtonList CssClass="lbl_TH" ID="rbl_Sex" RepeatColumns="2" Style="width: 100%;" runat="server" RepeatDirection="Vertical">
                                                 <asp:ListItem Text="ชาย (Male)" Value="M" />
                                                 <asp:ListItem Text="หญิง (Female)" Value="F" />

                                                </asp:RadioButtonList>

                                              
                                            </div>
                                        </div>

                                        <div class="row mb-1">
                                            <div class="col-lg-2">
                                                <asp:Label ID="Label5" Text="สถานะภาพ<br/>(Marital status.)" CssClass="lbl_TH" runat="server" /><span class="text-red">*</span></label>
                                            </div>
                                            <div class="col-lg-4">
                                                 <asp:RadioButtonList CssClass="lbl_TH" ID="rbl_Marital" RepeatColumns="3" Style="width: 100%;" runat="server" RepeatDirection="Vertical">
                                                 <asp:ListItem Text="โสด (Single)" Value="S" />
                                                 <asp:ListItem Text="แต่งงาน (Married)" Value="M" />
                                                     <asp:ListItem Text="หย่า (Devorced)" Value="D" />

                                                </asp:RadioButtonList>
                                            </div>
                                            <div class="col-lg-2">
                                                <asp:Label Text="วัน/เดือน/ปีเกิด<br/>(Date of Birth.)" ID="Label6" runat="server" CssClass="lbl_TH" /><span class="text-red">*</span>
                                            </div>
                                            <div class="col-lg-4">
                                               <asp:TextBox runat="server" ID="txt_BirthDate"  CssClass="form-control datepicker" Text=""  data-provide="datepicker" data-date-language="th-th" autocomplete="off" />

                                              
                                            </div>
                                        </div>
                                       

                                          <div class="row mb-1">
                                            <div class="col-lg-2">
                                                <asp:Label ID="Label7" Text="เชื้อชาติ<br/>(Origin.)" CssClass="lbl_TH" runat="server" /><span class="text-red">*</span></label>
                                            </div>
                                            <div class="col-lg-4">
                                                <asp:TextBox runat="server" ID="txt_Origin" CssClass="form-control" Text=""  />
                                            </div>
                                            <div class="col-lg-2">
                                                <asp:Label Text="สัญชาติ<br/>(Nationality.)" ID="Label8" runat="server" CssClass="lbl_TH" /><span class="text-red">*</span>
                                            </div>
                                            <div class="col-lg-4">
                                               <asp:TextBox runat="server" ID="txt_Nationality" CssClass="form-control" Text=""  />

                                              
                                            </div>
                                        </div>

                                        
                                          <div class="row mb-1">
                                            <div class="col-lg-2">
                                                <asp:Label ID="Label9" Text="ศาสนา<br/>(Religion.)" CssClass="lbl_TH" runat="server" /><span class="text-red">*</span></label>
                                            </div>
                                            <div class="col-lg-4">
                                                <asp:TextBox runat="server" ID="txt_Religion" CssClass="form-control" Text=""  />
                                            </div>
                                            <div class="col-lg-2">
                                                <asp:Label Text="หมายเลขประจำตัวประชาชน/พาสปอร์ต<br/>(I.D.Card/Pass Port No.)" ID="Label10" runat="server" CssClass="lbl_TH" /><span class="text-red">*</span>
                                            </div>
                                            <div class="col-lg-4">
                                               <asp:TextBox runat="server" ID="txt_DocumentNo" CssClass="form-control" Text=""  />

                                              
                                            </div>
                                        </div>
                                           <div class="row mb-1">
                                            <div class="col-lg-2">
                                                <asp:Label ID="Label11" Text="เป็นพนักงานบริษัท<br/>(Company's Name.)" CssClass="lbl_TH" runat="server" /><span class="text-red">*</span></label>
                                            </div>
                                            <div class="col-lg-4">
                                                <asp:TextBox runat="server" ID="txt_CompanyName" CssClass="form-control" Text=""  />
                                            </div>
                                            <div class="col-lg-2">
                                                <asp:Label Text="ตำแหน่ง<br/>(Position.)" ID="Label12" runat="server" CssClass="lbl_TH" /><span class="text-red">*</span>
                                            </div>
                                            <div class="col-lg-4">
                                               <asp:TextBox runat="server" ID="txt_PositionName" CssClass="form-control" Text=""  />

                                              
                                            </div>
                                        </div>

                                         <div class="row mb-1">
                                            <div class="col-lg-2">
                                                <asp:Label ID="Label13" Text="ชื่อบุคคลที่สามารถติดต่อได้ กรณึฉุกเฉิน<br/>(Person(s) to contact in case emergency.)" CssClass="lbl_TH" runat="server" /><span class="text-red">*</span></label>
                                            </div>
                                            <div class="col-lg-10">
                                                <asp:TextBox runat="server" ID="txt_RefName" CssClass="form-control" Text="" TextMode="MultiLine"  />
                                            </div>
                                           
                                        </div>
                                         <div class="row mb-1">
                                            <div class="col-lg-2">
                                                <asp:Label ID="Label14" Text="เบอร์โทรศัพท์บริษัท<br/>(Company's Tel.)" CssClass="lbl_TH" runat="server" /><span class="text-red">*</span></label>
                                            </div>
                                            <div class="col-lg-10">
                                                <asp:TextBox runat="server" ID="txt_CompanyTel" CssClass="form-control" Text=""  />
                                            </div>
                                           
                                        </div>
                                     </asp:Panel>
                                </div>
                            </div>
                         </asp:Panel>

                       <asp:Panel ID="pnlAttach" runat="server" >
                       <div class="card mb-4" >
                           <div class="card-header bg-law" id="headingAttach">
                                    <h5 class="mb-0">
                                        <%--<a href="#collapseOne" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">Law Update</a>--%>
                                        <asp:LinkButton ID="lnk_Attach" runat="server" CssClass="fas fa-caret-up" > <span class="header-topic">เอกสารแนบ (Attach File)</span></asp:LinkButton>
                                    </h5>
                                </div>
                           <div id="Div2" class="collapse show" aria-labelledby="headingAddition" data-parent="#accordion" runat="server">
                                <asp:Panel runat="server" ID="Panel1" CssClass="card-body">
                        
                        
                        <div class="col-lg-12 mt-2">
                               <div class="row mb-1">
                                           <div class="col-lg-3  lbl_TH">
                    สำเนาบัตรประชาชน<span class="text-red">*</span>
            </div>
            <div class="col-lg-9">
                 <asp:HyperLink ID="txtFileUpload1" runat="server" Text="" CssClass="lbl_TH" Target="_blank" />
               
                <asp:FileUpload runat="server" ID="FileUpload1" CssClass="form-control-file form-control" />
            </div>
                                           
                                        </div> 
                             <div class="row mb-1">
                                           <div class="col-lg-3 lbl_TH">
                    สำเนาบัตรรับรองสิทธิ์ประกันสังคม<span class="text-red">*</span>
            </div>
            <div class="col-lg-9">
                <asp:HyperLink ID="txtFileUpload2" runat="server" Text=""  CssClass="lbl_TH" Target="_blank" />
                <asp:FileUpload runat="server" ID="FileUpload2" CssClass="form-control-file form-control" />
            </div>
                                           
                                        </div> 

                              <div class="row mb-1">
                                           <div class="col-lg-3 lbl_TH">
                    ใบรับรองแพทย์<span class="text-red">*</span>
            </div>
            <div class="col-lg-9">
               <asp:HyperLink ID="txtFileUpload3" runat="server" Text=""  CssClass="lbl_TH" Target="_blank" />
                <asp:FileUpload runat="server" ID="FileUpload3" CssClass="form-control-file form-control" />
            </div>
                                           
                                        </div> 
                              <div class="row mb-1">
                                           <div class="col-lg-3 lbl_TH">
                    เอกสารรับรองการผ่านการอบรมความปลอดภัยทั่วไป 6 ช.ม.<span class="text-red">*</span> ตัวอย่างเช่น<br />
ใบประกาศ หรือ หนังสือรับรอง หรือ ใบเซ็นต์ชื่อที่มีรายละเอียดหัวข้อการอบรม และระยะเวลาการอบรม
            </div>
            <div class="col-lg-9">
                 <asp:HyperLink ID="txtFileUpload4" runat="server" Text="" CssClass="lbl_TH" Target="_blank" />
                <asp:FileUpload runat="server" ID="FileUpload4" CssClass="form-control-file form-control" />
            </div>
                                           
                                        </div> 
                            
                        </div>
                        </asp:Panel>
                            </div>
                        </div>
                        </asp:Panel>
                        <asp:Panel ID="pnlTraining" runat="server" >
                        <div class="card mb-4" >
                            <div class="card-header bg-law" id="headingAttach2">
                                    <h5 class="mb-0">
                                        <%--<a href="#collapseOne" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">Law Update</a>--%>
                                        <asp:LinkButton ID="lnk_Attach2" runat="server" CssClass="fas fa-caret-up" > <span class="header-topic">ข้อมูลการอบรม (Training Information)</span></asp:LinkButton>
                                    </h5>
                                </div>
                              <div id="Div3" class="collapse show" aria-labelledby="headingAddition" data-parent="#accordion" runat="server">
                                <asp:Panel runat="server" ID="Panel4" CssClass="card-body">
                                <div class="row mb-1">
                                            <div class="col-lg-2">
                                                <asp:Label ID="Label16" Text="วัน/เดือน/ปี ที่อบรม<br/>(Training Date.)" CssClass="lbl_TH" runat="server" /><span class="text-red">*</span></label>
                                            </div>
                                            <div class="col-lg-4">
                                                   <asp:TextBox runat="server" ID="txtTrainingDate"  CssClass="form-control datepicker" Text=""  data-provide="datepicker" data-date-language="th-th" autocomplete="off" />
                                            </div>
                                            <div class="col-lg-2">
                                                <asp:Label ID="Label17" Text="วัน/เดือน/ปี ที่อบรม<br/>(Expire Date.)" CssClass="lbl_TH" runat="server"  Visible="false"/>
                                            </div>
                                            <div class="col-lg-4">
                                             
                                                <asp:TextBox runat="server" ID="txtExpireDate"  CssClass="form-control datepicker" Text=""  data-provide="datepicker" data-date-language="th-th" autocomplete="off" Visible="false" />
                                              
                                            </div>
                                        </div>
                         <div class="col-lg-12 mt-2" >

                              <div class="table-responsive ">
                                <asp:GridView runat="server" ID="gv_AttachFile" AutoGenerateColumns="false" AllowPaging="true" PageSize="5" RowStyle-Wrap="false" ShowHeaderWhenEmpty="true" 
                                  CssClass="table table-hover table-striped  table-bordered table-condensed header-center" OnPageIndexChanging="gv_AttachFile_PageIndexChanging" 
                                     OnRowDataBound="gv_AttachFile_RowDataBound"
                                    EmptyDataRowStyle-HorizontalAlign="Center" DataKeyNames="AttachID" OnRowCommand="gv_AttachFile_RowCommand" EnableViewState="false">
                                    <Columns>
                                        <asp:TemplateField  HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="70px" ItemStyle-Width="70px"  >
                                            <HeaderTemplate>
                                                <div style="text-align:center">  
                                                     <asp:ImageButton ID="lnkNew" ToolTip="Add" runat="server" CommandName="addnew" ImageUrl="Content/images/if__25ui_2303130.png" ></asp:ImageButton>
                                                </div>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <div style="text-align:center">
                                                <asp:LinkButton ID="lnkDelete" ToolTip="Delete" runat="server" CommandName="delete_attach_file" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" OnClientClick="return confirm('คุณต้องการลบหรือไม่');"><img src="Content/images/if__18ui_2303123.png" /></asp:LinkButton>
                                                <asp:LinkButton ID="lnkEdit" ToolTip="Edit" runat="server" CommandName="edit_attach_file" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"><img src="Content/images/if__3ui_2303108.png" /></asp:LinkButton>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                            <HeaderTemplate>
                                                <div class="lbl_TH" style="text-align: center; padding: 0px 0;">
                                                    <span>ชื่อไฟล์ (FileName)</span>
                                                </div>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%--<asp:Label ID="lbl_FileName" runat="server" Text='<%# Eval("FileName") %>'></asp:Label>--%>
                                                <%--<asp:LinkButton ID="lnk_FileName" Text='<%# Eval("FileName") %>' runat="server" CommandName="download_attach_file" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>"></asp:LinkButton>--%>
                                                <asp:HyperLink ID="hpl_FileName" runat="server" NavigateUrl='<%# String.Format("~/DownloadAttachFile.aspx?attach_id={0}&tsid={1}",Eval("AttachID"),getSessionID()) %>' Text='<%# Eval("FileName") %>' Target="_blank" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                            <HeaderTemplate>
                                                <div class="lbl_TH" style="text-align: center; padding: 0px 0;">
                                                    <span>Description</span>
                                                </div>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <div style="text-align: left; min-width: 160px; white-space: normal;">
                                                    <asp:Label ID="lbl_Description" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <span class="lbl_TH">No Data.</span>
                                    </EmptyDataTemplate>
                                    <PagerStyle CssClass="pager-container" Wrap="true" />
                                    <PagerSettings Mode="Numeric" PageButtonCount="5" PreviousPageText="previous" NextPageText="next" FirstPageText="<" LastPageText=">" Position="Bottom" />
                                </asp:GridView>
                            </div>
                            </div>
                          
                        </asp:Panel>
                                  </div>
                        </div>
                        </asp:Panel>
                        <asp:Panel ID="pnlTrainOnline" runat="server">
                            <div class="card mb-4" >
                            <div class="card-header bg-law" id="headingTrainOnline">
                                    <h5 class="mb-0">
                                        <%--<a href="#collapseOne" data-toggle="collapse" data-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">Law Update</a>--%>
                                        <asp:LinkButton ID="LinkButton1" runat="server" CssClass="fas fa-caret-up" > <span class="header-topic">การอบรมออนไลน์ (Training Online)</span></asp:LinkButton>
                                    </h5>
                            </div>
                            <div id="DivTo1" class="collapse show" aria-labelledby="headingAddition" data-parent="#accordion" runat="server">
                                <asp:Panel runat="server" ID="Panel5" CssClass="card-body">
                                <div class="col-lg-12 mt-2">
                                    <div class="row mb-1">
                                        <div class="col-lg-3  lbl_TH">ดูวีดีโอ</div>
                                        <div class="col-lg-9">
                                            <asp:LinkButton ID="btnVdo" CssClass="btn btn-success" Width="180px" OnClick="btnVdo_Click" runat="server">ดูวีดีโอ</asp:LinkButton>
                                            <asp:Label ID="LbVdo" runat="server" Text=""></asp:Label>
                                        </div>
                                    </div> 
                                    <div class="row mb-1">
                                        <div class="col-lg-3 lbl_TH">ทำแบบทดสอบ</div>
                                        <div class="col-lg-9 lbl_TH">
                                            <asp:LinkButton ID="btnEx1" CssClass="btn btn-primary" Width="180px" OnClick="btnEx1_Click" runat="server">ทำแบบทดสอบ</asp:LinkButton>
                                            <asp:Label ID="LabEx1" runat="server" Text=""></asp:Label>
                                        </div>
                                    </div> 
                                    <div class="row mb-1">
                                        <div class="col-lg-3 lbl_TH">ทำแบบทดสอบ(สอบซ่อม)</div>
                                        <div class="col-lg-9 lbl_TH">
                                            <asp:LinkButton ID="btnEx2" CssClass="btn btn-primary" Width="180px" OnClick="btnEx2_Click" runat="server">ทำแบบทดสอบ</asp:LinkButton>
                                            <asp:Label ID="LabEx2" runat="server" Text=""></asp:Label>
                                        </div>
                                    </div> 
                                    <div class="row mb-1">
                                        <div class="col-lg-3 lbl_TH">พิมพ์ใบรับรอง</div>
                                        <div class="col-lg-9">
                                            <asp:LinkButton ID="btnCerPrn" CssClass="btn btn-success" OnClientClick="downloadPDF()" OnClick="btnCerPrn_Click" Width="180px" runat="server">Print Certificate</asp:LinkButton>
                                        </div>
                                    </div>
                            
                        </div>
                        </asp:Panel>
                            </div>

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

                                        <asp:Panel runat="server" ID="pnlRemark">
                                            <div class="row mb-1">
                                                <div class="col-lg-2 pr-0">
                                                    <asp:Label ID="lblRemark" Text="หมายเหตุ (Remark)" CssClass="lbl_TH" Font-Bold="true"  runat="server" />
                                                </div>
                                                <div class="col-lg-10 pl-0">&nbsp;</div>
                                                <div class="col-lg-12">
                                                    <asp:TextBox runat="server" ID="txt_StateRemark" TextMode="MultiLine" Rows="4" CssClass="form-control" Text="" />
                                                </div>
                                            </div>
                                        </asp:Panel>

                                        <asp:Panel runat="server" ID="pnlCreateNew" CssClass="row justify-content-center mb-1 mt-3">
                                            <asp:Button Text="ส่งให้ผู้ขอ" type="button" ID="btnCreateSubmit" CssClass="btn btn-success" Width="180px" OnClick="btnCreateSubmit_Click" runat="server" />
                                        </asp:Panel>
                                        <asp:Panel runat="server" ID="pnlSubmit" CssClass="row justify-content-center mb-1 mt-3">
                                            <asp:Button Text="บันทึก" type="button" ID="btnSave" CssClass="btn btn-success" Width="180px" OnClick="btnSave_Click" runat="server" />
                                            <asp:Button Text="ส่งขออนุมัติ" type="button" ID="btnSubmit" CssClass="btn btn-success" Width="180px" OnClick="btnSubmit_Click" runat="server" />
                                        </asp:Panel>
                                         <asp:Panel runat="server" ID="pnlApprove1" CssClass="row justify-content-center mb-1 mt-3">
                                            <asp:Button Text="อนุมัติ" type="button" ID="btnApprove" CssClass="btn btn-success" Width="180px" OnClick="btnApprove_Click" runat="server" />
                                             <asp:Button Text="ไม่อนุม้ติ" type="button" ID="btnReject" CssClass="btn btn-danger" Width="180px" OnClick="btnReject_Click" runat="server" />
                                             <asp:Button Text="ยกเลิก" type="button" ID="btnCancel" CssClass="btn btn-danger" Width="180px" OnClick="btnCancel_Click" runat="server" Visible="false" />
                                        </asp:Panel>
                                         <asp:Panel runat="server" ID="pnlApprove2" CssClass="row justify-content-center mb-1 mt-3">
                                            <asp:Button Text="อนุมัติ" type="button" ID="btnApprove2" CssClass="btn btn-success" Width="180px" OnClick="btnApprove2_Click" runat="server" />
                                             <asp:Button Text="ไม่อนุม้ติ" type="button" ID="btnReject2" CssClass="btn btn-danger" Width="180px" OnClick="btnReject2_Click" runat="server" />
                                            
                                        </asp:Panel>

                                         <asp:Panel runat="server" ID="pnlApprove3" CssClass="row justify-content-center mb-1 mt-3">
                                            <asp:Button Text="ผ่าน" type="button" ID="btnPass" CssClass="btn btn-success" Width="180px" OnClick="btnPass_Click" runat="server" />
                                              <asp:Button Text="ผ่านโดยการซ่อม" type="button" ID="btnPasswithCon" CssClass="btn btn-success" Width="180px" OnClick="btnPasswithCon_Click" runat="server" />
                                              <asp:Button Text="ไม่ผ่าน" type="button" ID="btnNotPass" CssClass="btn  btn-danger" Width="180px" OnClick="btnNotPass_Click" runat="server" />
                                            
                                        </asp:Panel>

                                        <div class="row mb-3">
                                            <div class="col-12">
                                                <asp:Label ID="lblHistory" Text="ประวัติการดำเนินงาน (History)" CssClass="lbl_TH" Font-Bold="true" runat="server" /></label>
                                            </div>
                                        </div>

                                        <div id="TrnHistory">
                                            <div class="row mb-3">
                                                <div class="col-12">
		                                            <div class="table-responsive">
			                                            <asp:GridView runat="server" ID="gvTrnHistory" AutoGenerateColumns="false"
				                                            AllowPaging="false" RowStyle-Wrap="false" ShowHeaderWhenEmpty="true" 
				                                            CssClass="table table-hover table-striped  table-bordered table-condensed header-center" EmptyDataRowStyle-HorizontalAlign="Center">
				                                            <Columns>

					                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
						                                            <HeaderTemplate>
							                                            <div class="lbl_TH" style="text-align: center; padding: 0px 0; min-width: 120px;">
								                                            <span>Date / Time</span>
							                                            </div>
						                                            </HeaderTemplate>
						                                            <ItemTemplate>
							                                            <asp:Label ID="lbl_ActionDate" Text='<%# Eval("ActionDate") %>' runat="server" CssClass="lbl_TH"></asp:Label>
						                                            </ItemTemplate>
					                                            </asp:TemplateField>

                                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
						                                            <HeaderTemplate>
							                                            <div class="lbl_TH" style="text-align: center; padding: 0px 0; min-width: 120px;">
								                                            <span>Name</span>
							                                            </div>
						                                            </HeaderTemplate>
						                                            <ItemTemplate>
							                                            <asp:Label ID="lbl_ActionBy" Text='<%# Eval("ActionFullName") %>' runat="server" CssClass="lbl_TH"></asp:Label>
						                                            </ItemTemplate>
					                                            </asp:TemplateField>

                                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
						                                            <HeaderTemplate>
							                                            <div class="lbl_TH" style="text-align: center; padding: 0px 0; min-width: 120px;">
								                                            <span>Role</span>
							                                            </div>
						                                            </HeaderTemplate>
						                                            <ItemTemplate>
							                                            <asp:Label ID="lbl_ActionBy" Text='<%# Eval("ActionRoleName") %>' runat="server" CssClass="lbl_TH"></asp:Label>
						                                            </ItemTemplate>
					                                            </asp:TemplateField>

                                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
						                                            <HeaderTemplate>
							                                            <div class="lbl_TH" style="text-align: center; padding: 0px 0; min-width: 120px;">
								                                            <span>Activity</span>
							                                            </div>
						                                            </HeaderTemplate>
						                                            <ItemTemplate>
							                                            <asp:Label ID="lbl_ActionBy" Text='<%# Eval("ActivityName") %>' runat="server" CssClass="lbl_TH"></asp:Label>
						                                            </ItemTemplate>
					                                            </asp:TemplateField>
					
                                                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
						                                            <HeaderTemplate>
							                                            <div class="lbl_TH" style="text-align: center; padding: 0px 0; min-width: 120px;">
								                                            <span>Action</span>
							                                            </div>
						                                            </HeaderTemplate>
						                                            <ItemTemplate>
							                                            <asp:Label ID="lbl_Action" Text='<%# Eval("ActionName") %>' runat="server" CssClass="lbl_TH"></asp:Label>
						                                            </ItemTemplate>
					                                            </asp:TemplateField>

                                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left">
						                                            <HeaderTemplate>
							                                            <div class="lbl_TH" style="text-align: center; padding: 0px 0; min-width: 200px;">
								                                            <span>Remark</span>
							                                            </div>
						                                            </HeaderTemplate>
						                                            <ItemTemplate>
							                                            <asp:Label ID="lbl_Remark" Text='<%# Eval("Remark") %>' runat="server" CssClass="lbl_TH"></asp:Label>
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
                                </asp:Panel>
                                </div>
                            </div>
                        </asp:Panel>
                    
                    
                    
                    </div>

                    </div>
                </div>
            <div id="popup_AttachFile" runat="server"  style="display:none;">
                <div  class="white_content" style="width:600px; height:auto">
        <div class="row mb-1">
            <div class="col-lg-12">
                &nbsp;
            </div>
        </div>

        <div class="row mb-1">
            <div class="col-lg-3 lbl_TH">
                Attach File
            </div>
            <div class="col-lg-9">
                <asp:FileUpload runat="server" ID="fud_AttachFile" CssClass="form-control-file form-control" />
            </div>
        </div>

        <div class="row mb-1">
            <div class="col-lg-3 lbl_TH">
                Description
            </div>
            <div class="col-lg-9">
                <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control"></asp:TextBox>
            </div>
        </div>

        <div class="row mb-1">
            <div class="col-lg-12" style="text-align:center">
                <asp:Button Text="ตกลง" type="button" ID="btn_AttachFile_OK" CssClass="btn btn-success" Width="100px" runat="server" OnClick="btn_AttachFile_OK_Click" />&nbsp;&nbsp;
                <asp:Button Text="ยกเลิก" type="button" ID="btn_AttachFile_Cancel" CssClass="btn btn-danger" Width="100px" runat="server" OnClick="btn_AttachFile_Cancel_Click" Visible="true" />
               
            </div>
        </div>
    </div>
     </div>
             </div>
              <script>
        function downloadPDF() {
            var pname = '<%=ExName%>';
            var pdate = '<%=ExDate%>';
            var docDefinition = {
                pageSize: 'A4',
                pageOrientation: 'landscape',
                pageMargins: [40, 35, 40, 30],
                background: [
                {
                        image: 'data:image/png;base64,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AUNERERERAFDAUNERERERBQwREREREREAUMBQ0REREREAUMBQ0REREREFDBEREREREQBQ0REREREFDAUMEREREREFDAUMERERERERAFDREREREQUMBQwREREREQUMBQwREREREREAUNERERERBQwREREREREAUMBQ0REREREAUMBQ0REREREFDBEREREREQBQwFDREREREQBQwFDREREREQUMERERERERAFDREREREQUMBQwREREREQUMBQwREREREREAUNERERERBQwFDBERERERBQwFDBEREREREQBQ0REREREFDBEREREREQBQwFDREREREQBQwFDREREREQUMERERERERAFDAUNERERERAFDAUNERERERBQwREREREREAUNERERERBQwFDBERERERBQwFDBEREREREQBQ0REREREFDAUMEREREREFDAUMERERERERAFDREREREQUMERERERERAFDAUNERERERAFDAUNERERERBQwREREREREAUMBQ0REREREAUMBQ0REREREAUMBQ0REREREFDBEREREREQBQwFDREREREQBQwFDREREREQUMERERERERAFDAUNERERERAFDAUNERERERAFDAUNERERERBQwREREREREAUMBQ0REREREAUMBQ0REREREFDBEREREREQBQ0REREREFDAUMEREREREFDAUMERERERERAFDREREREQUMBQwREREREQUMBQwREREREREAUNERERERBQwREREREREAUMBQ0REREREAUMBQ0REREREFDBEREREREQBQwFDREREREQBQwFDREREREQUMERERERERAFDREREREQUMBQwREREREQUMBQwREREREREAUNERERERBQwFDBERERERBQwFDBEREREREQBQ0REREREFDBEREREREQBQwFDREREREQBQwFDREREREQUMERERERERAFDAUNERERERAFDAUNERERERBQwREREREREAUNERERERBQwFDBERERERBQwFDBEREREREQBQ0REREREFDAUMEREREREFDAUMERERERERAFDREREREQUMERERERERAFDAUNERERERAFDAUNERERERBQwREREREREAUMBQ0REREREAUMBQ0REREREAUMBQ0REREREFDBEREREREQBQwFDREREREQBQwFDREREREQUMERERERERAFDAUNERERERAFDAUNERERERAFDAUNERERERBQwREREREREAUMBQ0REREREAUMBQ0REREREFDBEREREREQBQ0REREREFDAUMEREREREFDAUMERERERERAFDREREREQUMBQwREREREQUMBQwREREREREAUNERERERBQwREREREREAUMBQ0REREREAUMBQ0REREREFDBEREREREQBQwFDREREREQBQwFDREREREQUMERERERERAFDREREREQUMBQwREREREQUMBQwREREREREAUNERERERBQwFDBERERERBQwFDBEREREREQBQ0REREREFDBEREREREQBQwFDREREREQBQwFDREREREQUMERERERERAFDAUNERERERAFDAUNERERERBQwREREREREAUNERERERBQwFDBERERERBQwFDBEREREREQBQ0REREREFDAUMEREREREFDAUMERERERERAFDREREREQUMERERERERAFDAUNERERERAFDAUNERERERBQwREREREREAUMBQ0REREREAUMBQ0REREREAUMBQ0REREREFDBEREREREQBQwFDREREREQBQwFDREREREQUMERERERERAFDrSMiIiIiooChgCEiIiIiooChgCEiIiIiIgoYIiIiIiKigKGAISIiIiKigKGAISIiIiIiChgiIiIiIqKAISIiIiIiChgKGCIiIiIiChgKGCIiIiIiooAhIiIiIiIKGAoYIiIiIiIKGAoYIiIiIiKigCEiIiIiIgoYIiIiIiKigKGAISIiIiKigKGAISIiIiIiChgiIiIiIqKAoYAhIiIiIqKAoYAhIiIiIiIKGCIiIiIiooAhIiIiIiIKGAoYIiIiIiIKGAoYIiIiIiKigCEiIiIiIgoYChgiIiIiIgoYChgiIiIiIqKAISIiIiIiChgiIiIiIqKAoYAhIiIiIqKAoYAhIiIiIiIKGCIiIiIiooChgCEiIiIiooChgCEiIiIiIgoYIiIiIiKigCEiIiIiIgoYChgiIiIiIgoYChgiIiIiIqKAISIiIiIiChgKGCIiIiIiChgKGCIiIiIiChgKGCIiIiIiooAhIiIiIiIKGAoYIiIiIiIKGAoYIiIiIiKigCEiIiIiIgoYChgiIiIiIgoYChgiIiIiIgoYChgiIiIiIqKAISIiIiIiChgKGCIiIiIiChgKGCIiIiIiooAhIiIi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',
                        width: 792,
                        alignment: 'center'
                }
                ],
                content: [
                    {
                        image: 'data:image/png;base64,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',
                        width: 150,
                        alignment: 'center'
                    },
                    { text: 'บริษัท พีทีที แทงค์ เทอร์มินัล จำกัด', style: 'header' },
                    { text: 'ขอมอบวุฒิบัตรฉบับนี้เพื่อแสดงว่า', style: 'txt1' },
                    { text: ' ', style: 'blankline' },
                    { text: pname, style: 'nametxt' },
                    { text: 'ได้ผ่านการอบรมหลักสูตรฝึกอบรมด้านความปลอดภัย อาชีวอนามัย และ', style: 'txt1' },
                    { text: 'สภาพแวดล้อมในการทางานสาหรับลูกจ้างทั่วไปและลูกจ้างเข้างานใหม่', style: 'txt1' },
                    { text: 'ตาม พรบ.ความปลอดภัยและอาชีวอนามัย พ.ศ.2554', style: 'txt1' },
                    { text: 'ให้ไว้ ณ '+pdate , style: 'txt1' },
                    { text: ' ', style: 'blankline' },
                    { text: ' ', style: 'blankline' },
                    { text: '(นายนัฐพงศ์ อนุนัย)', style: 'txt2' },
                    { text: 'เจ้าหน้าที่ความปลอดภัยระดับวิชาชีพ', style: 'txt2' },
                    { text: 'กสร.จป.ว 221-000780', style: 'txt2' },
                ],
                styles: {
                    header: {
                        fontSize: 40,
                        bold: true,
                        alignment: 'center'
                    },
                    nametxt: {
                        fontSize: 32,
                        bold: true,
                        alignment: 'center',
                        lineHeight: 1.5
                    },
                    txt1: {
                        fontSize: 28,
                        alignment: 'center',
                        lineHeight: 1.2
                    },
                    txt2: {
                        fontSize: 24,
                        alignment: 'center',
                        lineHeight: 1.2
                    },
                    blankline: {
                        fontSize: 20,
                        alignment: 'center'
                    }
                  }
            };
            // Opera 8.0+
            var isOpera = (!!window.opr && !!opr.addons) || !!window.opera || navigator.userAgent.indexOf(' OPR/') >= 0;

            // Firefox 1.0+
            var isFirefox = typeof InstallTrigger !== 'undefined';

            // Safari 3.0+ "[object HTMLElementConstructor]" 
            var isSafari = /constructor/i.test(window.HTMLElement) || (function (p) { return p.toString() === "[object SafariRemoteNotification]"; })(!window['safari'] || (typeof safari !== 'undefined' && safari.pushNotification));

            // Internet Explorer 6-11
            var isIE = /*@cc_on!@*/false || !!document.documentMode;

            // Edge 20+
            var isEdge = !isIE && !!window.StyleMedia;

            // Chrome 1 - 71
            var isChrome = !!window.chrome && (!!window.chrome.webstore || !!window.chrome.runtime);

            // Blink engine detection
            var isBlink = (isChrome || isOpera) && !!window.CSS;

            if (isSafari || isIE || isEdge)          
                pdfMake.createPdf(docDefinition).download('certificate.pdf');
            else
                pdfMake.createPdf(docDefinition).open();

        }
    </script>
        </ContentTemplate>
    <Triggers>
        <asp:PostBackTrigger ControlID="btn_AttachFile_OK"  />
        <asp:PostBackTrigger ControlID="btnSave"  />
        <asp:PostBackTrigger ControlID="btnSubmit"  />
        <asp:PostBackTrigger ControlID="btnApprove"  />
        <asp:PostBackTrigger ControlID="btnReject"  />
         <asp:PostBackTrigger ControlID="btnCancel"  />
         <asp:PostBackTrigger ControlID="btnPass"  />
         <asp:PostBackTrigger ControlID="btnPasswithCon"  />
       <asp:PostBackTrigger ControlID="btnNotPass"  />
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