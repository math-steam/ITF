<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="PagePhotoShow.aspx.cs" Inherits="Admin_PagePhotoShow" %>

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
<a name="Title"></a><h2>網頁圖片管理</h2>
<p>

<input id="PrintBtn" type="button" value="列印本頁" onclick="doPrint()" />&nbsp;&nbsp;

<asp:Button ID="GoBackBtn" runat="server" Text="回上一頁" onclick="GoBackBtn_Click" />
</p>

    <p>圖片一：<asp:FileUpload ID="FileUpload1" runat="server" />
        </p>
    <p>圖片二：<asp:FileUpload ID="FileUpload2" runat="server" />
        </p>
    <p>圖片三：<asp:FileUpload ID="FileUpload3" runat="server" />
        </p>
    <p>圖片四：<asp:FileUpload ID="FileUpload4" runat="server" />
        </p>
    <p>圖片五：<asp:FileUpload ID="FileUpload5" runat="server" />
        </p>
    <p>&nbsp;
        <asp:Button ID="Button1" runat="server" Text="新增圖片" onclick="Button1_Click" />
        </p>

<asp:GridView ID="GridView1" runat="server" AllowPaging="True" AutoGenerateEditButton="False" 
PageSize="10" AutoGenerateColumns="False" DataKeyNames="AutoNo" 
OnPageIndexChanging="PageIndexChanging" OnRowCommand="GridView1_RowCommand"  DataSourceID="SqlDataSource1">

        <AlternatingRowStyle BackColor="#CCCCCC" />

        <Columns>
            <asp:BoundField DataField="AutoNo" HeaderText="編號" />
            <asp:TemplateField>
            <ItemTemplate> 
            <asp:Image ID="Image3" runat="server" ImageUrl='<%#"/EasyGo/upload/Photo/"+Eval("FileName") %>' Width="100px" />
            </ItemTemplate>
            </asp:TemplateField> 

            <asp:BoundField DataField="FileName" HeaderText="檔案名稱" />

            <asp:TemplateField HeaderText="刪除欄位">
            <ItemTemplate >  
                     <asp:Button ID="BtnDelete" runat="server" Text="刪除"  CommandName="DeleteData" CommandArgument='<%#Eval("AutoNo")%>' />
            </ItemTemplate>
            </asp:TemplateField> 

            <asp:BoundField DataField="PhotoPath" HeaderText="檔案路徑" />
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

