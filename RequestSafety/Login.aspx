<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="RequestSafety.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <title>ระบบอบรมความปลอดภัย (Request Safety Training)</title>

    <link href="Content/bootstrap.css" rel="stylesheet" />
    <link href="Content/jquery-ui.css" rel="stylesheet" />
    <link href="Content/style.css" rel="stylesheet" />
    <link href="Content/icomoon.css" rel="stylesheet" />
    <link href="Content/jvfloat.css" rel="stylesheet" />
    <link href="Content/font-awesome.css" rel="stylesheet" />
    <link href="css/main.css" rel="stylesheet" />
    <link href="css/fontawesome-all.min.css" rel="stylesheet" />
    <link href="css/datepicker.css" rel="stylesheet" />

    <script src="Scripts/jquery-3.3.1.js"></script>
    <script src="Scripts/jquery.cookie.js"></script>
    <script src="Scripts/bootstrap.js"></script>
    <script src="Scripts/bootstrap-filestyle.js"></script>
    <script src="Scripts/jquery-ui-1.12.1.js"></script>
    <script src="Scripts/jvfloat.js"></script>
    <script src="Scripts/bootstrap-datepicker.js"></script>
     <script src="Scripts/bootstrap-datepicker-thai.js"></script>
    <script src="Scripts/locales/bootstrap-datepicker.th.js"></script>
    

    <script src="Scripts/tinymce/tinymce.js"></script>
    <script src="Scripts/main.js"></script>

    <style>
.main-div {
  background: #ffffff none repeat scroll 0 0;
  border-radius: 2px;
  margin: 10px auto 30px;
  max-width: 400px;
  padding: 50px 70px 70px 71px;
}

.login-form .form-group {
  margin-bottom:10px;
}
.login-form{ text-align:center;}
.forgot a {
  color: #777777;
  font-size: 14px;
  text-decoration: underline;
}
.login-form  .btn.btn-primary {
  background: #5BC0DE none repeat scroll 0 0;
  border-color: #808080;
  color: #ffffff;
  font-size: 14px;
  width: 100%;
  height: 50px;
  line-height: 50px;
  padding: 0;
}
.forgot {
  text-align: left; margin-bottom:30px;
}
.botto-text {
  color: #ffffff;
  font-size: 14px;
  margin: auto;
}
.login-form .btn.btn-primary.reset {
  background: #ff9900 none repeat scroll 0 0;
}
.back { text-align: left; margin-top:10px;}
.back a {color: #444444; font-size: 13px;text-decoration: none;}
    </style>
</head>
<body id="LoginForm">
    <form id="form1" runat="server">
        <div class="container">

<div class="login-form">
    <div class="main-div">
   <div class="form-group">
       <img src="Content/images/ptt-tank-logo.jpg" style="width:200px" />
      <br />
      <br />
      <br />
            <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" placeholder="User Name" ></asp:TextBox>
          

        </div>

        <div class="form-group">
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" placeholder="Password" TextMode="Password" ></asp:TextBox>

        </div>
      
        <button type="submit" class="btn btn-primary btn-login">Login</button>
    </div></div>
        </div>
    </form>
</body>
</html>
