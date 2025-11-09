<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="Auth_Edit.aspx.cs" Inherits="Admin_Auth_Edit" %>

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
<a name="Title"></a><h2>群組權限設定</h2>
<p>

<input id="PrintBtn" type="button" value="列印本頁" onclick="doPrint()" />&nbsp;&nbsp;

<asp:Button ID="GoBackBtn" runat="server" Text="回上一頁" onclick="GoBackBtn_Click" />
</p>

<p>群組編號：<asp:Label ID="GroupsNoLb" runat="server" Text="Label"></asp:Label> </p>
<p>群組名稱：<asp:Label ID="GroupsName" runat="server" Text="Label"></asp:Label> </p>

<div align="center" style="border: 2px solid #0066FF; position: absolute;">
    <div style="float:left; width: 180px;" align="center">
    <p>擁有權限</p>
    <asp:ListBox ID="ListBox1" runat="server" Height="108px" Width="144px">
        </asp:ListBox>
    <p>&nbsp;</p>
    </div>

    <div style="float: left; width: 180px;" align="center">
    <p>&nbsp;</p>
    
        <asp:Button ID="Button1" runat="server" Text="&lt;--加入權限" 
            onclick="Button1_Click" />
        <br /><br />
        <asp:Button ID="Button2" runat="server" Text="減少權限--&gt;" 
            onclick="Button2_Click" />
        <p>&nbsp;</p>
    </div>

    <div style="float: left; width: 180px;" align="center">
    <p>可加入的權限</p>
    <asp:ListBox ID="ListBox2" runat="server" Height="108px" Width="144px" ></asp:ListBox>
    <p>&nbsp;</p>
    </div>
</div>

<div>
<br /><br /><br /><br /><br /><br /><br /><br /><br />
<p>&nbsp;</p>
<p>&nbsp;</p>
<p><a href="#Title">[top]</a></p>

</div>
<!--endprint-->
</div>

</asp:Content>

