<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="CourseData_show.aspx.cs" Inherits="Admin_CourseData_show" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<style type="text/css">
            
#PageContent {
	    font-family: Arial, Helvetica, "微軟正黑體", "新細明體";
	    font-size: 1em;
	    color: #003399;
	    padding-top: 10px;
	    padding-left: 10px;
    }
    
.Page1 {
	background-color: #09F;
	height: 100px;
	width: 200px;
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
.page3 {
	background-color: #333;
	position: absolute;
	visibility: inherit;
	display: inherit;
	background-image: url(images/alert_bk.gif);
	top: 200px;
	width: 250px;
	height: 125px;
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
            //window.document.body.innerHTML = prnhtml;
            window.print();
        }
</script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div id="PageContent" >
<!--startprint-->
<a name="Title"></a><h2>班級上課日期管理</h2>
<p>

<input id="PrintBtn" type="button" value="列印本頁" onclick="doPrint()" />&nbsp;&nbsp;

<asp:Button ID="GoBackBtn" runat="server" Text="回上一頁" onclick="GoBackBtn_Click" />
</p>

<p>班級編號：<asp:Label ID="ClassCodeLb" runat="server" Text="Label"></asp:Label>
    </p>

<p>班級名稱：<asp:Label ID="ClassNameLb" runat="server" Text="Label"></asp:Label>
    </p>

<p>課程日期：<asp:TextBox ID="CourseDate" runat="server"></asp:TextBox>
    <asp:ImageButton ID="CourseDateBtn" runat="server" 
        ImageUrl="~/Admin/images/DateIcon.gif" onclick="CourseDateBtn_Click" /></p>

<p>課程時數：<asp:TextBox ID="CourseHour" runat="server" MaxLength="1" Width="45px"></asp:TextBox>
&nbsp;小時</p>

<p>&nbsp;
    <asp:Button ID="Button1" runat="server" Text="新增課程日期" onclick="Button1_Click" />
</p>

<asp:GridView ID="GridView1" runat="server" AllowPaging="True" AutoGenerateEditButton="False" 
PageSize="10" AutoGenerateColumns="False" DataKeyNames="CourseCode" 
OnPageIndexChanging="PageIndexChanging" OnRowCommand="GridView1_RowCommand"  
        DataSourceID="SqlDataSource1" >

        <AlternatingRowStyle BackColor="#CCCCCC" />

        <Columns>
            <asp:BoundField DataField="AutoNo" HeaderText="編號" />
            <asp:BoundField DataField="CourseCode" HeaderText="課程日期編號" />
            <asp:BoundField DataField="CourseDate" HeaderText="課程日期" />
            <asp:BoundField DataField="CourseHour" HeaderText="課程時數" />

            <asp:TemplateField HeaderText="刪除欄位">
            <ItemTemplate >  
                     <asp:Button ID="BtnDelete" runat="server" Text="刪除"  CommandName="DeleteData" CommandArgument='<%# ((GridViewRow) Container).RowIndex %>' />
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
    <div id="page3" class="page3">
    <p>&nbsp;</p>
    <p>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;是否要刪除此筆資料?</p>
    <p>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button 
            ID="DelBtn2" runat="server"
            Text="刪除" onclick="DelBtn2_Click" style="height: 21px" />&nbsp;&nbsp;&nbsp;<asp:Button 
            ID="CancelBtn" runat="server" Text="取消" onclick="CancelBtn_Click" /></p>
    
</div>
    </asp:Panel>

    <asp:Panel ID="Panel2" runat="server">
        <div id="page2" class="page2">
    <table>
    <tr><td>&nbsp;</td></tr>
    <tr><td><asp:Calendar ID="Calendar1" runat="server"></asp:Calendar></td></tr>
    <tr><td align="center">
        <asp:Button ID="Button2" runat="server" Text="確認" 
            onclick="CloseWinBtn_Click" /></td></tr>
    </table>
    </div>
    </asp:Panel>


</asp:Content>

