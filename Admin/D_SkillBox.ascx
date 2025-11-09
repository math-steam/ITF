<%@ Control Language="C#" AutoEventWireup="true" CodeFile="D_SkillBox.ascx.cs" Inherits="Admin_D_SkillBox" %>
<table border="1">
<tr>
<td>已加入的技能</td>
<td>&nbsp;&nbsp;</td>
<td>未加入的技能</td></tr>
<tr>
<td rowspan="4" align="center">
    <asp:ListBox ID="ListBox1" runat="server"></asp:ListBox>
    </td>
<td><asp:Button ID="Button3" runat="server" Text="&lt;--加入技能" 
        onclick="Button3_Click" />
    </td>
<td rowspan="4" align="center">
    <asp:ListBox ID="ListBox2" runat="server"></asp:ListBox>
    </td>
</tr>
<tr>
<!--<td></td>-->
<td>&nbsp;&nbsp;</td>
<!--<td></td>-->
</tr>
<tr>
<!--<td></td>-->
<td align="center">
    <asp:Button ID="Button4" runat="server" 
        Text="刪除技能--&gt;" onclick="Button4_Click" />
    </td>
<!--<td></td>-->
</tr>
<tr>
<!--<td></td>-->
<td>&nbsp;&nbsp;</td>
<!--<td></td>-->
</tr>
</table>
