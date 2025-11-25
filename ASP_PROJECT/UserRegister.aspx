<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserRegister.aspx.cs" Inherits="ASP_PROJECT.UserRegister" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Registration</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f0f3f5;
            margin: 0;
            padding: 0;
        }

        .register-container {
            width: 360px; /* compact width */
            background-color: #ffffff;
            margin: 30px auto;
            padding: 20px 28px;
            border-radius: 10px;
            box-shadow: 0 0 10px rgba(0,0,0,0.15);
        }

        h2 {
            text-align: center;
            margin-bottom: 15px;
            color: #222;
            font-size: 18px;
        }

        .form-group {
            margin-bottom: 12px; /* reduced to fit single page */
        }

        label {
            display: block;
            font-weight: bold;
            margin-bottom: 3px;
            color: #333;
            font-size: 13px;
        }

        input[type="text"],
        input[type="password"],
        textarea,
        select {
            width: 100%;
            padding: 6px 8px;
            border: 1px solid #ccc;
            border-radius: 5px;
            font-size: 13px;
        }

        textarea {
            resize: none;
        }

        .validator {
            display: block;
            color: red;
            font-size: 11px;
            min-height: 12px; /* keeps line stable */
        }

        .btn {
            width: 100%;
            background-color: #007BFF;
            color: white;
            border: none;
            padding: 7px;
            border-radius: 5px;
            font-size: 14px;
            cursor: pointer;
            margin-top: 4px;
        }

        .btn:hover {
            background-color: #0056b3;
        }

        .link {
            text-align: center;
            margin-top: 8px;
        }

        .link a {
            color: #007BFF;
            text-decoration: none;
            font-size: 12.5px;
        }

        .link a:hover {
            text-decoration: underline;
        }

        #Label14 {
            display: block;
            text-align: center;
            margin-top: 5px;
            font-size: 12.5px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="register-container">
            <h2>User Registration</h2>

            <div class="form-group">
                <label>Name</label>
                <asp:TextBox ID="TextBox1" runat="server" />
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                    ControlToValidate="TextBox1" ErrorMessage="Must enter the name" CssClass="validator" />
            </div>

            <div class="form-group">
                <label>Age</label>
                <asp:TextBox ID="TextBox2" runat="server" />
                <asp:RangeValidator ID="RangeValidator1" runat="server"
                    ControlToValidate="TextBox2" MinimumValue="18" MaximumValue="60"
                    Type="Integer" ErrorMessage="Age between 18 and 60" CssClass="validator" />
            </div>

            <div class="form-group">
                <label>Email</label>
                <asp:TextBox ID="TextBox3" runat="server" />
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                    ControlToValidate="TextBox3"
                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                    ErrorMessage="Enter valid mail id" CssClass="validator" />
            </div>

            <div class="form-group">
                <label>Address</label>
                <asp:TextBox ID="TextBox4" runat="server" TextMode="MultiLine" Rows="2" />
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                    ControlToValidate="TextBox4" ErrorMessage="Must provide an address" CssClass="validator" />
            </div>

            <div class="form-group">
                <label>Phone</label>
                <asp:TextBox ID="TextBox5" runat="server" />
                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server"
                    ControlToValidate="TextBox5" ValidationExpression="^[6789]\d{9}$"
                    ErrorMessage="Enter valid phone number" CssClass="validator" />
            </div>

            <div class="form-group">
                <label>Location</label>
                <asp:TextBox ID="TextBox6" runat="server" />
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                    ControlToValidate="TextBox6" ErrorMessage="Must provide a location" CssClass="validator" />
            </div>

            <div class="form-group">
                <label>Pincode</label>
                <asp:TextBox ID="TextBox7" runat="server" />
                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server"
                    ControlToValidate="TextBox7" ValidationExpression="^[1-9][0-9]{5}$"
                    ErrorMessage="Enter valid pincode" CssClass="validator" />
            </div>

            <div class="form-group">
                <label>State</label>
                <asp:DropDownList ID="DropDownList1" runat="server"
                    AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" />
            </div>

            <div class="form-group">
                <label>District</label>
                <asp:DropDownList ID="DropDownList2" runat="server" />
            </div>

            <div class="form-group">
                <label>Username</label>
                <asp:TextBox ID="TextBox8" runat="server" AutoPostBack="True" OnTextChanged="TextBox8_TextChanged" />
                <asp:Label ID="Label12" runat="server" Visible="False" CssClass="validator"></asp:Label>
            </div>

            <div class="form-group">
                <label>Password</label>
                <asp:TextBox ID="TextBox9" runat="server" TextMode="Password" />
            </div>

            <div class="form-group">
                <label>Confirm Password</label>
                <asp:TextBox ID="TextBox10" runat="server" TextMode="Password" />
                <asp:CompareValidator ID="CompareValidator1" runat="server"
                    ControlToValidate="TextBox10" ControlToCompare="TextBox9"
                    ErrorMessage="Password mismatch" CssClass="validator" />
            </div>

            <asp:Button ID="Button1" runat="server" CssClass="btn" Text="Sign Up" OnClick="Button1_Click" />
            <asp:Label ID="Label14" runat="server" ForeColor="Black" CssClass="validator"></asp:Label>

            <div class="link">
           <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="False" OnClick="LinkButton1_Click">Already have an account?</asp:LinkButton>
            </div>
        </div>
    </form>
</body>
</html>