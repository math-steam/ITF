<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Admin_Login" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>中華民國國際跆拳道聯盟推廣協會 網站管理後台-登入頁</title>

<style type="text/css">
    h1 {
	padding-top: 20px;
	font-family: Arial, Helvetica, "微軟正黑體", "新細明體";
	background-color: #fda527;
	font-size: 1em;
	color: #fffccb;
	padding-left: 0px;
	height: 20px;
}
</style>

</head>
<body>
    <form id="form1" runat="server">
    <div align="center">
        <h1>中華民國國際跆拳道聯盟推廣協會 網站管理後台</h1>
       <p>帳號：<asp:TextBox ID="AccountText" runat="server"></asp:TextBox>
        </p>
       <p>密碼：<asp:TextBox ID="PasswordText" runat="server" TextMode="Password"></asp:TextBox>
        </p>
       <p><img src="BuildCaptcha.aspx" width="120" height="35" alt="彩色並有線條交錯的英數字驗證碼的圖"><input name="Again" type="submit" class="frombtn" id="Again" tabindex="9" value="重新產生驗證碼"></p>
       <p>請輸入驗證碼：<asp:TextBox ID="Verification" runat="server" MaxLength="15"></asp:TextBox></p>
       <p style="background-color: #C0C0C0">
           <asp:Button ID="LoginButton" runat="server" onclick="Login_Click" Text="登入系統" />
        </p>
    </div>
    </form>
</body>
</html>
