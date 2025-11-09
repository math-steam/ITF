<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="Member_Pay.aspx.cs" Inherits="Admin_Member_Pay" %>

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
<a name="Title"></a><h2>學員繳費記錄管理</h2>
<p>

<input id="PrintBtn" type="button" value="列印本頁" onclick="doPrint()" />&nbsp;&nbsp;

<asp:Button ID="GoBackBtn" runat="server" Text="回上一頁" onclick="GoBackBtn_Click" />
</p>

<p>學員編號：<asp:Label ID="MbCodeLb" runat="server" Text="Label"></asp:Label></p>
<p>學員名字：<asp:Label ID="MbName" runat="server" Text="Label"></asp:Label></p>

<p>繳費日期：<asp:TextBox ID="PaymentDate" runat="server" ReadOnly="True"></asp:TextBox>
    <asp:ImageButton ID="PaymentDateBtn" runat="server" 
        ImageUrl="~/Admin/images/DateIcon.gif" onclick="PaymentDateBtn_Click" /></p>
<p>繳費金額：$<asp:TextBox ID="Price" runat="server" MaxLength="6"></asp:TextBox>元</p>

<p>
    <asp:Button ID="Button1" runat="server" Text="新增繳費紀錄" onclick="Button1_Click" />
</p>

 <asp:GridView ID="GridView1" runat="server" AllowPaging="True"
        PageSize="10" AutoGenerateColumns="False"
     OnPageIndexChanging="PageIndexChanging"  
     OnRowCommand="GridView1_RowCommand" DataSourceID="SqlDataSource1" 
     DataKeyNames="AutoNo" >
     <AlternatingRowStyle BackColor="#CCCCCC" />
     <Columns>
            <asp:BoundField DataField="AutoNo" HeaderText="編號" />
            <asp:BoundField DataField="MbCode" HeaderText="學員編號" />
            <asp:BoundField DataField="PaymentDate" HeaderText="繳費日期" />
            <asp:BoundField DataField="Price" HeaderText="金額" />
            <asp:BoundField DataField="CreateDate" HeaderText="創造時間" />

            <asp:TemplateField HeaderText="刪除欄位">
            <ItemTemplate > 
                <asp:Button ID="BtnDel" runat="server" Text="刪除"  CommandName="DelData" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" />
            </ItemTemplate>
            </asp:TemplateField> 

     </Columns>

     <HeaderStyle BackColor="#99CCFF" BorderColor="#003399" ForeColor="#0066CC"  Wrap="False" />
     <PagerStyle BackColor="#99CCFF" />
     <RowStyle BackColor="#EFEFEF" />

    </asp:GridView>

<p><a href="#Title">[top]
<asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MyDBConnectionString %>" >
    </asp:SqlDataSource>
    </a></p>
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

