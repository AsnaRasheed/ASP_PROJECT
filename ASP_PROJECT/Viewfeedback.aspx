<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Viewfeedback.aspx.cs" Inherits="ASP_PROJECT.Viewfeedback" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Feedbacks</title>
    <link href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" rel="stylesheet"/>
    <style>
        .grid-container { max-width:700px; margin:40px auto; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="grid-container">
            <h2 class="text-center mb-4">User Feedbacks</h2>
            <asp:GridView ID="gridview1" runat="server" CssClass="table table-bordered table-striped" AutoGenerateColumns="False" DataKeyNames="Feedback_Id">
                <Columns>
                    <asp:BoundField DataField="User_Name" HeaderText="Username" />
                    <asp:BoundField DataField="Review_Message" HeaderText="Feedback" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:LinkButton ID="LinkButton1" runat="server" CommandArgument='<%# Eval("Feedback_Id") %>' OnCommand="LinkButton1_Command" Text='replay' ></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>