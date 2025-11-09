using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_Groups_Show : System.Web.UI.Page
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

        if (AccountTxt != AccountTxt_D || ViewState["AccountID"] == "")
            {
                Server.Transfer("Login.aspx");
            }
            else
            {

                PageCheckClass PageCheckData = new PageCheckClass();

                int RowsCountInt = PageCheckData.PageCheck(Convert.ToString(Session["AccountID"]), PageName);
                if (RowsCountInt < 1)
                {
                  //  Response.Redirect("menu.aspx?error=201&ID=" + AccountTxt_D);
                }

            }
            Panel1.Visible = false;

            string SQLtxt = "select case when Status=1 Then '啟用' else '未啟用' end StatusTxt,* from AccountGroups order by Status,Nu desc ";
            SearchTableClass SearchTable = new SearchTableClass();
            GridView1.DataSource = SearchTable.SearchTable(SQLtxt);
            GridView1.DataBind();
            string PageIndexTxt = "";
            PageIndexTxt = Request.QueryString["PageIndex"];
            if (PageIndexTxt != "")
            {
                GridView1.PageIndex = Convert.ToInt32(PageIndexTxt);
            }
            //===

        }
        //====
    }


    protected void PageIndexChanging(Object sender, GridViewPageEventArgs e)
    {
        string SQLtxt = "select case when Status=1 Then '啟用' else '未啟用' end StatusTxt,* from AccountGroups order by Status,Nu desc ";
        SearchTableClass SearchTable = new SearchTableClass();
        GridView1.PageIndex = e.NewPageIndex;
        GridView1.DataSource = SearchTable.SearchTable(SQLtxt);
        GridView1.DataBind();
    }

    protected void GridViewRowDeleting(object sender, GridViewDeleteEventArgs e)
    {

        int testint = Convert.ToInt32(e.RowIndex);
       // int indexint = Convert.ToInt32(e.CommandArgument);
       // SearchTableClass SearchTable = new SearchTableClass();
       // string indexInt = SearchTable.getAutoNo2(testint,"CodeTxt", " select * from AccountGroups order by Status,Nu desc ");

        //============================很重要====抓選取的值===開始======
        //int indexint = Convert.ToInt32(e.CommandArgument);
        //Label1.Text = Convert.ToString(GridView1.DataKeys[indexint]["AutoNo"].ToString());
        string indexStr = Convert.ToString(GridView1.DataKeys[testint]["CodeTxt"].ToString());
        //string PageStr = Convert.ToString(GridView1.PageIndex); //取得頁面頁數值
       // Label1.Text = indexStr;
        //============================很重要====抓選取的值===結束======


        Panel1.Visible = true;

        Session["DelNo"] = indexStr;
        
    }

    protected void CancelBtn_Click(object sender, EventArgs e)
    {
        //取消刪除

        Session["DelNo"] = "";
        Panel1.Visible = false;
    }


    protected void DelBtn2_Click(object sender, EventArgs e)
    {
        //刪除一筆資料

        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        conn.Open();
        string SQLtxt2 = string.Format("delete from AccountGroups where CodeTxt='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command = new SqlCommand(SQLtxt2, conn);
        Command.ExecuteNonQuery();

        string SQLtxt4 = string.Format("delete from ALevelRelated where GroupsCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command2 = new SqlCommand(SQLtxt4, conn);
        Command2.ExecuteNonQuery();

        string SQLtxt5 = string.Format("delete from AAccountRelated where GroupsCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command3 = new SqlCommand(SQLtxt5, conn);
        Command3.ExecuteNonQuery();

        conn.Close();

        //===========記錄檔======================
        string AccountTxt =Convert.ToString(ViewState["AccountID"]);
        string IpTxt = "";
        string AcctionTxt = "刪除一筆群組帳號(" + Convert.ToString(Session["DelNo"]) + ")。";
        IpTxt = HttpContext.Current.Request.UserHostAddress;
        EventClass EventClass = new EventClass(AccountTxt, Session["AccountNoTxt1"].ToString(), PageName, AcctionTxt, IpTxt);
        //=================================

        string SQLtxt = "select case when Status=1 Then '啟用' else '未啟用' end StatusTxt,* from AccountGroups order by Status,Nu desc ";
        SearchTableClass SearchTable = new SearchTableClass();
        GridView1.DataSource = SearchTable.SearchTable(SQLtxt);
        GridView1.DataBind();

        Session["DelNo"] = "";
        Panel1.Visible = false;
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditData")
        {
           // int index = Convert.ToInt32(e.CommandArgument);

            //============================很重要====抓選取的值===開始======
           int indexint = Convert.ToInt32(e.CommandArgument);
           // string indexint = Convert.ToString(e.CommandArgument);
            //Label1.Text = Convert.ToString(GridView1.DataKeys[indexint]["AutoNo"].ToString());
            string indexStr = Convert.ToString(GridView1.DataKeys[indexint]["CodeTxt"].ToString());
            //string indexStr = indexint;
            string PageStr = Convert.ToString(GridView1.PageIndex); //取得頁面頁數值
            // Label1.Text = Convert.ToString(GridView1.PageIndex); 
            //============================很重要====抓選取的值===結束======

            //修改管理帳號
            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
            Security mySecurity = new Security();
            string AccountTxt_D = "";
            string indexTxt = mySecurity.Encrypt(indexStr);
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
            Response.Redirect("Groups_Edit.aspx?ID=" + AccountTxt_D + "&index=" + indexTxt);
            
        }

    }


    protected void GoBackBtn_Click(object sender, EventArgs e)
    {
        //回上一頁
        //帳號群組管理
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        //Server.Transfer("Menu.aspx?ID=" + AccountTxt_D);
        Response.Redirect("Menu.aspx?ID=" + AccountTxt_D);
    }
    protected void AddGroupsBtn_Click(object sender, EventArgs e)
    {
        //新增帳號群組

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        //Server.Transfer("Menu.aspx?ID=" + AccountTxt_D);
        Response.Redirect("Groups_add.aspx?ID=" + AccountTxt_D);


    }
}