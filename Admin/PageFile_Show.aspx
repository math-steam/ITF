<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="PageFile_Show.aspx.cs" Inherits="Admin_PageFile_Show" %>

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
<a name="Title"></a><h2>網頁連結設定</h2>
<p>
<asp:Button ID="AddPageLevelBtn" runat="server" Text="新增網頁" 
        onclick="AddPageLevelBtn_Click" />&nbsp;&nbsp;

<input id="PrintBtn" type="button" value="列印本頁" onclick="doPrint()" />&nbsp;&nbsp;

<asp:Button ID="GoBackBtn" runat="server" Text="回上一頁" onclick="GoBackBtn_Click" />
</p>

<p>關鍵字：<asp:TextBox ID="KeyWordTxt" runat="server" MaxLength="20"></asp:TextBox></p>
<p>頁面層次：<asp:DropDownList ID="PageLevelDL" runat="server" AutoPostBack="True" 
        onselectedindexchanged="PageLevelDL_SelectedIndexChanged">
    </asp:DropDownList></p>
<p>功能選項：<asp:DropDownList ID="PageOpsDL" runat="server">
    </asp:DropDownList></p>
<p>啟用狀態：<asp:RadioButtonList ID="Status" runat="server" 
        RepeatDirection="Horizontal">
    <asp:ListItem Selected="True" Value="0">啟用與停用</asp:ListItem>
    <asp:ListItem Value="1">啟用</asp:ListItem>
    <asp:ListItem Value="2">停用</asp:ListItem>
    </asp:RadioButtonList></p>
<p><asp:Button ID="StartSrcBtn" runat="server" Text="開始搜尋" 
        onclick="StartSrcBtn_Click" /></p>

    <asp:GridView ID="GridView1" runat="server" AllowPaging="True" PageSize="10" AutoGenerateColumns="False"
     OnPageIndexChanging="PageIndexChanging"  
     OnRowCommand="GridView1_RowCommand" DataSourceID="SqlDataSource1" 
     DataKeyNames="PageCode">
     <AlternatingRowStyle BackColor="#CCCCCC" />
     <Columns>
            <asp:BoundField DataField="AutoNo" HeaderText="編號" />
            <asp:BoundField DataField="PageCode" HeaderText="頁面編碼" />
            <asp:BoundField DataField="PageTitle" HeaderText="抬頭名稱" />
            <asp:BoundField DataField="OptionsName" HeaderText="選項名稱" />
            <asp:BoundField DataField="ModifyDate" HeaderText="修改時間" />
            <asp:BoundField DataField="Nu" HeaderText="資料排序" />
            <asp:BoundField DataField="Status" HeaderText="啟用狀態" />

            <asp:TemplateField HeaderText="刪除欄位">
            <ItemTemplate > 
                <asp:Button ID="BtnDel" runat="server" Text="刪除"  CommandName="DelData" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" />
            </ItemTemplate>
            </asp:TemplateField> 

            <asp:TemplateField HeaderText="編輯欄位">
            <ItemTemplate >  
                     <asp:Button ID="BtnEdit" runat="server" Text="編輯"  CommandName="EditData" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" />
            </ItemTemplate>
            </asp:TemplateField> 

             <asp:TemplateField HeaderText="圖片設定">
             <ItemTemplate>
                     <asp:Button ID="SetPhotoBtn" runat="server" Text="圖片設定"  CommandName="SetPhotoBtn" CommandArgument='<%#Eval("PageCode")%>' />
             </ItemTemplate>
             </asp:TemplateField>
                      
            <asp:TemplateField HeaderText="檔案設定">
            <ItemTemplate>
            <asp:Button ID="SetFileBtn" runat="server" Text="檔案設定"  CommandName="SetFileBtn" CommandArgument='<%#Eval("PageCode")%>' />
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
    <p>&nbsp;</p>
    <p>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;是否要刪除此筆資料?</p>
    <p>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button 
            ID="DelBtn2" runat="server"
            Text="刪除" onclick="DelBtn2_Click" style="height: 21px" />&nbsp;&nbsp;&nbsp;<asp:Button 
            ID="CancelBtn" runat="server" Text="取消" onclick="CancelBtn_Click" /></p>
    
</div>
</asp:Panel>

</asp:Content>

