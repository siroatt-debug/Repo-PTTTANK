<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Video.aspx.cs" Inherits="RequestSafety.Video" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://vjs.zencdn.net/7.5.5/video-js.css" rel="stylesheet">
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

                    <video id='video' class='video-js' controls autoplay preload='auto' width='<%=vdoW  %>' height='<%=vdoH %>' data-setup='{}'>
                        <source src='<% =vdoSrc %>' type='video/mp4'>
                        <p class='vjs-no-js'>
                          To view this video please enable JavaScript, and consider upgrading to a web browser that
                          <a href='https://videojs.com/html5-video-support/' target='_blank'>supports HTML5 video</a>
                        </p>
                      </video>
                    </asp:Panel>
                </div>
                <div class="row" style="margin-top:10px">


            <div class="col-lg-12" style="padding-bottom:30px;">
                   
                <asp:Button ID="Button1" CssClass="btn btn-primary" runat="server" Text="ดูวีดีโอเสร็จ และพร้อมทำข้อสอบ" OnClick="Button1_Click" />
            </div>
        </div>

    
            
            </div>
        </div>
    </div>
    <script src='https://vjs.zencdn.net/7.5.5/video.js'></script>
    <script>
        var video = document.getElementById('video');
        var supposedCurrentTime = 0;
        video.addEventListener('timeupdate', function() {
            if (!video.seeking) {
		        supposedCurrentTime = video.currentTime;
            }
        });
        
        video.addEventListener('seeking', function() {
            var delta = video.currentTime - supposedCurrentTime;
            if (Math.abs(delta) > 0.01) {
  	        console.log("Seeking is disabled");
            video.currentTime = supposedCurrentTime;
            }
        });
        video.addEventListener('ended', function() {
	        supposedCurrentTime = 0;
            //$("#LinkButton1").attr('disabled', false);
            enableBtn();
        });
        function disableBtn()
        {
            var btn= document.getElementById("<%=Button1.ClientID%>");
            btn.disabled = true;
            btn.className = 'btn btn-secondary';
            
        }
        function enableBtn()
        {
            var btn= document.getElementById("<%=Button1.ClientID%>");
            btn.disabled = false;
            btn.className = 'btn btn-primary';
        }
        $(document).ready(function () {
            disableBtn();
        });
    </script>
</asp:Content>
