using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_NewsType_Show : System.Web.UI.Page
{
    public string PageName = HttpContext.Current.Request.CurrentExecutionFilePath;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack != true)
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
                Response.Redirect("Login.aspx");
            }
            else
            {
                PageCheckClass PageCheckData = new PageCheckClass();

                int RowsCountInt = PageCheckData.PageCheck(Convert.ToString(Session["AccountID"]), PageName);
                if (RowsCountInt < 1)
                {
                   // Response.Redirect("menu.aspx?error=201&ID=" + AccountTxt_D);
                }
            }

            Panel1.Visible = false;

            SqlDataSource1_Load(SqlDataSource1, e);

            string PageIndexTxt = "";
            PageIndexTxt = Request.QueryString["PageIndex"];
            if (PageIndexTxt != "")
            {
                GridView1.PageIndex = Convert.ToInt32(PageIndexTxt);
            }
            //==
        
        }

    }

    protected void PageIndexChanging(Object sender, GridViewPageEventArgs e)
    {
        //頁面變更
        SqlDataSource1_Load(SqlDataSource1, e);

        string PageIndexTxt = "";
        PageIndexTxt = Request.QueryString["PageIndex"];
        if (PageIndexTxt != "")
        {
            GridView1.PageIndex = Convert.ToInt32(PageIndexTxt);
        }

    }

    protected void GoBackBtn_Click(object sender, EventArgs e)
    {
        //回上一頁
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        //Server.Transfer("Menu.aspx?ID=" + AccountTxt_D);
        Response.Redirect("Menu.aspx?ID=" + AccountTxt_D);
    }

    protected void AddNewsTypeBtn_Click(object sender, EventArgs e)
    {
        //新增最新消息
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));

        Response.Redirect("NewsType_add.aspx?ID=" + AccountTxt_D);

    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditData")
        {
            //============================很重要====抓選取的值===開始======
            int indexint = Convert.ToInt32(e.CommandArgument);
            //Label1.Text = Convert.ToString(GridView1.DataKeys[indexint]["AutoNo"].ToString());
            string indexStr = Convert.ToString(GridView1.DataKeys[indexint]["NTypeCode"].ToString());

            string PageStr = Convert.ToString(GridView1.PageIndex); //取得頁面頁數值
            // Label1.Text = Convert.ToString(GridView1.PageIndex); 
            //============================很重要====抓選取的值===結束======

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
            Security mySecurity = new Security();
            string AccountTxt_D = "";
            string indexTxt = mySecurity.Encrypt(indexStr);
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
            Response.Redirect("NewsType_Edit.aspx?ID=" + AccountTxt_D + "&index=" + indexTxt + "&PageIndex=" + PageStr);

        }

        if (e.CommandName == "DelData")
        {
            //============================很重要====抓選取的值===開始======
            int indexint = Convert.ToInt32(e.CommandArgument);
            //Label1.Text = Convert.ToString(GridView1.DataKeys[indexint]["AutoNo"].ToString());
            string indexStr = Convert.ToString(GridView1.DataKeys[indexint]["NTypeCode"].ToString());
            //string PageStr = Convert.ToString(GridView1.PageIndex); //取得頁面頁數值
            // Label1.Text = indexStr;
            //============================很重要====抓選取的值===結束======

            Panel1.Visible = true;

            Session["DelNo"] = indexStr;
            //測試用KeyWordTxt.Text = indexStr;
        }

    }

    protected void CancelBtn_Click(object sender, EventArgs e)
    {
        //取消刪除
        Session["DelNo"] = "";
        Panel1.Visible = false;

    }
    protected void DelBtn2_Click(object sender, EventArgs e)
    {
        //刪除
        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        conn.Open();

        string SQLtxt2 = string.Format("delete Ns_TypeRelated where NTypeCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command = new SqlCommand(SQLtxt2, conn);
        Command.ExecuteNonQuery();

        string SQLtxt5 = string.Format("delete NewsType where NTypeCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command4 = new SqlCommand(SQLtxt5, conn);
        Command4.ExecuteNonQuery();

        conn.Close();

        //===========記錄檔======================
        string AccountTxt = Convert.ToString(ViewState["AccountID"]);
        string IpTxt = "";
        string AcctionTxt = "刪除一筆最新消息的類別資料(" + Convert.ToString(Session["DelNo"]) + ")。";
        IpTxt = HttpContext.Current.Request.UserHostAddress;
        EventClass EventClass = new EventClass(AccountTxt, Session["AccountNoTxt1"].ToString(), PageName, AcctionTxt, IpTxt);
        //=================================

        Panel1.Visible = false;

        SqlDataSource1_Load(SqlDataSource1, e);

    }

    protected void StartSrcBtn_Click(object sender, EventArgs e)
    {
        //開始關鍵字查詢
        //開始搜尋

        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;

        if (KeyWordTxt.Text == "")
        {

        }
        else
        {

            StringClass = new StringClass(KeyWordTxt.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }

        }

        //===

        if (isokint != 12)
        {

        }
        else
        {
            SqlDataSource1_Load(SqlDataSource1, e);
        }

    }

    protected void SqlDataSource1_Load(object sender, EventArgs e)
    {

        //select * from NewsType where Status=1 

        string Sql = string.Format(@"select * from NewsType where ");
        string Sql2 = " Status not in(3) ";
        string Sql3 = "";
        string Sql4 = "";
        string Sql5 = "";
        string Sql6 = "";

        if ( KeyWordTxt.Text == "" && Status.SelectedValue == "0")
        {

        }
        else
        {

            if (Status.SelectedValue != "0")
            {
                Sql3 = Sql3 + " and Status=" + Status.SelectedValue + "";
            }

            if (KeyWordTxt.Text != "")
            {
                Sql4 = Sql4 + " and NTypeCode like '%" + KeyWordTxt.Text + "%'";
                Sql5 = Sql5 + " and NTypeName like '%" + KeyWordTxt.Text + "%'";
            }

        }

        Sql = Sql + Sql2 + Sql3 + Sql4 + " or " + Sql2 + Sql3 + Sql5 + " order by Status,Nu desc ";

        this.SqlDataSource1.SelectCommand = Sql;
        this.SqlDataSource1.SelectCommandType = SqlDataSourceCommandType.Text;

        //===

    }



}