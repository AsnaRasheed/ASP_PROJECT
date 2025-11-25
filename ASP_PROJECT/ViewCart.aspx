<%@ Page Title="" Language="C#" MasterPageFile="~/Site3.Master" AutoEventWireup="true" CodeBehind="ViewCart.aspx.cs" Inherits="ASP_PROJECT.Cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        body {
            color: black;
            font-family: Arial, sans-serif;
        }

        table {
            width: 100%;
        }

        .auto-style2 {
            width: 408px;
        }

        .auto-style3 {
            height: 21px;
            width: 408px;
        }

        /* GridView header */
        .gridview-header {
            background-color: #007bff;
            color: white;
            text-align: center;
            font-weight: bold;
        }

        /* GridView rows */
        .gridview-row {
            color: black;
            text-align: center;
        }

        /* Confirm button styling */
        .confirm-btn {
            background-color: #007bff;
            color: white;
            border: none;
            padding: 10px 25px;
            border-radius: 6px;
            font-size: 16px;
            cursor: pointer;
        }

        .confirm-btn:hover {
            background-color: #0056b3;
        }

        /* Labels */
        asp\:Label {
            color: black;
        }
        .auto-style4 {
            width: 316px;
        }
        .auto-style5 {
            height: 21px;
            width: 316px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table>
        <tr>
            <td class="auto-style4">
                &nbsp;</td>
            <td class="auto-style2">
                &nbsp;</td>
        </tr>

        <tr>
            <td class="auto-style4">
                &nbsp;</td>
            <td class="auto-style2">
                &nbsp;</td>
        </tr>

        <tr>
            <td class="auto-style5">
                &nbsp;</td>
            <td class="auto-style3">
                &nbsp;</td>
        </tr>

        <tr>
            <td class="auto-style4">
                &nbsp;</td>
            <td class="auto-style2">
                &nbsp;</td>
        </tr>

        <tr>
            <td class="auto-style4">
                <asp:Label ID="Label1" runat="server" Font-Size="XX-Large" ForeColor="Black" Text="Products"></asp:Label>
            </td>
            <td class="auto-style2">
                &nbsp;</td>
        </tr>

        <tr>
            <td class="auto-style4">
                &nbsp;</td>
            <td class="auto-style2">
                &nbsp;</td>
        </tr>

        <tr>
            <td class="auto-style4">
                <asp:Label ID="Label2" runat="server" Font-Size="XX-Large" ForeColor="Black" Text="Cart"></asp:Label>
            </td>
            <td class="auto-style2">
                &nbsp;</td>
        </tr>

        <tr>
            <td class="auto-style4">
                &nbsp;</td>
            <td class="auto-style2">
                &nbsp;</td>
        </tr>

        <tr>
            <td class="auto-style4">
                &nbsp;</td>
            <td class="auto-style2">
                &nbsp;</td>
        </tr>

        <tr>
            <td class="auto-style4">
               <asp:GridView ID="GridView1" runat="server" Height="243px" Width="1030px"
                CssClass="GridViewStyle"
                GridLines="None" AutoGenerateColumns="False" CellPadding="4" DataKeyNames="Cart_Id" ForeColor="#333333" OnRowCancelingEdit="GridView1_RowCancelingEdit" OnRowDeleting="GridView1_RowDeleting" OnRowEditing="GridView1_RowEditing" OnRowUpdating="GridView1_RowUpdating">
                <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                <Columns>
                    <asp:CommandField ShowEditButton="True" />
                    <asp:CommandField ShowDeleteButton="True" />
                    <asp:BoundField DataField="Product_Name" HeaderText="Product Name" />
                    <asp:BoundField DataField="Product_Price" HeaderText="Product price" />
                    <asp:ImageField DataImageUrlField="Product_Image" HeaderText="Product Image">
                        <ControlStyle Height="150px" Width="150px" />
                    </asp:ImageField>
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                    <asp:BoundField DataField="SubTotal" HeaderText="SubTotal" />
                </Columns>
                <EditRowStyle BackColor="#999999" />
                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
                <SortedAscendingCellStyle BackColor="#E9E7E2" />
                <SortedAscendingHeaderStyle BackColor="#506C8C" />
                <SortedDescendingCellStyle BackColor="#FFFDF8" />
                <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
            </asp:GridView> 
            </td>
            <td class="auto-style2">
                &nbsp;</td>
        </tr>

        <tr>
            <td class="auto-style4">
                &nbsp;</td>
            <td class="auto-style2">
                &nbsp;</td>
        </tr>

        <tr>
            <td class="auto-style4">
                <asp:Label ID="Label3" runat="server" ForeColor="Black" Text="Grand Total: "></asp:Label>
                <asp:Label ID="Label4" runat="server" ForeColor="Black" Text="₹"></asp:Label>
                <asp:Label ID="Label5" runat="server" ForeColor="Black" Text=""></asp:Label>
            </td>
            <td class="auto-style2">
                <asp:Button ID="Button1" runat="server" CssClass="confirm-btn" Text="Confirm Booking" OnClick="Button1_Click" />
                <asp:Label ID="Label6" runat="server" ForeColor="Black" Visible="False"></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>