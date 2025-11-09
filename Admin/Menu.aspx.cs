using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Menu : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string AccountTxt = "";
        AccountTxt = Request.QueryString["ID"];

        Security mySecurity = new Security();

        string AccountTxt_D = "";

        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(Session["AccountID"]));
        ViewState["AccountID"] = Convert.ToString(Session["AccountID"]);
        ViewState["AccountNoTxt1"] = Convert.ToString(Session["AccountNoTxt1"]);


        if (AccountTxt != AccountTxt_D || ViewState["AccountID"] == "")
        {
            Server.Transfer("Login.aspx");
        }
        else
        {

            string errorTxt = "";
            errorTxt = Request.QueryString["error"];
            if (errorTxt == "201")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "權限不夠,無法進入此選項功能!" + "');", true);
            }

        }

        //====
    }
}