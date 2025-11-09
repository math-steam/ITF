using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_PageFile_Show : System.Web.UI.Page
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
                  //  Response.Redirect("menu.aspx?error=201&ID=" + AccountTxt_D);
                }
            }

            Panel1.Visible = false;

            string SQLtxt = "select CodeTxt,LevelName from PageLevel where status=1 order by Nu desc ";
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);
            PageLevelDL.Items.Clear();
            if (MyDataTable.Rows.Count < 1)
            {

                PageLevelDL.Items.Add(new ListItem("==請選擇網頁層次==", "0"));
                PageOpsDL.Items.Add(new ListItem("==請選擇網頁功能==", "0"));

            }
            else
            {
                PageLevelDL.Items.Add(new ListItem("==請選擇網頁層次==", "0"));
                PageOpsDL.Items.Add(new ListItem("==請選擇網頁功能==", "0"));
                int i = 0;
                while (i < MyDataTable.Rows.Count)
                {
                    PageLevelDL.Items.Add(new ListItem(MyDataTable.Rows[i]["LevelName"].ToString(), MyDataTable.Rows[i]["CodeTxt"].ToString()));
                    i++;
                }

            }

            SQLtxt = "";
            MyDataTable.Dispose();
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
    protected void AddPageLevelBtn_Click(object sender, EventArgs e)
    {
        //新增網頁
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));

        Response.Redirect("PageFile_add.aspx?ID=" + AccountTxt_D);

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
    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditData")
        {

            //============================很重要====抓選取的值===開始======
            int indexint = Convert.ToInt32(e.CommandArgument);
            //Label1.Text = Convert.ToString(GridView1.DataKeys[indexint]["AutoNo"].ToString());
            string indexStr = Convert.ToString(GridView1.DataKeys[indexint]["PageCode"].ToString());

            string PageStr = Convert.ToString(GridView1.PageIndex); //取得頁面頁數值
            // Label1.Text = Convert.ToString(GridView1.PageIndex); 
            //============================很重要====抓選取的值===結束======

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
            Security mySecurity = new Security();
            string AccountTxt_D = "";
            string indexTxt = mySecurity.Encrypt(indexStr);
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
            Response.Redirect("PageFile_Edit.aspx?ID=" + AccountTxt_D + "&index=" + indexTxt + "&PageIndex=" + PageStr);


        }

        //SetPhotoBtn
        if (e.CommandName == "SetPhotoBtn")
        {

            //設定照片
            string indexint = Convert.ToString(e.CommandArgument);

           // string indexStr = Convert.ToString(GridView1.DataKeys[indexint]["PageCode"].ToString());
            string PageStr = Convert.ToString(GridView1.PageIndex); //取得頁面頁數值

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Security mySecurity = new Security();
            string AccountTxt_D = "";
            string indexTxt = mySecurity.Encrypt(Convert.ToString(indexint));

            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
            Response.Redirect("PagePhotoShow.aspx?ID=" + AccountTxt_D + "&index=" + indexTxt + "&PageIndex=" + PageStr);

        }

        //SetFileBtn
        if (e.CommandName == "SetFileBtn")
        {
            //設定照片
            string indexint = Convert.ToString(e.CommandArgument);

            // string indexStr = Convert.ToString(GridView1.DataKeys[indexint]["PageCode"].ToString());
            string PageStr = Convert.ToString(GridView1.PageIndex); //取得頁面頁數值

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Security mySecurity = new Security();
            string AccountTxt_D = "";
            string indexTxt = mySecurity.Encrypt(Convert.ToString(indexint));

            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
            Response.Redirect("FileLinkShow.aspx?ID=" + AccountTxt_D + "&index=" + indexTxt + "&PageIndex=" + PageStr);

        }


        if (e.CommandName == "DelData")
        {
            //============================很重要====抓選取的值===開始======
            int indexint = Convert.ToInt32(e.CommandArgument);
            //Label1.Text = Convert.ToString(GridView1.DataKeys[indexint]["AutoNo"].ToString());
            string indexStr = Convert.ToString(GridView1.DataKeys[indexint]["PageCode"].ToString());
            //string PageStr = Convert.ToString(GridView1.PageIndex); //取得頁面頁數值
            // Label1.Text = indexStr;
            //============================很重要====抓選取的值===結束======

            Panel1.Visible = true;

            Session["DelNo"] = indexStr;
            //測試用KeyWordTxt.Text = indexStr;
        }

    }
    protected void DelBtn2_Click(object sender, EventArgs e)
    {
        //刪除資料

        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        conn.Open();

        string SQLtxt2 = string.Format("delete OPageRelated where PageCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command = new SqlCommand(SQLtxt2, conn);
        Command.ExecuteNonQuery();

        string SQLtxt3 = string.Format("delete P_PhotoRelated where PageCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command2 = new SqlCommand(SQLtxt3, conn);
        Command2.ExecuteNonQuery();

        string SQLtxt4 = string.Format("delete P_FileRelated where PageCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command3 = new SqlCommand(SQLtxt4, conn);
        Command3.ExecuteNonQuery();

        string SQLtxt5 = string.Format("delete PageFile where PageCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command4 = new SqlCommand(SQLtxt5, conn);
        Command4.ExecuteNonQuery();

        conn.Close();
  
        //===========記錄檔======================
        string AccountTxt = Convert.ToString(ViewState["AccountID"]);
        string IpTxt = "";
        string AcctionTxt = "刪除頁面關聯檔案資訊(" + Convert.ToString(Session["DelNo"]) + ")。";
        IpTxt = HttpContext.Current.Request.UserHostAddress;
        EventClass EventClass = new EventClass(AccountTxt, Session["AccountNoTxt1"].ToString(), PageName, AcctionTxt, IpTxt);
        //=================================

        Panel1.Visible = false;

        SqlDataSource1_Load(SqlDataSource1, e);

    }
    protected void CancelBtn_Click(object sender, EventArgs e)
    {
        //取消刪除
        Session["DelNo"] = "";
        Panel1.Visible = false;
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
    protected void PageLevelDL_SelectedIndexChanged(object sender, EventArgs e)
    {
        //選擇網頁層次 下拉選單
        /*
select PageOptions.OptionsName 'OptionsName',PageOptions.CodeTxt 'CodeTxt' from PlevelRelated PlevelRelated 
join PageLevel PageLevel on PlevelRelated.LevelCode=PageLevel.CodeTxt 
join PageOptions PageOptions on PageOptions.CodeTxt=PlevelRelated.OptionsCode 
where PageLevel.CodeTxt='' and PageOptions.Status=1 order by PageOptions.Nu desc 
         * 
         */
        string SQLtxt = string.Format(@"select PageOptions.OptionsName 'OptionsName',PageOptions.CodeTxt 'CodeTxt' from PlevelRelated PlevelRelated 
join PageLevel PageLevel on PlevelRelated.LevelCode=PageLevel.CodeTxt 
join PageOptions PageOptions on PageOptions.CodeTxt=PlevelRelated.OptionsCode 
where PageLevel.CodeTxt='{0}' and PageOptions.Status=1 order by PageOptions.Nu desc ", PageLevelDL.SelectedValue);
        SearchTableClass SearchTable = new SearchTableClass();
        DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);
        PageOpsDL.Items.Clear();
        if (MyDataTable.Rows.Count < 1)
        {
            PageOpsDL.Items.Add(new ListItem("==請選擇網頁功能==", "0"));
        }
        else
        {
            PageOpsDL.Items.Add(new ListItem("==請選擇網頁功能==", "0"));
            int i = 0;
            while (i < MyDataTable.Rows.Count)
            {
                PageOpsDL.Items.Add(new ListItem(MyDataTable.Rows[i]["OptionsName"].ToString(), MyDataTable.Rows[i]["CodeTxt"].ToString()));
                i++;
            }
        }

        SQLtxt = "";
        MyDataTable.Dispose();
    }

    protected void SqlDataSource1_Load(object sender, EventArgs e)
    {

        /*
    select PageFile.AutoNo,PageFile.PageCode,PageFile.PageTitle,PageOptions.OptionsName,
    PageFile.ModifyDate,PageFile.Nu,PageFile.Status,* from PageFile PageFile
    join OPageRelated OPageRelated on OPageRelated.PageCode=PageFile.PageCode 
    join PageOptions PageOptions on PageOptions.CodeTxt=OPageRelated.OptionsCode 
    join PLevelRelated PLevelRelated on PLevelRelated.OptionsCode=PageOptions.CodeTxt 
    join PageLevel PageLevel on PageLevel.CodeTxt=PLevelRelated.LevelCode 
    where PageFile.Status not in(3) 
    and PageLevel.CodeTxt=''
    and PageOptions.CodeTxt='' 
    and PageFile.Status=1
    and PageFile.PageCode='%%' 
    or and PageFile.PageTitle ='%%'     
        */

        string Sql = string.Format(@"select PageFile.AutoNo 'AutoNo',PageFile.PageCode 'PageCode',PageFile.PageTitle 'PageTitle',PageOptions.OptionsName 'OptionsName',
    PageFile.ModifyDate 'ModifyDate',PageFile.Nu 'Nu',PageFile.Status 'Status' from PageFile PageFile 
    join OPageRelated OPageRelated on OPageRelated.PageCode=PageFile.PageCode 
    join PageOptions PageOptions on PageOptions.CodeTxt=OPageRelated.OptionsCode 
    join PLevelRelated PLevelRelated on PLevelRelated.OptionsCode=PageOptions.CodeTxt 
    join PageLevel PageLevel on PageLevel.CodeTxt=PLevelRelated.LevelCode where ");

        string Sql2 = " PageFile.Status not in(3) ";
        string Sql3 = "";
        string Sql4 = "";
        string Sql5 = "";
        string Sql6 = "";

        if (PageLevelDL.SelectedValue == "0" && PageOpsDL.SelectedValue=="0" && KeyWordTxt.Text == "" && Status.SelectedValue == "0")
        {

        }
        else
        {
            if (PageLevelDL.SelectedValue != "0")
            {
                Sql3 = " and PageLevel.CodeTxt='" + PageLevelDL.SelectedValue + "' ";
            }

            if (PageOpsDL.SelectedValue != "0")
            {
                Sql3 = Sql3 + " and PageOptions.CodeTxt='" + PageOpsDL.SelectedValue + "' ";
            }

            if (Status.SelectedValue != "0")
            {
                Sql3 = Sql3 + " and PageFile.Status=" + Status.SelectedValue + "";
            }

            if (KeyWordTxt.Text != "")
            {
                Sql4 = Sql4 + " and PageFile.PageCode like '%" + KeyWordTxt.Text + "%'";
                Sql5 = Sql5 + " and PageFile.PageTitle like '%" + KeyWordTxt.Text + "%'";
            }

        }

        Sql = Sql + Sql2 + Sql3 + Sql4 + " or " + Sql2 + Sql3 + Sql5 + " order by PageFile.Status,PageFile.Nu desc ";

        this.SqlDataSource1.SelectCommand = Sql;
        this.SqlDataSource1.SelectCommandType = SqlDataSourceCommandType.Text;


    }


}