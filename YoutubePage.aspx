<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="YoutubePage.aspx.cs" Inherits="YoutubePage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style type="text/css">
<!--
.NewsTxt {
  
  	font-family: "新細明體", "標楷體", "Arial Narrow";
  	font-style: normal;
	font-size: 13px;
	line-height: 19px;
	color: #0c3fa3;
	text-decoration: none;
} 
-->
</style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


<!-- ====================== -->
<div id="fb-root"></div>
<script>    (function (d, s, id) {
        var js, fjs = d.getElementsByTagName(s)[0];
        if (d.getElementById(id)) return;
        js = d.createElement(s); js.id = id;
        js.src = "//connect.facebook.net/zh_TW/all.js#xfbml=1&appId=129357708389";
        fjs.parentNode.insertBefore(js, fjs);
    } (document, 'script', 'facebook-jssdk'));</script>


<div id="DownPage">
<table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0">
  <tr><td width="100%" height="100%" valign="top">
	<div class="ContentPage" id="ContentPage">

<!-- =========左邊============= -->
<div class="ContentLeft" id="ContentLeft">
<table>

<!--======FB連結-->
<tr><td><div class="fb-like-box" data-href="http://www.facebook.com/itftpe" data-width="180" data-height="60" data-show-faces="false" data-stream="false" data-header="true"></div></td></tr>
<tr><td align="center"><div class="fb-like" data-href="http://www.facebook.com/itftpe" data-send="true" data-layout="button_count" data-width="180" data-show-faces="false" data-action="recommend"></div></td></tr>
<!--======會員專區-->
<tr><td></td></tr>
<!--======留言板問與答-->
<tr><td></td></tr>
<!--======特爾影片連結-->
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=1" title="天地型 CHOI-JI"><img src="images/choi_ji_button.jpg" alt="天地型 CHOI-JI" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=2" title="檀君型 DAN-GUN"><img src="images/dan_gun_button.jpg" alt="檀君型 DAN-GUN" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=3" title="島山型 DO_SAN"><img src="images/do_san_button.jpg" alt="島山型 DO_SAN" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=4" title="元曉型 WON-HYO"><img src="images/won_hyo_button.jpg" alt="元曉型 WON-HYO" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=5" title="栗谷型 YUL-GOK"><img src="images/yul_gok_button.jpg" alt="栗谷型 YUL-GOK" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=6" title="重根型JOONG-GUN"><img src="images/joong_gun_button.jpg" alt="重根型JOONG-GUN" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=7" title="退溪型 TOI-GYE"><img src="images/toi_gye_button.jpg" alt="退溪型 TOI-GYE" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=8" title="花郎型 HWA-RANG"><img src="images/hwa_rang_button.jpg" alt="花郎型 HWA-RANG" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=9" title="忠武型CHOONG-MOO"><img src="images/choong_moo_button.jpg" alt="忠武型CHOONG-MOO" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=10" title="廣開型 KWANG-GAE"><img src="images/kwang_gae_button.jpg" alt="廣開型 KWANG-GAE" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=11" title="圃隱型 PO-EUN"><img src="images/po_eun_button.jpg" alt="圃隱型 PO-EUN" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=12" title="階伯型 GE-BAEK"><img src="images/ge_baek_button.jpg" alt="階伯型 GE-BAEK" width="162" height="42" border="0" /></a></td></tr>
<tr><td></td></tr>
<tr><td></td></tr>
</table>
</div>

<!-- =========中間============= -->
<!--<div class="ContentMiddle" id="ContentMiddle">-->
<div class="MiddleLeft" id="MiddleLeft">
<table height="100%" align="center">
<tr>
<td height="100%">
<p>&nbsp;</p>
<h2>ITF跆拳道-
    <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label></h2>
    <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
<!--<iframe id="video" width="432" height="268" src="http://www.youtube.com/embed/FfakjDgXx0Q?wmode=transparent" frameborder="0" webkitAllowFullScreen allowfullscreen></iframe>-->
<!--<object width="432" height="268"><param name="wmode" value="Transparent"><param name="movie" value="http://www.youtube.com/embed/FfakjDgXx0Q?wmode=transparent?fs=1&amp;hl=zh_TW"></param><param name="allowFullScreen" value="true"></param><param name="allowscriptaccess" value="always"></param><embed src="http://www.youtube.com/embed/D2I5wsHOvk0?wmode=transparent?fs=1&amp;hl=zh_TW" type="application/x-shockwave-flash" allowscriptaccess="always" allowfullscreen="true" width="432" height="268" wmode="Transparent"></embed></object>-->

<p>&nbsp;</p>
</td>
</tr>
<!-- =========會址============= -->
<tr>
<td align="center" class="ReservedTxt" >
中華民國國際跆拳道聯盟推廣協會<br />
會址：新北市永和區竹林路45號5樓  連絡電話：02-29480220<br />
5F., No.45, Zhulin Rd., Yonghe Dist., New Taipei City 234, Taiwan (R.O.C.)<br />
Tel:+886-2-29480220<br />E-mail:<a href="mailto:itftaipei@yahoo.com.tw">itftaipei@yahoo.com.tw</a><br />
©CHINESE-TAIPEI INTERNATIONAL TAEKWON-DO FEDERATION All Rights Reserved.
</td>
</tr>

</table>

</div>

</div>
</td>
<td width="150px" height="100%" valign="top" bgcolor="#f6e8bc"><!-- =========右邊============= -->
<div class="ContentRight" id="ContentRight" >
<table border="0" cellpadding="0" cellspacing="0">
<tr><td><br /></td></tr>
<tr><td><img src="images/Character_01.jpg" width="139" height="178" border="0" /></td></tr>

<tr><td><br /></td></tr>
<tr><td><img src="images/Character_02.jpg" width="139" height="178" border="0" /></td></tr>

<tr><td><br /></td></tr>
<tr><td><img src="images/Character_03.jpg" width="139" height="178" border="0" /></td></tr>

<tr><td><br /></td></tr>
</table>


</div>
</td>
</tr></table>
</div>
<!-- =========結束============= -->


</asp:Content>

