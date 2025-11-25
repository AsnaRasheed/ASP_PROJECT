<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BillView.aspx.cs" Inherits="ASP_PROJECT.BillView" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
      <style>
        .bill-container {
            max-width: 800px;
            margin: 30px auto;
            padding: 20px;
            border: 1px solid #ddd;
            background-color: #fff;
        }
        .bill-header {
            text-align: center;
            margin-bottom: 30px;
        }
        .bill-table {
            width: 100%;
            border-collapse: collapse;
        }
        .bill-table th, .bill-table td {
            border: 1px solid #ddd;
            padding: 10px;
            text-align: center;
        }
        .total-row {
            font-weight: bold;
        }
        .customer-info {
            margin-bottom: 20px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        
            <div class="bill-container">
        <div class="bill-header">
            <h2>Bill</h2>
             <asp:Label ID="lblOrderDate" runat="server" Text=""></asp:Label>
       
        </div>

        <div class="customer-info">
            <h4>Customer Details</h4>
            <p><strong>Name:</strong> <asp:Label ID="lblCustomerName" runat="server" /></p>
            <p><strong>Email:</strong> <asp:Label ID="lblCustomerEmail" runat="server" /></p>
            <p><strong>Address:</strong> <asp:Label ID="lblCustomerAddress" runat="server" /></p>
            <p><strong>Phone:</strong> <asp:Label ID="lblCustomerphone" runat="server" /></p>
        </div>

        <h4>Order Details</h4>
        <asp:GridView ID="gridview1" runat="server" AutoGenerateColumns="False" CssClass="bill-table">
            <Columns>
                <asp:BoundField DataField="Product_Name" HeaderText="Product Name" />
                <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                <asp:BoundField DataField="product_Price" HeaderText="Unit Price" />
                <asp:BoundField DataField="SubTotal" HeaderText="Total" />
            </Columns>
        </asp:GridView>

        <br />
        <table style="width:100%;">
            <tr class="total-row">
                <td style="text-align:right;">Grand Total:</td>
                <td style="width:150px;text-align:center;">
                    <asp:Label ID="lblGrandTotal" runat="server" Text=""></asp:Label>
                </td>
            </tr>
        </table>

        <br />
        <div style="text-align:center;">
            <asp:Button ID="btnPrint" runat="server" Text="Print Bill" CssClass="btn btn-primary" OnClick="btnPrint_Click" />
        </div>
    </div>
       
    </form>
</body>
</html>
