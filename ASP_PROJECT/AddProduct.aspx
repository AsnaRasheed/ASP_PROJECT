<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddProduct.aspx.cs" Inherits="ASP_PROJECT.AddProduct" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Add Product</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f5f6f7;
        }
        .form-container {
            width: 420px;
            margin: 50px auto;
            padding: 20px;
            border: 1px solid #ddd;
            border-radius: 8px;
            background: #fff;
            box-shadow: 0 0 8px rgba(0,0,0,0.1);
        }
        h2 {
            text-align: center;
            margin-bottom: 20px;
        }
        .form-group {
            margin-bottom: 12px;
        }
        label {
            display: block;
            margin-bottom: 5px;
            font-weight: bold;
        }
        input[type=text], textarea, select {
            width: 100%;
            padding: 6px;
            border: 1px solid #ccc;
            border-radius: 4px;
        }
        .btn {
            width: 100%;
            padding: 8px;
            margin-top: 12px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
        }
        .btn-save {
            background-color: #00bfff;
            color: white;
        }
        .btn-back {
            background: none;
            border: none;
            color: #007bff;
            text-align: center;
            display: block;
            margin-top: 10px;
            cursor: pointer;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="form-container">
            <h2>Add Product</h2>

            <div class="form-group">
                <label>Category</label>
                <asp:DropDownList ID="DropDownList1" runat="server"></asp:DropDownList>
            </div>

            <div class="form-group">
                <label>Product Name</label>
                <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Image</label>
                <asp:FileUpload ID="FileUpload1" runat="server" />
            </div>

            <div class="form-group">
                <label>Description</label>
                <asp:TextBox ID="TextBox2" runat="server" TextMode="MultiLine" Rows="3"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Price</label>
                <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Stock</label>
                <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Status</label>
                <asp:DropDownList ID="DropDownList2" runat="server">
                    <asp:ListItem Value="Available">Available</asp:ListItem>
                    <asp:ListItem Value="Unavailable">Unavailable</asp:ListItem>
                </asp:DropDownList>
            </div>

            <asp:Button ID="Button1" runat="server" Text="Add Product" CssClass="btn btn-save" OnClick="Button1_Click" />

              <asp:Label ID="Label8" runat="server" Text="Label" Visible="False"></asp:Label>
            <asp:LinkButton ID="LinkButton1" runat="server" PostBackUrl="~/AdminHome.aspx" CssClass="btn-back">
                Go back
            </asp:LinkButton>

          
        </div>
    </form>
</body>
</html>
