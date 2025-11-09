<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="News_add.aspx.cs" Inherits="Admin_News_add" %>

<%@ Register assembly="CKEditor.NET" namespace="CKEditor.NET" tagprefix="CKEditor" %>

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
<a name="Title"></a><h2>新增最新消息</h2>
<p>

<input id="PrintBtn" type="button" value="列印本頁" onclick="doPrint()" />&nbsp;&nbsp;

<asp:Button ID="GoBackBtn" runat="server" Text="回上一頁" onclick="GoBackBtn_Click" />
</p>

<p>最新消息編號：<asp:Label ID="NSCodeLb" runat="server" Text="Label"></asp:Label>
    </p>

<p>最新消息類別：<asp:DropDownList ID="NTypeDL" runat="server">
    </asp:DropDownList>
    </p>

<p>最新消息標題：<asp:TextBox ID="TitleTxt" runat="server" Width="263px"></asp:TextBox>
    </p>

<p>發佈日期：
<asp:TextBox ID="PublishDate" runat="server" ReadOnly="True"></asp:TextBox><asp:ImageButton ID="PublishDateBtn" runat="server" 
        ImageUrl="~/Admin/images/DateIcon.gif" onclick="PublishDateBtn_Click" />
    </p>

<p>最新消息內容：<CKEditor:CKEditorControl ID="CKEditorControl1" runat="server">
    </CKEditor:CKEditorControl>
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
    <asp:Button ID="Button1" runat="server" Text="新增資料" onclick="Button1_Click" />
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

