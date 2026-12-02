<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ExCertOld.aspx.cs" Inherits="RequestSafety.ExCertOld" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
                
                <div class="row" id="div_question">
                <asp:Panel ID="Panel1" runat="server" CssClass="col-lg-12" Visible="true">

                    <asp:Image ID="Image1" runat="server" ImageUrl="~/pdf/cer.png" Height="600" />
                </asp:Panel>
                </div>

                <div class="row" style="margin-top:10px">


            <div class="col-lg-12" style="padding-bottom:30px;">
                   
                <asp:LinkButton ID="LinkButton1" CssClass="btn btn-primary" Width="250px" OnClick="LinkButton1_Click" runat="server">ย้อนกลับ</asp:LinkButton>
            </div>
        </div>

    
            
            </div>
        </div>
    </div>
</asp:Content>
