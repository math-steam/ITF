using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_AdminMasterPage : System.Web.UI.MasterPage
{
    public string PageName = HttpContext.Current.Request.CurrentExecutionFilePath;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string AccountTxt = "";
            AccountTxt = Request.QueryString["ID"];

            Security mySecurity = new Security();

            string AccountTxt_D = "";

            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(Session["AccountID"]));
            ViewState["AccountID"] = Convert.ToString(Session["AccountID"]);
            ViewState["AccountNoTxt1"] = Convert.ToString(Session["AccountNoTxt1"]);

            if (AccountTxt != AccountTxt_D || Convert.ToString(ViewState["AccountID"]) == "")
            {
                Server.Transfer("Login.aspx");
            }
            else
            {



            }

            //===
        
        }

    }
    protected void Logout_LinkBtn_Click(object sender, EventArgs e)
    {
        Security mySecurity = new Security();

        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));

        //===========記錄檔======================
        string AccountTxt = Convert.ToString(ViewState["AccountID"]);
        string IpTxt = "";
        string AcctionTxt = "登出帳號(" + AccountTxt + ")。";
        IpTxt = HttpContext.Current.Request.UserHostAddress;
        EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
        //=================================

        Session["AccountID"] = "";
        Session["AccountNoTxt1"] = "";
        Server.Transfer("Login.aspx");
    }
    protected void AccountGroups_LinkBtn_Click(object sender, EventArgs e)
    {
        //帳號群組設定

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("Groups_Show.aspx?ID=" + AccountTxt_D);
        //Server.Transfer("Groups_Show.aspx?ID=" + AccountTxt_D);
    }
    protected void AccountSet_LinkBtn_Click(object sender, EventArgs e)
    {
        //帳號設定

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("Account_Show.aspx?ID=" + AccountTxt_D);
        //Server.Transfer("Account_Show.aspx?ID=" + AccountTxt_D);
    }
    protected void PageLevel_LinkBtn_Click(object sender, EventArgs e)
    {
        //網站項目層次設定

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("PageLevel_Show.aspx?ID=" + AccountTxt_D);
    }

    protected void PageOptions_LinkBtn_Click(object sender, EventArgs e)
    {
        //網站功能選項設定

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("PageOps_Show.aspx?ID=" + AccountTxt_D);
    }
    protected void Authority_LinkBtn_Click(object sender, EventArgs e)
    {
        //群組權限設定

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("Auth_Show.aspx?ID=" + AccountTxt_D);
    }

    protected void PageFile_LinkBtn_Click(object sender, EventArgs e)
    {
        //網頁連結檔案設定

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("PageFile_Show.aspx?ID=" + AccountTxt_D);
    }
    protected void Location_LinkBtn_Click(object sender, EventArgs e)
    {
        //庇護工廠資料設定

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("LocationData_Show.aspx?ID=" + AccountTxt_D);
    }
    protected void PType_LinkBtn_Click(object sender, EventArgs e)
    {
       // 產品類別設定

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("PType_Show.aspx?ID=" + AccountTxt_D);
    }
    protected void ValueSet_LinkBtn_Click(object sender, EventArgs e)
    {
        //網站數值及參數設定

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("ValueSet_Show.aspx?ID=" + AccountTxt_D);
    }

    //===
    protected void Products_LinkBtn_Click(object sender, EventArgs e)
    {
        //產品管理

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("Products_Show.aspx?ID=" + AccountTxt_D);

    }

    protected void NewsType_LinkBtn_Click(object sender, EventArgs e)
    {
        //最新消息分類管理

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("NewsType_Show.aspx?ID=" + AccountTxt_D);
    }

    protected void News_LinkBtn_Click(object sender, EventArgs e)
    {
        //最新消息管理
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("News_Show.aspx?ID=" + AccountTxt_D);

    }


    protected void SkillTypeLinkBtn_Click(object sender, EventArgs e)
    {
        //技能分類
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("SkillSet_Show.aspx?ID=" + AccountTxt_D);
    }


    protected void SkillSetLinkBtn_Click(object sender, EventArgs e)
    {
        //技能設定
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("SkillType_Show.aspx?ID=" + AccountTxt_D);
    }
    protected void DegreeLinkBtn_Click(object sender, EventArgs e)
    {
        //級數資料設定
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("Degree_Show.aspx?ID=" + AccountTxt_D);
    }


    protected void ClassLinkBtn_Click(object sender, EventArgs e)
    {
        //班級設定
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("ClassData_Show.aspx?ID=" + AccountTxt_D);

    }

    protected void MBLinkBtn_Click(object sender, EventArgs e)
    {
        //學員資料
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("Member_Show.aspx?ID=" + AccountTxt_D);
    }

    protected void ClassRecordLinkBtn_Click(object sender, EventArgs e)
    {
        //ClassRecord
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("ClassRecord_Show.aspx?ID=" + AccountTxt_D);

    }

}
