<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="index.aspx.cs" Inherits="index" %>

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
.NewsTxt2 {
	font-family: "新細明體", "標楷體", "Arial Narrow";
  	font-style: normal;
	font-size: 13px;
	line-height: 19px;
	text-decoration:blink;
	font-weight: bold; color: #FF5050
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
        js.src = "//connect.facebook.net/zh_TW/all.js#xfbml=1";
        fjs.parentNode.insertBefore(js, fjs);
    } (document, 'script', 'facebook-jssdk'));</script>

<!--<script>    (function (d, s, id) {
        var js, fjs = d.getElementsByTagName(s)[0];
        if (d.getElementById(id)) return;
        js = d.createElement(s); js.id = id;
        js.src = "//connect.facebook.net/zh_TW/all.js#xfbml=1&appId=129357708389";
        fjs.parentNode.insertBefore(js, fjs);
    } (document, 'script', 'facebook-jssdk'));</script>-->


<div id="DownPage">
<table width="100%" height="100%" border="0" cellpadding="0" cellspacing="0">
  <tr><td width="100%" height="100%" valign="top">
	<div class="ContentPage" id="ContentPage">

<!-- =========左邊============= -->
<div class="ContentLeft" id="ContentLeft">
<table>

<!--======FB連結-->
<tr><td>

<!--<div class="fb-like-box" data-href="http://www.facebook.com/itftpe" data-width="180" data-height="60" data-show-faces="false" data-stream="false" data-header="true"></div>-->
</td></tr>
<tr><td align="center"><a href="http://www.yhtkd.idv.tw/" target="_blank"><img src="images/yhtkd_icon.jpg" alt="永和市跆拳道委員會" border="0" /></a></td></tr>
<tr><td align="center"><a href="http://www.facebook.com/itftpe" target="_blank"><img src="images/F_icon.jpg" alt="facebook連結" border="0" /></a><div class="fb-like" data-href="http://www.facebook.com/itftpe" data-send="true" data-layout="button_count" data-width="30" data-show-faces="false"></div></td></tr>
<!--======會員專區-->
<tr><td></td></tr>
<!--======留言板問與答-->
<tr><td></td></tr>
<!--======特爾影片連結-->
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=1"><img src="images/choi_ji_button.jpg" alt="天地型 CHOI-JI" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=2"><img src="images/dan_gun_button.jpg" alt="檀君型 DAN-GUN" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=3"><img src="images/do_san_button.jpg" alt="島山型 DO_SAN" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=4"><img src="images/won_hyo_button.jpg" alt="元曉型 WON-HYO" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=5"><img src="images/yul_gok_button.jpg" alt="栗谷型 YUL-GOK" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=6"><img src="images/joong_gun_button.jpg" alt="重根型JOONG-GUN" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=7"><img src="images/toi_gye_button.jpg" alt="退溪型 TOI-GYE" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=8"><img src="images/hwa_rang_button.jpg" alt="花郎型 HWA-RANG" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=9"><img src="images/choong_moo_button.jpg" alt="忠武型CHOONG-MOO" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=10"><img src="images/kwang_gae_button.jpg" alt="廣開型 KWANG-GAE" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=11"><img src="images/po_eun_button.jpg" alt="圃隱型 PO-EUN" width="162" height="42" border="0" /></a></td></tr>
<tr>
  <td><a href="http://www.itftpe.org.tw/YoutubePage.aspx?no=12"><img src="images/ge_baek_button.jpg" alt="階伯型 GE-BAEK" width="162" height="42" border="0" /></a></td></tr>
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

<div style="width: auto; float: left;">

<table>
<tr>
<td valign="top"  ><br /><br />
<table bgcolor="#F4F4F4" cellpadding="8" >
<tr><td bgcolor="#F4F4F4" align="left">本會公告</td></tr>

<tr>
    <td bgcolor="White" align="left">
    <!--===============本會公告內容開始=====================-->
    <table>
    <!--<tr><td></td><td align="center"><img src="131040614.jpg" width="400" /></td></tr>
    <tr><td></td><td align="center"><img src="WTF421040526.jpg" width="400" /></td></tr>-->
    <!--<tr><td></td><td><img src="1050204.jpg" width="400" /></td></tr>-->
    <!--<tr><td></td><td><img src="ITF501050321.jpg" width="400" /></td></tr>-->
        <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt"><font>
        本會每週六下午三點到五點於永和區竹林路39巷3樓5號ITF 健身班已開課，全世界唯一雙九段（WT & ITF)GrandMaster親自教授<br /><br />
 
                      中華民國國際跆拳道聯盟推廣協會歡迎您</font>
</font></td>
    </tr>
        <tr><td></td><td>
            <img src="1080902永和全民跆拳道雙語教學中心課表.jpg" width="400" /><br />
            <img src="20200929永和跆拳道全民運動中心總舘收費標準.jpg" width="400" />
            <!--<img src="bdc01.jpg" width="400" /><br /><img src="bdc02.jpg" width="400" /><br />
            <img src="bdc03.jpg" width="400" />-->
</td></tr>
        
        
    <!--<tr><td></td><td><img src="itfimg.jpg" /></td></tr>-->
      <!--<tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt"><font color="Red">
        本會歐理事長與鄭師範本月23日至31日收聘擔任第19屆ITF世界跆拳道錦標賽裁判.29日課程停課一次。
<br />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<br />
       &nbsp;&nbsp; 理事長<br /><br /> 
</font>
</td>
    </tr> 
   

      <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600" style="font-weight: bold">《ITF跆拳道 成人班》12月24日新北市教育局舉辦新北市國小運動會停課一日。<br />四月2日連續假日停課一日。<br />4月23日第40屆校慶運動會停課一日。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>
        <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600" style="font-weight: bold">因106年4月29日本週六是秀朗國小舉辦運動會，《ITF跆拳道 成人班》停課一次。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>-->
     <!--<tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600" style="font-weight: bold">教練帶學生比賽，《ITF跆拳道 成人班》12月24日星期六停課一次。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>
       <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600" style="font-weight: bold">因逢端午連續假期，《ITF跆拳道 成人班》5月27日星期六停課一次。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>
       <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600" style="font-weight: bold">補上課，《ITF跆拳道 成人班》6月3日星期六停課一次。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>  
<tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600" style="font-weight: bold">參加新北市城市盃比賽，《ITF跆拳道 成人班》6月10日星期六停課一次。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>-->      
    
         <!--<tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600" style="font-weight: bold">2月3日校園停電保養，《ITF跆拳道 成人班》2月3日星期六停課一次。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>-->
<!--
    <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600" style="font-weight: bold">8月13日北京ITF比賽，擔任裁判，《ITF跆拳道 成人班》8月13日星期六停課一次。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>

        <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600" style="font-weight: bold">9月3日、9月10日赴義大利ITF世界錦標賽擔任裁判，《ITF跆拳道 成人班》9月3日及9月10日星期六各停課一次。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>
   <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600" style="font-weight: bold">因逢中秋連續假期，《ITF跆拳道 成人班》9月17日星期六停課一次。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>
            <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600" style="font-weight: bold">10月1日上海ITF比賽，《ITF跆拳道 成人班》10月1日停課一次。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>-->
    <!--
   <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600" style="font-weight: bold">因逢元旦連續假期，《ITF跆拳道 成人班》1月2日星期六停課一次。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>--><!--
       <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600">中華華人跆拳道協會籌備會公告<br />
        中華華人跆拳道協會 經內政部104年4月17日台內團字第1040413013號函准設立，並成立籌備會，茲公開徵求會員。
        <br />
        <a href="http://chinesetaekwondo.blogspot.com/">中華華人跆拳道協會籌備會 的部落格網誌 http://chinesetaekwondo.blogspot.com/ </a>
        <br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>

    <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600">因106年4月29日本週六是秀朗國小舉辦運動會，《ITF跆拳道 成人班》停課一次。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>
 <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600">106年一月14日、一月21日、一月28日是接近農曆春節期間《ITF跆拳道 成人班》各停課一次。《ITF跆拳道 成人班》二月4日開始上課。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>--><!--
 <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600">因9月26日是秀郎國小新生訓練，《ITF跆拳道 成人班》停課一次。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>
    
 <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600">11月18日秀朗國小進行消毒，《ITF跆拳道 成人班》停課。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>

<tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600">11月25日教練帶學生參加比賽，《ITF跆拳道 成人班》停課。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>

<tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600">12月2日教練參加講習，《ITF跆拳道 成人班》停課。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>
-->
<!-- <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600" style="font-weight: bold">《ITF跆拳道 成人班‧親子班》訓練場地在永和區得和路202號秀朗國小內(跆拳道教室)<br />，上課時間每週六AM8:30~AM11:00。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>
     <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt">
        <font color="#FF6600" style="font-weight: bold">《ITF跆拳道 成人班》一月31日星期六停課一次。<br />&nbsp;&nbsp; 理事長</font><br />
<font color="#FF3300"></font>
<br />
</font>
</td>
    </tr>-->
<!-- <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td style="border-spacing: 1px; border: 1px solid #FF0000">
        <font class="NewsTxt2" style="font-weight: bold; color: #FF5050">
        《ITF跆拳道 成人班‧親子班》，訓練場地在永和區竹林路39巷3號5樓(土地銀行、全家便利商店巷口進入)<br />
         <img src="ITFMAP.jpg" border="0" width="300" align="middle" /><br />，上課時間AM8:30~AM11:00。
<br />&nbsp;&nbsp; 理事長
</font><br />
</td>
    </tr>-->
    <!--
   <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt"><font color="Red">
        本會停課標準依人事行政局公告為準，若無公告則正常上課。<br />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<br />
       &nbsp;&nbsp; 理事長<br /><br /> 
</font>
</td>
    </tr>

        <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td>
        <font class="NewsTxt"><font>
        本會歡迎對正統蒼軒跆拳道有興趣朋友們 可利用每星期六上午8:30至11:00來體驗不同於您所看到的跆拳道,<br />
本段時間:上午8:30至11:00(基本動作-足技 -特爾-護身術- 目標踢擊-拉力訓練-------等)<br />
一.未滿12歲歡迎親子家長一起報名參與.<br />
來體驗者請著運動服,或寬鬆衣服,提早15分鐘抵達(熱身操與伸展動作)<br /><br />
 
                      中華民國國際跆拳道聯盟推廣協會歡迎您</font>
</font></td>
    </tr>-->



   
<!--<tr><td></td><td><img src="新年到.jpg" width="250" /></td></tr>-->


    </table>
    <!--===============本會公告內容結束=====================-->
    </td>
</tr> 
</table>

<br /><br />
        <!--最新消息-->
<table bgcolor="#F4F4F4" cellpadding="8">
<tr><td bgcolor="#F4F4F4" align="left">最新消息</td></tr>

<tr>
    <td bgcolor="White" align="left" >
    <!--===============最新消息內容開始=====================-->
    <table>
        <!--  -->  <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td><a href="News/OuMauJietaiwan.pdf" style="text-decoration: none" target="_blank" title="第二十屆ITF跆拳道世界錦標賽官方邀請函"><font class="NewsTxt">第二十屆ITF跆拳道世界錦標賽官方邀請函
 <br /><br />
        
</font></a></td>
    </tr>
          <!--  <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td><a href="News/Bulletin_10.html" style="text-decoration: none" target="_blank" title="2013/9/28舉辦晉段11/30頒發國際跆拳道聯盟與本會段證,紀尚勇晉升壹段網頁連結"><font class="NewsTxt">本會於2013/9/28舉辦晉段11/30頒發國際跆拳道聯盟與本會段證.
        <br />
紀尚勇晉升壹段 <br /> <br />
歐師賢 <br /><br />
        
</font></a></td>
    </tr>

        <tr>
            <td class="NewsTxt" valign="top">‧</td>
        <td><font class="NewsTxt">
<!--2013ITF大會決定明年世界錦標賽主辦單位：<br />-->
<!--
2014 Junior and Veteran ITF World Championship - Tajikistan<br />
2014年青少年與長者ITF世界冠軍 - 塔吉克斯坦<br />
2014 March, Master Seminar and Women ITF Congress - Thailand, Phuket<br />
2014年三月，師賢講座和女子ITF大會 - 泰國，普吉島<br />
2014年九月六日頒發韓國國技院9段段證<br /></font>
<table>-->
<!--<tr><td>
    <asp:Image ID="Image1" runat="server" ImageUrl="~/images/1958.jpg" Height="100" /></td><td>&nbsp;</td><td><asp:Image ID="Image2" runat="server" ImageUrl="~/images/1956.jpg" Height="100" /></td><td>&nbsp;</td><td><asp:Image ID="Image3" runat="server"  ImageUrl="~/images/1957.jpg" Height="100" /></td></tr>
<tr><td><font class="NewsTxt" color="#333333">蒼軒國際跆拳道聯盟九段段證</td><td>&nbsp;</td><td><font class="NewsTxt" color="#333333">韓國國技院九段段證</font></td><td>&nbsp;</td><td></td></tr>
</table><font class="NewsTxt">
2015 Senior ITF World Championship - North Korea<br />
2015年世界ITF跆拳道錦標賽- 朝鮮<br /><br /></font>

        </td>
    </tr>-->

   <!-- <tr>
            <td class="NewsTxt" valign="top">‧</td>
        <td><a href="News/Bulletin_09.html" style="text-decoration: none" target="_blank"><font class="NewsTxt">013年第二期總部通訊（2013年4月-6月重大新聞）

        <br />
        理事長<br />
<br />
        
</font></a></td>
    </tr>

        <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td><font class="NewsTxt"><a href="News/Bulletin_07.html" style="text-decoration: none" target="_blank"><font class="NewsTxt">台灣鄭家銓師範到訪北大道館<br />
        歐師賢 <br /><br />
</font></a></td>
    </tr>-->

           <!-- <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td><a href="News/Bulletin_05.html" style="text-decoration: none" target="_blank"><font class="NewsTxt">WTF and ITF strengthen ties

        <br />
        2013年德國公開賽前夕，世界跆拳道聯盟（WTF）總裁趙正源與國際跆拳道聯盟（ITF）總裁張雄教授于3月8日週五在德國漢堡特恩哈爾聖格奧爾飯店舉行會晤。<br />
<br />
        
</font></a></td>
    </tr> -->

       <!-- <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td><a href="News/Bulletin_04.html" style="text-decoration: none" target="_blank"><font class="NewsTxt">本會於2012/11/10舉辦晉段12/29頒發國際跆拳道聯盟與本會段證.
        <br />
        鄭家銓師範晉升伍段<br />
        鄧繼宗副師範晉升貳段 <br />
岡部惠理副師範晉升貳段 <br />
謝明娟晉升壹段 <br /> <br />
歐師賢 <br /><br />
        
</font></a></td>
    </tr>-->
    <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td><a href="News/Bulletin_03.html" style="text-decoration: none" target="_blank"><font class="NewsTxt">本會理事長編制關於跆拳道書籍是國內跆拳道界應該具備知識.歡迎訂購.
</font></a></td>
    </tr>
    <!--<tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td><a href="News/Bulletin_02.html" style="text-decoration: none" target="_blank"><font class="NewsTxt">本會教練名單暨執教地點公告(民國101年10月20日公告)</font></a></td>
    </tr>-->
    <tr>
        <td class="NewsTxt" valign="top">‧</td>
        <td><a href="News/Bulletin_01.html" style="text-decoration: none" target="_blank"><font class="NewsTxt">ITF2002年後分裂三大派系真實錄</font></a></td>
    </tr>
    </table>
    <!--===============最新消息內容結束=====================-->
    </td>
</tr>
</table>

</td>



</tr> 
   <tr>
        <td valign="top">
        <!--<br /><br />-->
            
        <!--影片-->
<iframe id="video" width="400" height="268" src="http://www.youtube.com/embed/FfakjDgXx0Q?wmode=transparent" frameborder="0" webkitAllowFullScreen allowfullscreen></iframe>

<br />
<br />
<br />


        </td>
        <td></td>
    </tr>
    <tr><td> </td><td></td></tr>
</table>



</div>
<br />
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
<tr><td><img src="images/Character_02_2.jpg" width="139" height="178" border="0" /></td></tr>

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

