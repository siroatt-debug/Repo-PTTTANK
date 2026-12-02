<%@ Page Title="PTT Tank - Request Safety" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="RequestSafety._Default" %>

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
            background-color:#f382b2;
        }

        .bg-bu{
            background-color:#28a745;
        }

        .bg-company{
            background-color:#ffde07;
        }

        .bg-owner{
            background-color:#ec1c24;
        }

        .bg-summary{
            background-color:#0088CC;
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
            <img src="Content/images/clear-blue-sky.jpeg" style="width:100%;position: absolute;
    top: 0px;
    left: 0px;" />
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
