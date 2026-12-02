<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Ex101.aspx.cs" Inherits="RequestSafety.Ex101" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
       <style>
.box-question-main{ margin-bottom: 20px; border-bottom: 1px dashed #d0d0d0; float: left; padding-bottom: 20px;}
        .question{
	width: 100%;
    font-size: 14px;
    font-weight: 400;
    float: left;
}

.question .number{
    background-color: #dedede;
    color: #303030;
    padding: 8px;
    float: left;
    display: inline-block;
    width: 40px;
    margin-right: 10px;
    text-align: center;
}

.question .text{
    float: left;
    display: inline-block;
    width: 95%;
}

.answer{
    margin-top: 20px;
    float: left;
    display: block;
    width: 100%;
    padding-left: 50px;
    font-size: 14px;
}

.answer .checkator_holder{
    margin-left: 0px !important;
    top: 0px;

}
.answer ul li{margin-bottom: 10px;}
.answer ul li:last-child{margin-bottom: 0px;}
.answer .radio-option label{
    top: -8px;
    position: relative;
    font-size: 18px;
    margin-bottom: 0px;
}

.answer .checkbox-inline{padding-left: 0px;}

.answer li.checkbox-inline{margin-bottom: 0px;}

.answer li.sequence{vertical-align: top; position: relative;}
.answer li.sequence select{width: 50px; border:1px solid #e8e8e8 !important; text-align: center; text-align-last: center;}
.answer li.choice{width: 80%;}

.checkbox-inline+.checkbox-inline, .radio-inline+.radio-inline{
    margin-left:30px;
}

.answer input[type="text"]{width: 100%; background-color: #fff !important; padding: 10px; border:1px solid #e8e8e8 !important;}

    </style>
<script>
      $(document).ready(function() {
         function disablePrev() { window.history.forward() }
         window.onload = disablePrev();
         window.onpageshow = function(evt) { if (evt.persisted) disableBack() }
      });
   </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="wrapper">
        <div id="main-wrapper" class="col-lg-12 pull-left" onscroll="fScroll(this);">
            <div id="scrollpage" class="container">

                <img src="Content/images/ptt-tank-logo.jpg" style="width:170px"/><br /><br />
                <div class="row mb-1">
                    <div class="col-lg-6">
                        <h3>ทำแบบทดสอบออนไลน์ <span class="toggle-button" style="display: inline-block; cursor: pointer; display: none"
                            data-toggle="tooltip" data-placement="right" title="Click to toggle sidebar"><i class="fa fa-question-circle-o"></i>
                        </span></h3>
                    </div>
                    <div class="col-lg-6 pull-right">
                        <asp:Label ID="lbMsg" runat="server" Text=" "></asp:Label>
                    </div>
                </div>
                <asp:HiddenField ID="PgQdNo" runat="server" />
        <div class="row" id="div_question">
            <asp:Panel ID="Panel1" runat="server" CssClass="col-lg-12" Visible="true">
                <div class="box-question-main" style="width: 100%">
                    <div class="question">
                        <div class="text">
                            <asp:Label ID="lb1" runat="server"></asp:Label>
                        </div>
                        <asp:HiddenField ID="hd1" runat="server" />
                    </div>
                    <div class="answer">
                        <div class="radio radiobuttonlist">
                        <asp:RadioButtonList ID="rl1" runat="server">
                            <asp:ListItem Value="1">ตัวเลือกที่ 1</asp:ListItem>
                            <asp:ListItem Value="2">ตัวเลือกที่ 2</asp:ListItem>
                            <asp:ListItem Value="3">ตัวเลือกที่ 3</asp:ListItem>
                            <asp:ListItem Value="4">ตัวเลือกที่ 4</asp:ListItem>
                        </asp:RadioButtonList>
                        </div>
                    </div>
                </div>
            </asp:Panel>
            <asp:Panel ID="Panel2" runat="server" CssClass="col-lg-12" Visible="true">
                <div class="box-question-main" style="width: 100%">
                    <div class="question">
                        <div class="text">
                            <asp:Label ID="lb2" runat="server"></asp:Label>
                        </div>
                        <asp:HiddenField ID="hd2" runat="server" />
                    </div>
                    <div class="answer">
                        <div class="radio radiobuttonlist">
                        <asp:RadioButtonList ID="rl2" runat="server">
                            <asp:ListItem Value="1">ตัวเลือกที่ 1</asp:ListItem>
                            <asp:ListItem Value="2">ตัวเลือกที่ 2</asp:ListItem>
                            <asp:ListItem Value="3">ตัวเลือกที่ 3</asp:ListItem>
                            <asp:ListItem Value="4">ตัวเลือกที่ 4</asp:ListItem>
                        </asp:RadioButtonList>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="Panel3" runat="server" CssClass="col-lg-12" Visible="true">
                <div class="box-question-main" style="width: 100%">
                    <div class="question">
                        <div class="text">
                            <asp:Label ID="lb3" runat="server"></asp:Label>
                        </div>
                        <asp:HiddenField ID="hd3" runat="server" />
                    </div>
                    <div class="answer">
                        <div class="radio radiobuttonlist">
                        <asp:RadioButtonList ID="rl3" runat="server">
                            <asp:ListItem Value="1">ตัวเลือกที่ 1</asp:ListItem>
                            <asp:ListItem Value="2">ตัวเลือกที่ 2</asp:ListItem>
                            <asp:ListItem Value="3">ตัวเลือกที่ 3</asp:ListItem>
                            <asp:ListItem Value="4">ตัวเลือกที่ 4</asp:ListItem>
                        </asp:RadioButtonList>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </div>

        <div class="row">
            <div class="col-lg-12" style="margin-bottom: 10px">
                <asp:Label ID="Label1" runat="server" Text="&nbsp;" Font-Bold="True" ForeColor="Red"></asp:Label><br />
                <asp:Label ID="Label2" runat="server" Text="&nbsp;" Font-Bold="True" ForeColor="Red"></asp:Label>
            </div>


            <div class="col-lg-12" style="padding-bottom:30px;">
                <asp:LinkButton ID="btnnext" CssClass="btn btn-success pull-right" Width="180px" OnClick="btnnext_Click" runat="server">ต่อไป</asp:LinkButton>
                <span class="alert-danger">!!!ห้ามกดปุ่ม Back ที่เบราเซอร์</span>
                    
            </div>
        </div>
            </div>
        </div>
    </div>
</asp:Content>
