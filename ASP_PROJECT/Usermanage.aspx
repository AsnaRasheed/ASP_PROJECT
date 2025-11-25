<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Usermanage.aspx.cs" Inherits="ASP_PROJECT.Usermanage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>View Users</title>
    <link href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" rel="stylesheet"/>
    <style>
        .grid-container { max-width:750px; margin:40px auto; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="grid-container">
            <h2 class="text-center mb-4">Users List</h2>
            
            <br />
            <br />
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="User_Id" OnRowCancelingEdit="GridView1_RowCancelingEdit" OnRowEditing="GridView1_RowEditing" OnRowUpdating="GridView1_RowUpdating" Width="483px">
                            <Columns>
                                <asp:CommandField ShowEditButton="True" />
                                <asp:BoundField DataField="User_Name" HeaderText="Name" />
                                <asp:BoundField DataField="User_Email" HeaderText="Email" />
                                <asp:BoundField DataField="User_Phone" HeaderText="Phone" />
                                <asp:BoundField DataField="User_Status" HeaderText="Status" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:RadioButtonList ID="RadioButtonList1" runat="server">
                                            <asp:ListItem>active</asp:ListItem>
                                            <asp:ListItem>inactive</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                          
                        </asp:GridView>
                  <br />
            
        
    </form>
</body>
</html>