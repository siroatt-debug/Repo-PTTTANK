<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ExConfig.aspx.cs" Inherits="RequestSafety.ExConfig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="wrapper">
        <div id="main-wrapper" class="col-lg-12 pull-left" onscroll="fScroll(this);">
            <div id="scrollpage" class="container">

                <img src="Content/images/ptt-tank-logo.jpg" style="width:170px"/><br /><br />
                <div class="row mb-1">
                    <div class="col-lg-6">
                        <h3>ตั้งค่า แบบทดสอบออนไลน์ <span class="toggle-button" style="display: inline-block; cursor: pointer; display: none"
                            data-toggle="tooltip" data-placement="right" title="Click to toggle sidebar"><i class="fa fa-question-circle-o"></i>
                        </span></h3>
                    </div>
                </div>

                <div class="row mb-1" style="margin-top:30px">
                    <div class="col-lg-12">
                        <asp:FormView ID="FormView1" runat="server" DataKeyNames="ConfID" DataSourceID="SqlDataSource1">
                            <EditItemTemplate>
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">แบบทดสอบ</label>
                                    <div class="col-md-4">
                                        <asp:DropDownList ID="DropDownList1" runat="server" DataSourceID="SqlDataSource2" DataTextField="QHName" DataValueField="QHID" SelectedValue='<%# Bind("QHID") %>'></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">สุ่มข้อสอบ</label>
                                    <div class="col-md-7">
                                        <asp:CheckBox ID="RandomCheckBox" runat="server" Checked='<%# Bind("Random") %>' />
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">สุ่มคำตอบ</label>
                                    <div class="col-md-7">
                                        <asp:CheckBox ID="CheckBox2" runat="server" Checked='<%# Bind("RandomChoice") %>' />
                                    </div>
                                </div>
                                <div class="form-group row" style="margin-top:10px">
                                    <div class="col-md-3"></div>
                                    <div class="col-md-4">
                                    <asp:LinkButton ID="UpdateButton" runat="server" CssClass="btn btn-success" CausesValidation="True" CommandName="Update" Text="บันทึก" />
                                &nbsp;<asp:LinkButton ID="UpdateCancelButton" runat="server" CssClass="btn btn-danger" CausesValidation="False" CommandName="Cancel" Text="ยกเลิก" />
                                    </div>
                                </div>
                            </EditItemTemplate>
                            <InsertItemTemplate>
                            </InsertItemTemplate>
                            <ItemTemplate>
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">แบบทดสอบ</label>
                                    <div class="col-md-4">
                                        <asp:DropDownList ID="DropDownList1" runat="server" Enabled="false" DataSourceID="SqlDataSource2" DataTextField="QHName" DataValueField="QHID" SelectedValue='<%# Bind("QHID") %>'></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">สุ่มข้อสอบ</label>
                                    <div class="col-md-7">
                                        <asp:CheckBox ID="RandomCheckBox" Enabled="false" runat="server" Checked='<%# Bind("Random") %>' />
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">สุ่มคำตอบ</label>
                                    <div class="col-md-7">
                                        <asp:CheckBox ID="CheckBox1" Enabled="false" runat="server" Checked='<%# Bind("RandomChoice") %>' />
                                    </div>
                                </div>
                                <div class="form-group row" style="margin-top:10px">
                                    <div class="col-md-3"></div>
                                    <div class="col-md-4">
                                <asp:LinkButton ID="EditButton" runat="server" CssClass="btn btn-primary" CausesValidation="False" CommandName="Edit" Text="แก้ไข" />
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:FormView>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:dbconnection %>" 
        DeleteCommand="DELETE FROM [EX_Config] WHERE [ConfID] = @ConfID" 
        InsertCommand="INSERT INTO [EX_Config] ([ConfID], [QHID], [Random], [RandomChoice]) VALUES (@ConfID, @QHID, @Random)" 
        SelectCommand="SELECT [ConfID], [QHID], [Random], [RandomChoice] FROM [EX_Config]" 
        UpdateCommand="UPDATE [EX_Config] SET [QHID] = @QHID, [Random] = @Random, [RandomChoice] = @RandomChoice WHERE [ConfID] = @ConfID">
        <DeleteParameters>
            <asp:Parameter Name="ConfID" Type="Int32" />
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Name="ConfID" Type="Int32" />
            <asp:Parameter Name="QHID" Type="Int64" />
            <asp:Parameter Name="Random" Type="Boolean" />
        </InsertParameters>
        <UpdateParameters>
            <asp:Parameter Name="QHID" Type="Int64" />
            <asp:Parameter Name="Random" Type="Boolean" />
            <asp:Parameter Name="RandomChoice" Type="Boolean" />
            <asp:Parameter Name="ConfID" Type="Int32" />
        </UpdateParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:dbconnection %>" SelectCommand="SELECT [QHID], [QHName] FROM [EX_QuestionHd] ORDER BY [QHID]"></asp:SqlDataSource>
</asp:Content>
