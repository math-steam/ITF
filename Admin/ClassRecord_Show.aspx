<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="ClassRecord_Show.aspx.cs" Inherits="Admin_ClassRecord_Show" %>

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
<a name="Title"></a><h2>上課點名表</h2>
<p>

<input id="PrintBtn" type="button" value="列印本頁" onclick="doPrint()" />&nbsp;&nbsp;

<asp:Button ID="GoBackBtn" runat="server" Text="回上一頁" onclick="GoBackBtn_Click" />

</p>


<p>班級：<asp:DropDownList ID="ClassDL" runat="server">
    </asp:DropDownList>
</p>

<p>日期：<asp:DropDownList ID="CourseDateDL" runat="server">
    </asp:DropDownList>
</p>

<p><asp:Button ID="StartSrcBtn" runat="server" Text="上課名單產生" 
        onclick="StartSrcBtn_Click" /></p>

 <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AllowSorting="True" 
        PageSize="10" AutoGenerateColumns="False"
     OnPageIndexChanging="PageIndexChanging"  
     OnRowCommand="GridView1_RowCommand" DataSourceID="SqlDataSource1" 
     OnSorted="GridView1_Sorted" OnSorting="GridView1_Sorting" 
     DataKeyNames="MbCode" >
     <AlternatingRowStyle BackColor="#CCCCCC" />
     <Columns>

            <asp:TemplateField HeaderText="點名">
            <ItemTemplate > 
                <asp:CheckBox ID="RecordCheckBox" runat="server" CommandName="RecordData" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" />
            </ItemTemplate>
            </asp:TemplateField> 
            <asp:BoundField DataField="MbName" HeaderText="學員姓名" SortExpression="MbName" />
            <asp:BoundField DataField="MbID" HeaderText="級証編號" SortExpression="MbID" />
            <asp:BoundField DataField="AutoNo" HeaderText="編號" SortExpression="AutoNo" />
            <asp:BoundField DataField="CourseCode" HeaderText="課程編號" SortExpression="CourseCode" />
            <asp:BoundField DataField="MbCode" HeaderText="學員編號" SortExpression="MbCode" />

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


</asp:Content>

