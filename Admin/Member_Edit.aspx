<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="Member_Edit.aspx.cs" Inherits="Admin_Member_Edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

 <style type="text/css">
            
        #PageContent {
	    font-family: Arial, Helvetica, "微軟正黑體", "新細明體";
	    font-size: 1em;
	    color: #003399;
	    padding-top: 10px;
	    padding-left: 10px;
    }
    
        .page2 {
	background-color: #333;
	position: absolute;
	visibility: inherit;
	display: inherit;
	background-image: url(images/win_msg.jpg);
	top: 200px;
	width: 256px;
	height: 309px;
	left: 300px;
}
    
    </style>

    <script language=javascript>
        function doPrint() {
            bdhtml = window.document.body.innerHTML;
            sprnstr = "<!--startprint-->";
            eprnstr = "<!--endprint-->";
            prnhtml = bdhtml.substr(bdhtml.indexOf(sprnstr) + 17);
            prnhtml = prnhtml.substring(0, prnhtml.indexOf(eprnstr));
            prnhtml2 = "<form><input type=\"button\" value=\"回上一頁\" onclick=\"history.go(0)\"></form>"
            window.document.body.innerHTML = prnhtml + prnhtml2;
            window.print();
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div id="PageContent" >
<!--startprint-->
<a name="Title"></a><h2>修改學員資料</h2>
<p>

<input id="PrintBtn" type="button" value="列印本頁" onclick="doPrint()" />&nbsp;&nbsp;

<asp:Button ID="GoBackBtn" runat="server" Text="回上一頁" onclick="GoBackBtn_Click" />
</p>


<p>學員編號：<asp:Label ID="MbCodeLb" runat="server" Text="Label"></asp:Label></p>

<p>學員級証編號：<asp:TextBox ID="MbID" runat="server" Width="113px" MaxLength="50"></asp:TextBox>
    </p>

<p>班級：<asp:DropDownList ID="ClassDL" runat="server">
    </asp:DropDownList>
</p>

<p>名字：<asp:TextBox ID="MbName" runat="server" MaxLength="50"></asp:TextBox></p>

<p>手機：<asp:TextBox ID="MbTel" runat="server" MaxLength="50"></asp:TextBox></p>

<P>目前級數：<asp:DropDownList ID="DegreeDL" runat="server">
    </asp:DropDownList>
    </P>

<p>帳號：<asp:TextBox ID="AccountTxt3" runat="server" MaxLength="30" Width="130px"></asp:TextBox>
    </p>

<p>密碼：<asp:TextBox ID="PasswordTxt3" runat="server" TextMode="Password" 
        Width="130px" MaxLength="30"></asp:TextBox>
    </p>

<p>密碼確認：<asp:TextBox ID="PasswordTxt2" runat="server" Width="130px" MaxLength="30"></asp:TextBox>
    </p>

<p>考試日期：<asp:TextBox ID="TrialsDate" runat="server" ReadOnly="True"></asp:TextBox>
    <asp:ImageButton ID="TrialsDateBtn" runat="server" 
        ImageUrl="~/Admin/images/DateIcon.gif" onclick="TrialsDateBtn_Click" /></p>

<p>考試級數顯示：<asp:CheckBox ID="ExamCheckBox" runat="server" Text="顯示" />
    </p>

<p>繳費提醒：<asp:CheckBox ID="PayShowCheckBox" runat="server" Text="顯示" />
    </p>

<p>排序編號：<asp:TextBox ID="NuTxt" runat="server" MaxLength="3" Width="79px"></asp:TextBox>
    (請輸入不超過3個字元的數字，資料依數字由大至小排序。)</p>
<p>啟用狀態：<asp:RadioButtonList ID="Status" runat="server" 
        RepeatDirection="Horizontal">
    <asp:ListItem Selected="True" Value="1">啟用</asp:ListItem>
    <asp:ListItem Value="2">停用</asp:ListItem>
    </asp:RadioButtonList>
    </p>

<p>

<p>
    <asp:Button ID="Button1" runat="server" Text="修改資料" onclick="Button1_Click" />
&nbsp;&nbsp;&nbsp;
    <asp:Button ID="Button2" runat="server" Text="清除欄位資料" onclick="Button2_Click" />
    </p>

<p><a href="#Title">[top]</a></p>
<!--endprint-->
</div>

    <asp:Panel ID="Panel1" runat="server">
    <div id="page2" class="page2">
    <table>
    <tr><td>&nbsp;</td></tr>
    <tr><td><asp:Calendar ID="Calendar1" runat="server"></asp:Calendar></td></tr>
    <tr><td align="center">
        <asp:Button ID="CloseWinBtn" runat="server" Text="確認" 
            onclick="CloseWinBtn_Click" /></td></tr>
    </table>
    </div>
    </asp:Panel>

</asp:Content>

