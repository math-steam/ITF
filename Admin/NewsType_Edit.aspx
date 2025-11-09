<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="NewsType_Edit.aspx.cs" Inherits="Admin_NewsType_Edit" %>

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
<a name="Title"></a><h2>修改最新消息的類別</h2>
<p>

<input id="PrintBtn" type="button" value="列印本頁" onclick="doPrint()" />&nbsp;&nbsp;

<asp:Button ID="GoBackBtn" runat="server" Text="回上一頁" onclick="GoBackBtn_Click" />
</p>

<p>最新消息類別編號：<asp:Label ID="NewsTypeNoLb" runat="server" Text="Label"></asp:Label></p>

<p>類別名稱：<asp:TextBox ID="NTypeName" runat="server" MaxLength="80" Width="224px"></asp:TextBox>
    </p>

<p>類別備註：<asp:TextBox ID="NTypeTxt" runat="server" Height="85px" MaxLength="400" 
        TextMode="MultiLine" Width="300px"></asp:TextBox>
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
    <asp:Button ID="Button1" runat="server" Text="修改資料" onclick="Button1_Click" />
&nbsp;&nbsp;&nbsp;
    <asp:Button ID="Button2" runat="server" Text="清除欄位資料" onclick="Button2_Click" />
    </p>

<p><a href="#Title">[top]</a></p>
<!--endprint-->
</div>

</asp:Content>

