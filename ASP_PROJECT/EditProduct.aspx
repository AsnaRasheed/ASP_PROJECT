<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditProduct.aspx.cs" Inherits="ASP_PROJECT.EditProduct" %>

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
    Width="594px" DataKeyNames="Product_Id"
    OnRowCancelingEdit="GridView1_RowCancelingEdit" 
    OnRowEditing="GridView1_RowEditing" 
    OnRowUpdating="GridView1_RowUpdating">
    <Columns>
        <asp:CommandField ShowEditButton="True" />
        <asp:BoundField DataField="Product_Name" HeaderText="Product name" />
        <asp:ImageField DataImageUrlField="Product_Image" HeaderText="Product image">
            <ControlStyle Height="150px" Width="150px" />
        </asp:ImageField>
        <asp:BoundField DataField="Product_Desc" HeaderText="Product description" />
        <asp:BoundField DataField="Product_Status" HeaderText="Product status" />
        <asp:TemplateField HeaderText="update image">
            <ItemTemplate>
                <!-- Optionally show current image or simply leave empty -->
            </ItemTemplate>
            <EditItemTemplate>
                <asp:FileUpload ID="FileUpload1" runat="server" />
                <asp:HiddenField ID="HiddenFieldOldImage" runat="server" Value='<%# Bind("Product_Image") %>' />
                <asp:Image ID="ImagePreview" runat="server" ImageUrl='<%# Bind("Product_Image") %>' Width="60px" />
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