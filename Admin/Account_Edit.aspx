<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="Account_Edit.aspx.cs" Inherits="Admin_Account_Edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style type="text/css">
            
        #PageContent {
	    font-family: Arial, Helvetica, "微軟正黑體", "新細明體";
	    font-size: 1em;
	    color: #003399;
	    padding-top: 10px;
	    padding-left: 10px;
    }
    </style>

    <script language=javascript>
        function doPrint() {
            bdhtml = window.document.body.innerHTML;
            sprnstr = "<!--startprint-->";
            eprnstr = "<!--endprint-->";
            prnhtml = bdhtml.substr(bdhtml.indexOf(sprnstr) + 17);
            prnhtml = prnhtml.substring(0, prnhtml.indexOf(eprnstr));
            //prnhtml2 = "<form><input type=\"button\" value=\"回上一頁\" onclick=\"history.back()\"></form>"
            prnhtml2 = "<form><input type=\"button\" value=\"回上一頁\" onclick=\"history.go(0)\"></form>"
            window.document.body.innerHTML = prnhtml + prnhtml2;
            //window.document.body.innerHTML = prnhtml;
            window.print();
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div id="PageContent" >
<!--startprint-->
<a name="Title"></a><h2>修改帳號</h2>
<p>

<input id="PrintBtn" type="button" value="列印本頁" onclick="doPrint()" />&nbsp;&nbsp;

<asp:Button ID="GoBackBtn" runat="server" Text="回上一頁" onclick="GoBackBtn_Click" />
</p>


<p>
    <asp:Label ID="GroupsLb" runat="server" ForeColor="Red" Text="*"></asp:Label>
    帳號群組：<asp:DropDownList ID="GroupsDL" runat="server">
    </asp:DropDownList>
    </p>

<p>
    <asp:Label ID="AccountNameLb" runat="server" ForeColor="Red" Text="*"></asp:Label>
    帳號：<asp:TextBox ID="AccountNameTxt" runat="server" MaxLength="20"></asp:TextBox>
&nbsp;請輸入超過6碼的英數字。<asp:Button ID="AccountBtnSrc" runat="server" Text="帳號查詢" 
        onclick="AccountBtnSrc_Click" />
    </p>
<p>
    <asp:Label ID="PasswordLb" runat="server" ForeColor="Red" Text="*"></asp:Label>
    密碼：<asp:TextBox ID="PasswordTxt" runat="server" MaxLength="20" 
        TextMode="Password"></asp:TextBox>
&nbsp;請輸入超過8碼的英數字。</p>
<p>
    <asp:Label ID="PasswordLb2" runat="server" ForeColor="Red" Text="*"></asp:Label>
    密碼再確認：<asp:TextBox ID="PasswordTxt2" runat="server" MaxLength="20" 
        TextMode="Password"></asp:TextBox>
&nbsp;請再輸入一次密碼。</p>
<p>
    <asp:Label ID="CNameLb" runat="server" ForeColor="Red" Text="*"></asp:Label>
    名稱或名字：<asp:TextBox ID="CNameTxt" runat="server" MaxLength="30"></asp:TextBox>
    </p>
<p>
    <asp:Label ID="EmailLb" runat="server" ForeColor="Red" Text="*"></asp:Label>
    E-mail：<asp:TextBox ID="EmailTxt" runat="server" MaxLength="100" Width="254px"></asp:TextBox>
    </p>
<p>
    <asp:Label ID="Nu_Lb" runat="server" ForeColor="Red" Text="*"></asp:Label>
    資料排序：<asp:TextBox ID="Nu_Txt" runat="server" MaxLength="3" Width="65px"></asp:TextBox>
&nbsp;(請輸入不超過3個字元的數字，資料依數字由大至小排序。)</p>
<p>資料狀態：<asp:RadioButtonList ID="Status" runat="server" 
        RepeatDirection="Horizontal">
    <asp:ListItem Selected="True" Value="1">啟用</asp:ListItem>
    <asp:ListItem Value="2">停用</asp:ListItem>
    </asp:RadioButtonList>
    </p>


<p>
    <asp:Button ID="Button1" runat="server" Text="修改資料" onclick="Button1_Click" />
&nbsp;&nbsp;&nbsp;
    <asp:Button ID="Button2" runat="server" Text="清除欄位資料" onclick="Button2_Click" />
    </p>

<p><a href="#Title">[top]</a></p>
<!--endprint-->
</div>


</asp:Content>

