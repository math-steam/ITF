<%@ Control Language="C#" AutoEventWireup="true" CodeFile="P_PhotoShow.ascx.cs" Inherits="Admin_P_PhotoShow" %>

    <p>圖片一：<asp:FileUpload ID="FileUpload1" runat="server" />
        </p>
    <!--<p>圖片二：--><asp:FileUpload ID="FileUpload2" runat="server" Visible="False" />
        <!--</p>-->
    <!--<p>圖片三：--><asp:FileUpload ID="FileUpload3" runat="server" Visible="False" />
        <!--</p>-->
    <!--<p>圖片四：--><asp:FileUpload ID="FileUpload4" runat="server" Visible="False" />
        <!--</p>-->
    <!--<p>圖片五：--><asp:FileUpload ID="FileUpload5" runat="server" Visible="False" />
        <!--</p>-->
    <p>&nbsp;<asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
        <asp:Button ID="Button1" runat="server" Text="新增圖片" onclick="Button1_Click" />
        </p>

<asp:GridView ID="GridView1" runat="server" AllowPaging="True" AutoGenerateEditButton="False" 
PageSize="3" AutoGenerateColumns="False" DataKeyNames="AutoNo" 
OnPageIndexChanging="PageIndexChanging" OnRowCommand="GridView1_RowCommand"  DataSourceID="SqlDataSource1">

        <AlternatingRowStyle BackColor="#CCCCCC" />

        <Columns>
            <asp:BoundField DataField="AutoNo" HeaderText="編號" />
            <asp:TemplateField>
            <ItemTemplate> 
            <asp:Image ID="Image3" runat="server" ImageUrl='<%#"/upload/Photo/"+Eval("FileName") %>' Width="100px" />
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
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:MyDBConnectionString %>" >
    </asp:SqlDataSource>