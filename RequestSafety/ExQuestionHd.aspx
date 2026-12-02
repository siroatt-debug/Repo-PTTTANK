<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ExQuestionHd.aspx.cs" Inherits="RequestSafety.ExQuestionHd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="wrapper">
        <div id="main-wrapper" class="col-lg-12 pull-left" onscroll="fScroll(this);">
            <div id="scrollpage" class="container">

                <img src="Content/images/ptt-tank-logo.jpg" style="width: 170px" /><br />
                <br />
                <div class="row mb-1">
                    <div class="col-lg-6">
                        <h3>เพิ่ม-แก้ไข แบบทดสอบออนไลน์ <span class="toggle-button" style="display: inline-block; cursor: pointer; display: none"
                            data-toggle="tooltip" data-placement="right" title="Click to toggle sidebar"><i class="fa fa-question-circle-o"></i>
                        </span></h3>
                    </div>
                </div>

                <div class="row mb-1">
                    <div class="col-lg-12">
                        <asp:FormView ID="FormView1" runat="server" DataKeyNames="QHID" CssClass="form-horizontal" DataSourceID="SqlDataSource2" OnItemInserted="FormView1_ItemInserted" Width="100%" OnItemUpdated="FormView1_ItemUpdated" OnItemCommand="FormView1_ItemCommand">
                            <EditItemTemplate>
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">ชื่อชุดแบบทดสอบ</label>
                                    <div class="col-md-7">
                                        <asp:TextBox ID="QHNameTextBox" CssClass="form-control" runat="server" Enabled="false" Text='<%# Bind("QHName") %>' />
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">ไฟล์วีดีโอ (ชนิดไฟล์ mp4 เท่านั้น)</label>
                                    <div class="col-md-4">
                                        <video id='my-video' class='video-js'
                                            controls
                                            preload='auto' width='<%# Eval("VdoW") %>' height='<%# Eval("VdoH") %>'
                                            poster='MY_VIDEO_POSTER.jpg' data-setup='{}'>
                                            <source src='<%# Eval("VdoPath") %>' type='video/mp4'>
                                            <p class='vjs-no-js'>
                                                To view this video please enable JavaScript, and consider upgrading to a web browser that
                                      <a href='https://videojs.com/html5-video-support/' target='_blank'>supports HTML5 video</a>
                                            </p>
                                        </video>
                                        <asp:Label ID="labVdo" runat="server" Text='<%# Eval("VdoPath") %>'></asp:Label><br />
                                        <asp:FileUpload ID="FileUpload1" runat="server" />
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">ความกว้างของไฟล์วีดีโอ (854)<span class="text-red">*</span></label>
                                    <div class="col-md-4">
                                        <asp:TextBox ID="tbVdoW" CssClass="form-control" runat="server" Text='<%# Eval("VdoW") %>' />
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">ความสูงของไฟล์วีดีโอ(640)<span class="text-red">*</span></label>
                                    <div class="col-md-4">
                                        <asp:TextBox ID="tbVdoH" CssClass="form-control" runat="server" Text='<%# Eval("VdoH") %>' />
                                    </div>
                                </div>

                                <div class="form-group row" style="margin-top: 10px">
                                    <div class="col-md-3"></div>
                                    <div class="col-md-4">
                                        <asp:LinkButton ID="btVdoSave" runat="server" CssClass="btn btn-success" CausesValidation="True" CommandName="vdoUpdate" Text="บันทึก" />
                                        &nbsp;<asp:LinkButton ID="btVdoCancel" runat="server" CssClass="btn btn-danger" CausesValidation="False" CommandName="Cancel" Text="ยกเลิก" />
                                    </div>
                                </div>
                                <div class="form-group row" style="margin-top: 10px">
                                    <div class="col-md-3"></div>
                                    <div class="col-md-4">
                                        <asp:Label ID="lbErr" runat="server" Text="" ForeColor="Red"></asp:Label>
                                    </div>
                                </div>
                            </EditItemTemplate>
                            <InsertItemTemplate>
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">ชื่อชุดแบบทดสอบ</label>
                                    <div class="col-md-6">
                                        <asp:TextBox ID="QHNameTextBox" CssClass="form-control" runat="server" Text='<%# Bind("QHName") %>' />
                                    </div>
                                    <div class="col-md-3">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*กรุณากรอกข้อมูล" ControlToValidate="QHNameTextBox" ForeColor="Red"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">เกณฑ์ผ่าน</label>
                                    <div class="col-md-4">
                                        <asp:TextBox ID="PassSCTextBox" CssClass="form-control" runat="server" Text='<%# Bind("PassSC") %>' />
                                    </div>
                                    <div class="col-md-5">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*กรุณากรอกข้อมูล" ControlToValidate="PassSCTextBox" ForeColor="Red"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <div class="col-md-3"></div>
                                    <div class="col-md-4">
                                        <asp:LinkButton ID="InsertButton" CssClass="btn btn-success" runat="server" CausesValidation="True" CommandName="Insert" Text="บันทึกข้อมูล" />
                                        &nbsp;<asp:LinkButton ID="InsertCancelButton" CssClass="btn btn-danger" runat="server" CausesValidation="False" CommandName="Cancel" Text="ยกเลิก" />

                                    </div>
                                </div>
                            </InsertItemTemplate>
                            <ItemTemplate>
                            </ItemTemplate>
                        </asp:FormView>
                    </div>
                    <div class="col-lg-12">
                        <div style="margin: 10px 0">
                            <asp:LinkButton ID="LinkButton1" runat="server" CssClass="btn btn-primary" OnClick="LinkButton1_Click">เพิ่มแบบทดสอบ</asp:LinkButton>
                        </div>
                        <div class="table-responsive">
                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table table-striped table-hover" DataKeyNames="QHID" DataSourceID="SqlDataSource1" Font-Size="14px" BorderColor="#DDDDDD" BorderWidth="1px" OnRowCommand="GridView1_RowCommand" OnRowDataBound="GridView1_RowDataBound">
                                <Columns>
                                    <asp:TemplateField ShowHeader="False">
                                        <EditItemTemplate>
                                            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Content/images/yes.png" CausesValidation="True" CommandName="Update" Text="บันทึก" />
                                            &nbsp;<asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/Content/images/cancel.png" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="ImageButton3" runat="server" ImageUrl="~/Content/images/if__3ui_2303108.png" CausesValidation="False" CommandName="Edit" Text="แก้ไข" />
                                            <asp:ImageButton ID="ImageButton4" runat="server" ImageUrl="~/Content/images/if__18ui_2303123.png" CausesValidation="False" CommandName="Delete" OnClientClick="return confirm('คุณต้องการลบข้อมูลนี้?');" Text="ลบ" />
                                        </ItemTemplate>
                                        <ItemStyle Width="65px" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="QHID" HeaderText="รหัสแบบทดสอบ" InsertVisible="False" ReadOnly="True" SortExpression="QHID" />
                                    <asp:BoundField DataField="QHName" HeaderText="ชื่อแบบทดสอบ" SortExpression="QHName">
                                        <ControlStyle Width="400px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="PassSC" HeaderText="เกณฑ์ผ่าน(คะแนน)" SortExpression="PassSC" />
                                    <asp:TemplateField HeaderText="ชุดที่เลือก">
                                        <ItemStyle Width="75px" HorizontalAlign="Center" />
                                        <ItemTemplate>
                                            <asp:Image ID="Image1" ImageUrl='<%#Eval("img","~/Content/images/{0}")%>' runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ShowHeader="False">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btExVdo" CssClass="btn btn-primary btn-sm" runat="server" CausesValidation="false" CommandName="ExVdo" CommandArgument='<%#((GridViewRow)Container).RowIndex%>' Text="วีดีโอ"></asp:LinkButton>
                                            <asp:LinkButton ID="btExDet" CssClass="btn btn-primary btn-sm" runat="server" CausesValidation="false" CommandName="ExDet" CommandArgument='<%#((GridViewRow)Container).RowIndex%>' Text="ข้อสอบ"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:dbconnection %>"
        DeleteCommand="DELETE FROM [EX_QuestionHd] WHERE [QHID] = @QHID"
        InsertCommand="INSERT INTO [EX_QuestionHd] ([QHName], [PassSC]) VALUES (@QHName, @PassSC)"
        SelectCommand="SELECT qh.QHID, qh.QHName, qh.PassSC ,iif(isnull(conf.confid,0)>0,'yes.png','emp.png') as img FROM EX_QuestionHd qh left outer join ex_config conf on conf.qhid=qh.qhid"
        UpdateCommand="UPDATE [EX_QuestionHd] SET [QHName] = @QHName, [PassSC] = @PassSC WHERE [QHID] = @QHID">
        <DeleteParameters>
            <asp:Parameter Name="QHID" Type="Int64" />
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Name="QHName" Type="String" />
            <asp:Parameter Name="PassSC" Type="Int32" />
        </InsertParameters>
        <UpdateParameters>
            <asp:Parameter Name="QHName" Type="String" />
            <asp:Parameter Name="PassSC" Type="Int32" />
            <asp:Parameter Name="QHID" Type="Int64" />
        </UpdateParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:dbconnection %>"
        DeleteCommand="DELETE FROM [EX_QuestionHd] WHERE [QHID] = @QHID"
        InsertCommand="INSERT INTO [EX_QuestionHd] ([QHName], [PassSC]) VALUES (@QHName, @PassSC)"
        SelectCommand="SELECT [QHID], [QHName], [PassSC], [VdoPath], [VdoW], [VdoH] FROM [EX_QuestionHd] WHERE ([QHID] = @QHID) ORDER BY [QHID]"
        UpdateCommand="UPDATE [EX_QuestionHd] SET [QHName] = @QHName, [PassSC] = @PassSC WHERE [QHID] = @QHID">
        <DeleteParameters>
            <asp:Parameter Name="QHID" Type="Int64" />
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Name="QHName" Type="String" />
            <asp:Parameter Name="PassSC" Type="Int32" />
        </InsertParameters>
        <SelectParameters>
            <asp:Parameter Name="QHID" Type="Int64" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="QHName" Type="String" />
            <asp:Parameter Name="PassSC" Type="Int32" />
            <asp:Parameter Name="QHID" Type="Int64" />
        </UpdateParameters>
    </asp:SqlDataSource>
</asp:Content>
