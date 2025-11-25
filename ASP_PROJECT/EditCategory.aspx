<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditCategory.aspx.cs" Inherits="ASP_PROJECT.EditCategory" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            margin-left: 249px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <table class="auto-style1">
            <tr>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td>&nbsp;</td>
                <td>
                      <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="auto-style2"
    Width="594px" DataKeyNames="Category_Id"
    OnRowCancelingEdit="GridView1_RowCancelingEdit" 
    OnRowEditing="GridView1_RowEditing" 
    OnRowUpdating="GridView1_RowUpdating">
    <Columns>
        <asp:CommandField ShowEditButton="True" />
        <asp:BoundField DataField="Category_Name" HeaderText="Category name" />
        <asp:ImageField DataImageUrlField="Category_Image" HeaderText="Category image">
            <ControlStyle Height="150px" Width="150px" />
        </asp:ImageField>
        <asp:BoundField DataField="Category_Desc" HeaderText="Category description" />
        <asp:BoundField DataField="Category_Status" HeaderText="Category status" />
        <asp:TemplateField HeaderText="update image">
            <ItemTemplate>
                <!-- Optionally show current image or simply leave empty -->
            </ItemTemplate>
            <EditItemTemplate>
                <asp:FileUpload ID="FileUpload1" runat="server" />
                <asp:HiddenField ID="HiddenFieldOldImage" runat="server" Value='<%# Bind("Category_Image") %>' />
                <asp:Image ID="ImagePreview" runat="server" ImageUrl='<%# Bind("Category_Image") %>' Width="60px" />
            </EditItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>

                    </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td>&nbsp;</td>
                <td>
                    <br />
                    <asp:Label ID="Label1" runat="server" Height="43px" Text="Label" Width="297px" Visible="False"></asp:Label>
                    <br />
                    <br />
                </td>
                <td>&nbsp;</td>
            </tr>
        </table>
        <div>
            <asp:LinkButton ID="LinkButton1" runat="server" PostBackUrl="~/AdminHome.aspx">Go back</asp:LinkButton>
        </div>
    </form>
</body>
</html>