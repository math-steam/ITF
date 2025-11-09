using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_PageOps_Show : System.Web.UI.Page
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
                //Server.Transfer("Login.aspx");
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

            // PageLevelDL
            string SQLtxt = "select CodeTxt,LevelName from PageLevel where status<>3 order by status,Nu desc ";
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);
            PageLevelDL.Items.Clear();
            if (MyDataTable.Rows.Count < 1)
            {

                PageLevelDL.Items.Add(new ListItem("==查詢全部==", "0"));

            }
            else
            {
                PageLevelDL.Items.Add(new ListItem("==查詢全部==", "0"));
                int i = 0;
                while (i < MyDataTable.Rows.Count)
                {
                    PageLevelDL.Items.Add(new ListItem(MyDataTable.Rows[i]["LevelName"].ToString(), MyDataTable.Rows[i]["CodeTxt"].ToString()));
                    i++;
                }

            }

            SQLtxt = "";
            MyDataTable.Dispose();
            //====
            SqlDataSource1_Load(SqlDataSource1, e);
            string PageIndexTxt = "";
            PageIndexTxt = Request.QueryString["PageIndex"];
            if (PageIndexTxt != "")
            {
                GridView1.PageIndex = Convert.ToInt32(PageIndexTxt);
            }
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


    protected void AddPageLevelBtn_Click(object sender, EventArgs e)
    {
        //新增功能選項
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));

        Response.Redirect("PageOps_add.aspx?ID=" + AccountTxt_D);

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

    protected void DelBtn2_Click(object sender, EventArgs e)
    {
        //刪除一筆資料

        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        conn.Open();

        string SQLtxt2 = string.Format("delete PLevelRelated where OptionsCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command = new SqlCommand(SQLtxt2, conn);
        Command.ExecuteNonQuery();

        string SQLtxt3 = string.Format("delete OPageRelated where OptionsCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command2 = new SqlCommand(SQLtxt3, conn);
        Command2.ExecuteNonQuery();

        string SQLtxt4 = string.Format("delete AuthorityRelated where OptionsCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command3 = new SqlCommand(SQLtxt4, conn);
        Command3.ExecuteNonQuery();

        string SQLtxt5 = string.Format("delete PageOptions where CodeTxt='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command4 = new SqlCommand(SQLtxt5, conn);
        Command4.ExecuteNonQuery();

        conn.Close();
        Panel1.Visible = false;
        //===========記錄檔======================
        string AccountTxt = Convert.ToString(ViewState["AccountID"]);
        string IpTxt = "";
        string AcctionTxt = "刪除一筆功能選項資料(" + Convert.ToString(Session["DelNo"]) + ")。";
        IpTxt = HttpContext.Current.Request.UserHostAddress;
        EventClass EventClass = new EventClass(AccountTxt, Session["AccountNoTxt1"].ToString(), PageName, AcctionTxt, IpTxt);
        //=================================
        SqlDataSource1_Load(SqlDataSource1, e);

    }

    protected void CancelBtn_Click(object sender, EventArgs e)
    {
        //取消刪除
        Session["DelNo"] = "";
        Panel1.Visible = false;

    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditData")
        {
            //============================很重要====抓選取的值===開始======
            int indexint = Convert.ToInt32(e.CommandArgument);
            //Label1.Text = Convert.ToString(GridView1.DataKeys[indexint]["AutoNo"].ToString());
            string indexStr = Convert.ToString(GridView1.DataKeys[indexint]["CodeTxt"].ToString());

            string PageStr = Convert.ToString(GridView1.PageIndex); //取得頁面頁數值
            // Label1.Text = Convert.ToString(GridView1.PageIndex); 
            //============================很重要====抓選取的值===結束======

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
            Security mySecurity = new Security();
            string AccountTxt_D = "";
            string indexTxt = mySecurity.Encrypt(indexStr);
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
            Response.Redirect("PageOps_Edit.aspx?ID=" + AccountTxt_D + "&index=" + indexTxt + "&PageIndex=" + PageStr);

        }
        if (e.CommandName == "DelData")
        {
            //============================很重要====抓選取的值===開始======
            int indexint = Convert.ToInt32(e.CommandArgument);
            //Label1.Text = Convert.ToString(GridView1.DataKeys[indexint]["AutoNo"].ToString());
            string indexStr = Convert.ToString(GridView1.DataKeys[indexint]["CodeTxt"].ToString());
            //string PageStr = Convert.ToString(GridView1.PageIndex); //取得頁面頁數值
            // Label1.Text = indexStr;
            //============================很重要====抓選取的值===結束======

            Panel1.Visible = true;

            Session["DelNo"] = indexStr;
        }
    }

    protected void StartSrcBtn_Click(object sender, EventArgs e)
    {
        //開始關鍵字查詢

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
    
    /*
     select * from PageOptions PageOptions
join PLevelRelated PLevelRelated on PLevelRelated.OptionsCode=PageOptions.CodeTxt 
join PageLevel PageLevel on PageLevel.CodeTxt=PLevelRelated.LevelCode
where PageOptions.Status not in(3) 
and PageOptions.Status=2 
and PageLevel.CodeTxt=''

and PageOptions.OptionsName=''
and PageOptions.CodeTxt=''

order by PageOptions.Status,PageOptions.Nu
     */

        string Sql = string.Format(@"select * from PageOptions PageOptions 
join PLevelRelated PLevelRelated on PLevelRelated.OptionsCode=PageOptions.CodeTxt 
join PageLevel PageLevel on PageLevel.CodeTxt=PLevelRelated.LevelCode where ");

        string Sql3 = " PageOptions.Status not in(3) ";
        string Sql2 = "";
        string Sql4 = "";
        string Sql5 = "";

        if (PageLevelDL.SelectedValue == "0" && KeyWordTxt.Text == "" && Status.SelectedValue == "0")
        {

        }
        else
        {
            if (PageLevelDL.SelectedValue != "0")
            {
                Sql2 = " and PageLevel.CodeTxt='" + PageLevelDL.SelectedValue + "' ";
            }

            if (Status.SelectedValue != "0")
            {
                Sql2 = Sql2 + " and PageOptions.Status=" + Status.SelectedValue + "";
            }

            if (KeyWordTxt.Text != "")
            {
                Sql4 = Sql4 + " and PageOptions.OptionsName like '%" + KeyWordTxt.Text + "%'";
                Sql5 = Sql5 + " and PageOptions.CodeTxt like '%" + KeyWordTxt.Text + "%'";
            }

        }

        Sql = Sql + Sql3 + Sql2 + Sql4 + " or " + Sql3 + Sql2 + Sql5 + " order by PageOptions.Status,PageOptions.Nu desc ";

        this.SqlDataSource1.SelectCommand = Sql;
        this.SqlDataSource1.SelectCommandType = SqlDataSourceCommandType.Text;

        //===

    }




}