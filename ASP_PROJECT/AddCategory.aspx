<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddCategory.aspx.cs" Inherits="ASP_PROJECT.AddCategory" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Add Category</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background: #f4f4f9;
            margin: 0;
            padding: 0;
        }
        .form-container {
            width: 400px;
            margin: 60px auto;
            background: #fff;
            padding: 25px 30px;
            border-radius: 10px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.1);
        }
        h2 {
            text-align: center;
            margin-bottom: 25px;
            color: #333;
        }
        label {
            font-weight: bold;
            display: block;
            margin-bottom: 5px;
            color: #555;
        }
        .form-control {
            width: 100%;
            padding: 8px;
            margin-bottom: 18px;
            border: 1px solid #ccc;
            border-radius: 6px;
            box-sizing: border-box;
        }
        .btn {
            width: 100%;
            padding: 10px;
            background: #007bff;
            color: #fff;
            font-size: 16px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
        }
        .btn:hover {
            background: #0056b3;
        }
        .message {
            text-align: center;
            margin-top: 10px;
            font-weight: bold;
            color: black;
        }
        .link-back {
            display: block;
            text-align: center;
            margin-top: 12px;
            text-decoration: none;
            color: #007bff;
        }
        .link-back:hover {
            text-decoration: underline;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="form-container">
            <h2>Add Category</h2>

            <label for="TextBox1">Category Name</label>
            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control"></asp:TextBox>

            <label for="FileUpload1">Image</label>
            <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" />

            <label for="TextBox2">Description</label>
            <asp:TextBox ID="TextBox2" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>

            <label for="DropDownList1">Status</label>
            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                <asp:ListItem>Available</asp:ListItem>
                <asp:ListItem>Unavailable</asp:ListItem>
            </asp:DropDownList>

            <asp:Button ID="Button1" runat="server" Text="Save Category" CssClass="btn" OnClick="Button1_Click" />

            <asp:Label ID="Label5" runat="server" CssClass="message" Visible="False"></asp:Label>

            <asp:LinkButton ID="LinkButton1" runat="server" PostBackUrl="~/AdminHome.aspx" OnClick="LinkButton1_Click" CssClass="link-back">
                Go back
            </asp:LinkButton>
        </div>
    </form>
</body>
</html>
