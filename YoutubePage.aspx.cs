using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class YoutubePage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (IsPostBack != true)
        {

            string vno=Request.QueryString["no"];
            string tultxt = "FfakjDgXx0Q";
            string TitleTxt = "";

            switch (vno){
                case "1":
                    tultxt = "FfakjDgXx0Q";
                    TitleTxt = "天地型 CHOI-JI";
                    break;
                    
                case "2":
                    tultxt = "ZS8qoQLAQhM";
                    TitleTxt = "檀君型 DAN-GUN";
                    break;

                case "3":
                    tultxt = "RGgCi94LUFA";
                    TitleTxt = "島山型 DO_SAN";
                    break;

                case "4":
                    tultxt = "6zyVrv1Qvcs";
                    TitleTxt = "元曉型 WON-HYO";
                    break;

                case "5":
                    tultxt = "WPEt4EjQBxk";
                    TitleTxt = "栗谷型 YUL-GOK";
                    break;

                case "6":
                    tultxt = "vZ61jEcmMxM";
                    TitleTxt = "重根型JOONG-GUN";
                    break;

                case "7":
                    tultxt = "VEeeNDnsXiY";
                    TitleTxt = "退溪型 TOI-GYE";
                    break;

                case "8":
                    tultxt = "1EsiyA6lTyU";
                    TitleTxt = "花郎型 HWA-RANG";
                    break;

                case "9":
                    tultxt = "RszRJtmuYKE";
                    TitleTxt = "忠武型CHOONG-MOO";
                    break;

                case "10":
                    tultxt = "YF31eQf-dB4";
                    TitleTxt = "廣開型 KWANG-GAE";
                    break;

                case "11":
                    tultxt = "vZSH6o3z-78";
                    TitleTxt = "圃隱型 PO-EUN";
                    break;

                case "12":
                    tultxt = "weItvbgvlOU";
                    TitleTxt = "階伯型 GE-BAEK";
                    break;

                case "13":
                    tultxt = "T8qFhGIlceg";
                    TitleTxt = "測試 影片";
                    break;

                default:
                    tultxt = "FfakjDgXx0Q";
                    TitleTxt = "天地型 CHOI-JI";
                    break;

            }

            Label1.Text = "<iframe id=\"video\" width=\"432\" height=\"268\" src=\"http://www.youtube.com/embed/"+ tultxt +"?wmode=transparent\" frameborder=\"0\" webkitAllowFullScreen allowfullscreen></iframe>";
            Label2.Text = TitleTxt+" (ITF跆拳道特爾影片)";

        //<iframe id="video" width="432" height="268" src="http://www.youtube.com/embed/FfakjDgXx0Q?wmode=transparent" frameborder="0" webkitAllowFullScreen allowfullscreen></iframe>
        //http://www.youtube.com/watch?v=ZS8qoQLAQhM&feature=share&list=UU79TJF2JfAw8HydVD1mLGSw
        //http://www.youtube.com/watch?v=RGgCi94LUFA&feature=share&list=UU79TJF2JfAw8HydVD1mLGSw
        //http://www.youtube.com/watch?v=6zyVrv1Qvcs&feature=share&list=UU79TJF2JfAw8HydVD1mLGSw
        //http://www.youtube.com/watch?v=WPEt4EjQBxk&feature=share&list=UU79TJF2JfAw8HydVD1mLGSw
        //http://www.youtube.com/watch?v=vZ61jEcmMxM&feature=share&list=UU79TJF2JfAw8HydVD1mLGSw
        //http://www.youtube.com/watch?v=VEeeNDnsXiY&feature=share&list=UU79TJF2JfAw8HydVD1mLGSw
        //http://www.youtube.com/watch?v=1EsiyA6lTyU&feature=share&list=UU79TJF2JfAw8HydVD1mLGSw
        //http://www.youtube.com/watch?v=RszRJtmuYKE&feature=share&list=UU79TJF2JfAw8HydVD1mLGSw
        //http://www.youtube.com/watch?v=YF31eQf-dB4&feature=share&list=UU79TJF2JfAw8HydVD1mLGSw

        //http://www.youtube.com/watch?v=vZSH6o3z-78&feature=share&list=UU79TJF2JfAw8HydVD1mLGSw
        //http://www.youtube.com/watch?v=weItvbgvlOU&feature=share&list=UU79TJF2JfAw8HydVD1mLGSw

        

        }
        //===
    }
}