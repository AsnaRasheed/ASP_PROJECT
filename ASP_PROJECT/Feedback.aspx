<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Feedback.aspx.cs" Inherits="ASP_PROJECT.Feedback" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Feedback</title>
    <style>
        body {
            background:#eef3f9;
            font-family:'Segoe UI',sans-serif;
        }
        .feedback-container {
            max-width:420px;
            margin:40px auto;
            padding:28px 20px;
            background:linear-gradient(120deg,#fafdff 0%,#e5edf7 100%);
            border-radius:12px;
            box-shadow:0 6px 16px rgba(54,67,145,0.10);
        }
        .feedback-container h2 {
            text-align:center;
            color:#284168;
            margin-bottom:16px;
        }
        .feedback-container label {
            display:block;
            margin-bottom:8px;
            color:#4a5571;
            font-size:1.06rem;
        }
        .feedback-container textarea, .feedback-container input[type="text"] {
            width:100%;
            padding:13px;
            border:1px solid #c7d0dc;
            border-radius:7px;
            margin-bottom:18px;
            font-size:1rem;
            resize:vertical;
        }
        .feedback-container .btn {
            width:100%;
            background:#446cdf;
            color:white;
            padding:14px 0;
            border:none;
            border-radius:8px;
            font-size:1.08rem;
            font-weight:500;
            box-shadow:0 2px 8px rgba(68,108,223,0.08);
            cursor:pointer;
            margin-bottom:5px;
        }
        .feedback-container .msg-label {
            display:block;
            color:#21936b;
            text-align:center;
            margin-bottom:14px;
        }
    </style>
</head>
<body>
   <form id="form1" runat="server">
        <div class="feedback-container">
            <h2>Feedback Form</h2>
            <asp:Label ID="lblMsg" runat="server" Text="Thank you for your feedback!"
                CssClass="msg-label" Visible="false" />
            <label for="txtFeedback">Your feedback:</label>
            <asp:TextBox ID="txtFeedback" runat="server" TextMode="MultiLine" Rows="5"
                placeholder="How was your experience? What can we improve?" />
            <asp:RequiredFieldValidator ID="rfvFeedback" runat="server"
                ControlToValidate="txtFeedback"
                ErrorMessage="Please enter your feedback."
                Display="Dynamic"
                ForeColor="Red" />
            <asp:Button ID="btnSubmit" runat="server" Text="Send Feedback"
                CssClass="btn" OnClick="btnSubmit_Click1" />
            <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="False" PostBackUrl="~/UserHome.aspx">Skip Feedback</asp:LinkButton>
            <br />
        </div>
    </form>
</body>
</html>