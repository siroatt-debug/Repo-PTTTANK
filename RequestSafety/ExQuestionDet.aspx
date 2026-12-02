<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ExQuestionDet.aspx.cs" Inherits="RequestSafety.ExQuestionDet" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="wrapper">
        <div id="main-wrapper" class="col-lg-12 pull-left" onscroll="fScroll(this);">
            <div id="scrollpage" class="container">

                <img src="Content/images/ptt-tank-logo.jpg" style="width:170px"/><br /><br />
                <div class="row mb-1">
                    <div class="col-lg-12">
                        <h3>เพิ่ม-แก้ไข ข้อสอบแบบทดสอบออนไลน์ <span class="toggle-button" style="display: inline-block; cursor: pointer; display: none"
                            data-toggle="tooltip" data-placement="right" title="Click to toggle sidebar"><i class="fa fa-question-circle-o"></i>
                        </span></h3>
                    </div>
                </div>
                <asp:HiddenField ID="HiddenField1" Value="1" runat="server" />
                <div class="row mb-1">
                    <div class="col-lg-12">
                        <asp:FormView ID="FormView1" runat="server" CssClass="form-horizontal" DataKeyNames="QDID" DataSourceID="SqlDataSource2" OnItemInserted="FormView1_ItemInserted" Width="100%" OnItemUpdated="FormView1_ItemUpdated" OnDataBound="FormView1_DataBound">
                            <EditItemTemplate>
                                
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">ข้อที่</label>
                                    <div class="col-md-4">
                                        <asp:TextBox ID="NoTextBox" runat="server" CssClass="form-control" Text='<%# Bind("No") %>' />
                                    </div>
                                    <div class="col-md-5">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*กรุณากรอกข้อมูล" ControlToValidate="NoTextBox" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="*กรุณากรอกข้อมูลชนิดตัวเลข" ControlToValidate="NoTextBox" ForeColor="Red" Operator="DataTypeCheck" Type="Integer" Display="Dynamic"></asp:CompareValidator>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">คำถาม</label>
                                    <div class="col-md-4">
                                        <asp:TextBox ID="QuestionTextBox" runat="server" CssClass="form-control" Text='<%# Bind("Question") %>' />
                                    </div>
                                    <div class="col-md-5">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*กรุณากรอกข้อมูล" ControlToValidate="QuestionTextBox" ForeColor="Red"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="row">
                                <div class="col-md-3">
                                    ตัวเลือกตอบ
                                </div>
                                <div class="col-md-9 table-responsive">
                                    <asp:LinkButton ID="LinkButton2" CssClass="btn" OnClick="LinkButton2_Click" runat="server">เพิ่มตัวเลือกตอบ</asp:LinkButton>
                                    <asp:GridView ID="GridView2" runat="server" CssClass="table table-striped table-hover" BorderColor="#DDDDDD" BorderWidth="1px" AutoGenerateColumns="False" DataKeyNames="CID" DataSourceID="SqlDataSource3" Width="100%" OnRowCancelingEdit="GridView2_RowCancelingEdit" OnRowEditing="GridView2_RowEditing" OnRowUpdated="GridView2_RowUpdated">
                                        <Columns>
                                            <asp:TemplateField ShowHeader="False">
                                            <EditItemTemplate>
                                                <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Content/images/yes.png" CausesValidation="True" CommandName="Update" Text="บันทึก" />
                                                &nbsp;<asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/Content/images/cancel.png" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:ImageButton ID="ImageButton3" runat="server" ImageUrl="~/Content/images/if__3ui_2303108.png" CausesValidation="False" CommandName="Edit" Text="แก้ไข" />
                                                <asp:ImageButton ID="ImageButton4" runat="server" ImageUrl="~/Content/images/if__18ui_2303123.png" CausesValidation="False" CommandName="Delete" OnClientClick="return confirm('คุณต้องการลบข้อมูลนี้?');"  Text="ลบ" />
                                            </ItemTemplate>
                                            <ItemStyle Width="65px" />
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="CNo" HeaderText="ลำดับที่" SortExpression="CNo" />
                                            <asp:BoundField DataField="Choice" HeaderText="คำตอบ" SortExpression="Choice" />
                                            <asp:BoundField DataField="Score" HeaderText="คะแนน" SortExpression="Score" />
                                        </Columns>
                                    </asp:GridView>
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
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">ข้อที่</label>
                                    <div class="col-md-4">
                                        <asp:TextBox ID="NoTextBoxIns" runat="server" CssClass="form-control" Text='<%# Bind("No") %>' />
                                    </div>
                                    <div class="col-md-5">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*กรุณากรอกข้อมูล" ControlToValidate="NoTextBoxIns" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="*กรุณากรอกข้อมูลชนิดตัวเลข" ControlToValidate="NoTextBoxIns" ForeColor="Red" Operator="DataTypeCheck" Type="Integer" Display="Dynamic"></asp:CompareValidator>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <label for="SchoolIDTextBox" class="col-md-3 control-label">คำถาม</label>
                                    <div class="col-md-4">
                                        <asp:TextBox ID="QuestionTextBox" runat="server" CssClass="form-control" Text='<%# Bind("Question") %>' />
                                    </div>
                                    <div class="col-md-5">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*กรุณากรอกข้อมูล" ControlToValidate="QuestionTextBox" ForeColor="Red"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="form-group row">
                                    <div class="col-md-3"></div>
                                    <div class="col-md-4">
                                <asp:LinkButton ID="InsertButton" CssClass="btn btn-success"  runat="server" CausesValidation="True" CommandName="Insert" Text="บันทึกข้อมูล" />
                                &nbsp;<asp:LinkButton ID="InsertCancelButton" CssClass="btn btn-danger" runat="server" CausesValidation="False" CommandName="Cancel" Text="ยกเลิก" />
                                    </div>
                                </div>
                            </InsertItemTemplate>
                            <ItemTemplate>

                            </ItemTemplate>
                        </asp:FormView>

                    </div>
                    <div class="col-lg-12">
                        <div style="margin:10px 0">
                            <asp:LinkButton ID="LinkButton1" runat="server" CssClass="btn btn-primary" OnClick="LinkButton1_Click">เพิ่มข้อสอบ</asp:LinkButton>
                        </div>
                        <div class="table-responsive">
                            <asp:GridView ID="GridView1" runat="server" DataSourceID="SqlDataSource1" AutoGenerateColumns="False" CssClass="table table-striped table-hover" BorderColor="#DDDDDD" BorderWidth="1px" DataKeyNames="qdid" OnRowCommand="GridView1_RowCommand" OnRowDataBound="GridView1_RowDataBound" OnRowCancelingEdit="GridView1_RowCancelingEdit" OnRowEditing="GridView1_RowEditing" OnRowUpdated="GridView1_RowUpdated">
                                <Columns>
                                    <asp:TemplateField ShowHeader="False">
                                    <EditItemTemplate>
                                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Content/images/yes.png" CausesValidation="True" CommandName="Update" Text="บันทึก" />
                                        &nbsp;<asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/Content/images/cancel.png" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:ImageButton ID="ImageButton3" runat="server" ImageUrl="~/Content/images/if__3ui_2303108.png" CausesValidation="False" CommandName="Edit" CommandArgument='<%#((GridViewRow)Container).RowIndex%>' Text="แก้ไข" />
                                        <asp:ImageButton ID="ImageButton4" runat="server" ImageUrl="~/Content/images/if__18ui_2303123.png" CausesValidation="False" CommandName="Delete" OnClientClick="return confirm('คุณต้องการลบข้อมูลนี้?');"  Text="ลบ" />
                                    </ItemTemplate>
                                    <ItemStyle Width="65px" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="No" HeaderText="ข้อที่" SortExpression="No" >
                                    <ItemStyle Width="100px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Question" HeaderText="คำถาม" SortExpression="Question" >
                                    <ControlStyle Width="400px" />
                                    </asp:BoundField>
                                    <asp:TemplateField ShowHeader="False">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btExCh" CssClass="btn btn-primary btn-sm" runat="server" CausesValidation="false" CommandName="ExCh" CommandArgument='<%#((GridViewRow)Container).RowIndex%>' Text="ตัวเลือกตอบ"></asp:LinkButton>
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
        DeleteCommand="DELETE FROM [EX_QuestionDet] WHERE [QDID] = @QDID" 
        SelectCommand="SELECT [QDID], [No], [Question], [QHID] FROM [EX_QuestionDet] WHERE ([QHID] = @QHID) ORDER BY [No]" 
        InsertCommand="INSERT INTO [EX_QuestionDet] ([No], [Question], [QHID]) VALUES (@No, @Question, @QHID)" 
        UpdateCommand="UPDATE [EX_QuestionDet] SET [No] = @No, [Question] = @Question WHERE [QDID] = @QDID">
        <DeleteParameters>
            <asp:Parameter Name="QDID" Type="Int64" />
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Name="No" Type="Int32" />
            <asp:Parameter Name="Question" Type="String" />
            <asp:Parameter Name="QHID" Type="Int64" />
        </InsertParameters>
        <SelectParameters>
            <asp:QueryStringParameter Name="QHID" QueryStringField="qhid" Type="Int64" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="No" Type="Int32" />
            <asp:Parameter Name="Question" Type="String" />
            <asp:Parameter Name="QDID" Type="Int64" />
        </UpdateParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:dbconnection %>" 
        DeleteCommand="DELETE FROM [EX_QuestionDet] WHERE [QDID] = @QDID" 
        InsertCommand="INSERT INTO [EX_QuestionDet] ([QHID], [No], [Question]) VALUES (@QHID, @No, @Question)" 
        SelectCommand="SELECT [QDID], [QHID], [No], [Question] FROM [EX_QuestionDet] WHERE ([QDID] = @QDID) ORDER BY [No]" 
        UpdateCommand="UPDATE [EX_QuestionDet] SET [No] = @No, [Question] = @Question WHERE [QDID] = @QDID">
        <DeleteParameters>
            <asp:Parameter Name="QDID" Type="Int64" />
        </DeleteParameters>
        <InsertParameters>
            <asp:QueryStringParameter Name="QHID" QueryStringField="qhid" Type="Int64" />
            <asp:Parameter Name="No" Type="Int32" />
            <asp:Parameter Name="Question" Type="String" />
        </InsertParameters>
        <SelectParameters>
            <asp:Parameter Name="QDID" Type="Int64" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="No" Type="Int32" />
            <asp:Parameter Name="Question" Type="String" />
            <asp:Parameter Name="QDID" Type="Int64" />
        </UpdateParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDataSource3" runat="server" ConnectionString="<%$ ConnectionStrings:dbconnection %>" 
        DeleteCommand="DELETE FROM [EX_QuestionChoice] WHERE [CID] = @CID" 
        InsertCommand="INSERT INTO [EX_QuestionChoice] ([QDID], [CNo], [Choice], [Score]) VALUES (@QDID, @CNo, @Choice, @Score)" 
        SelectCommand="SELECT [CID], [QDID], [CNo], [Choice], [Score] FROM [EX_QuestionChoice] WHERE ([QDID] = @QDID) ORDER BY [CNo]" 
        UpdateCommand="UPDATE [EX_QuestionChoice] SET [CNo] = @CNo, [Choice] = @Choice, [Score] = @Score WHERE [CID] = @CID">
        <DeleteParameters>
            <asp:Parameter Name="CID" Type="Int64" />
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Name="QDID" Type="Int64" />
            <asp:Parameter Name="CNo" Type="String" />
            <asp:Parameter Name="Choice" Type="String" />
            <asp:Parameter Name="Score" Type="Int32" />
        </InsertParameters>
        <SelectParameters>
            <asp:ControlParameter ControlID="FormView1" Name="QDID" PropertyName="SelectedValue" Type="Int64" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="CNo" Type="String" />
            <asp:Parameter Name="Choice" Type="String" />
            <asp:Parameter Name="Score" Type="Int32" />
            <asp:Parameter Name="CID" Type="Int64" />
        </UpdateParameters>
    </asp:SqlDataSource>
</asp:Content>
