using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_ClassData_Show : System.Web.UI.Page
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
                  //  Response.Redirect("menu.aspx?error=201&ID=" + AccountTxt_D);
                }

            }

            Panel1.Visible = false;
            
            //===
            SqlDataSource1_Load(SqlDataSource1, e);
            string pageIndexTxt = "";
            pageIndexTxt = Request.QueryString["PageIndex"];
            if (pageIndexTxt != "")
            {
                GridView1.PageIndex = Convert.ToInt32(pageIndexTxt);

            }

        }
        //==
    }
    
    protected void GoBackBtn_Click(object sender, EventArgs e)
    {
        //回上一頁
        Session["AccounyID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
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

    protected void CancelBtn_Click(object sender, EventArgs e)
    {
        //取消刪除
        Session["DelNo"] = "";
        Panel1.Visible = false;
    }


    protected void AddClassDataBtn_Click(object sender, EventArgs e)
    {
        //新增班級
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        string teststr = Convert.ToString(ViewState["AccountNoTxt1"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));

        Response.Redirect("ClassData_Add.aspx?ID=" + AccountTxt_D);
    }


    protected void DelBtn2_Click(object sender, EventArgs e)
    {
        //刪除資料

        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        conn.Open();

        string SQLtxt2 = string.Format("delete from Member_ClassRelated where ClassCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command2 = new SqlCommand(SQLtxt2, conn);
        Command2.ExecuteNonQuery();

        string SQLtxt3 = string.Format("delete from Class_CourseRelated where ClassCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command3 = new SqlCommand(SQLtxt3, conn);
        Command3.ExecuteNonQuery();

        string SQLtxt4 = string.Format("delete from ClassData where ClassCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command4 = new SqlCommand(SQLtxt4, conn);
        Command4.ExecuteNonQuery();

        conn.Close();

        //===========記錄檔======================
        string AccountTxt = Convert.ToString(ViewState["AccountID"]);
        string IpTxt = "";
        string AcctionTxt = "刪除班級(" + Convert.ToString(Session["DelNo"]) + ")。";
        IpTxt = HttpContext.Current.Request.UserHostAddress;
        EventClass EventClass = new EventClass(AccountTxt, Session["AccountNoTxt1"].ToString(), PageName, AcctionTxt, IpTxt);
        //=================================
        Session["DelNo"] = "";
        Panel1.Visible = false;
        SqlDataSource1_Load(SqlDataSource1, e);

    }


    protected void StartSrcBtn_Click(object sender, EventArgs e)
    {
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



    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "EditData")
        {
            //====很重要抓值開始=====
            int indexint = Convert.ToInt32(e.CommandArgument);
            string indexstr = Convert.ToString(GridView1.DataKeys[indexint]["ClassCode"].ToString());
            string PageStr = Convert.ToString(GridView1.PageIndex); //取得頁面值

            //====很重要抓值結束====

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
            Security mySecurity = new Security();
            string AccountTxt_D = "";
            string indexTxt = mySecurity.Encrypt(indexstr);
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
            Response.Redirect("ClassData_Edit.aspx?ID=" + AccountTxt_D + "&index=" + indexTxt + "&PageIndex" + PageStr);

        }

        //EditCourse
        if (e.CommandName == "EditCourse")
        {
            //====很重要抓值開始=====
            int indexint = Convert.ToInt32(e.CommandArgument);
            string indexstr = Convert.ToString(GridView1.DataKeys[indexint]["ClassCode"].ToString());
            string PageStr = Convert.ToString(GridView1.PageIndex); //取得頁面值

            //====很重要抓值結束====

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
            Security mySecurity = new Security();
            string AccountTxt_D = "";
            string indexTxt = mySecurity.Encrypt(indexstr);
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
            Response.Redirect("CourseData_show.aspx?ID=" + AccountTxt_D + "&index=" + indexTxt + "&PageIndex" + PageStr);

        }

        if (e.CommandName == "DelData")
        {
            //===重要值抓取====開始

            int indexint = Convert.ToInt32(e.CommandArgument);
            string indexStr = Convert.ToString(GridView1.DataKeys[indexint]["ClassCode"].ToString());

            //===重要值抓取====結束

            Panel1.Visible = true;

            Session["DelNo"] = indexStr;

        }


    }


    protected void SqlDataSource1_Load(object sender, EventArgs e)
    {
        string Sql = string.Format(@" 
select ClassData.AutoNo 'AutoNo',
ClassData.ClassCode 'ClassCode',
ClassData.ClassName 'ClassName',
ClassData.ClassTxt 'ClassTxt',
ClassData.ModifyDate 'ModifyDate',
ClassData.Nu 'Nu',
ClassData.Status 'Status' 
from ClassData ClassData  
where ");

        string Sql3 = " ClassData.Status not in(9) ";
        string Sql2 = "";
        string Sql4 = "";
        string Sql5 = "";
        string Sql6 = "";
        string Sql7 = "";

        if (KeyWordTxt.Text == "" && Status.SelectedValue == "0")
        {

        }
        else
        {

            if (Status.SelectedValue != "0")
            {
                Sql2 = Sql2 + " and ClassData.Status=" + Status.SelectedValue + " ";
            }


            if (KeyWordTxt.Text != "")
            {
                Sql4 = Sql4 + " and ClassData.ClassName like '%" + KeyWordTxt.Text + "%'";
                Sql5 = Sql5 + " and ClassData.ClassCode like '%" + KeyWordTxt.Text + "%'";
            }

        }

        Sql = Sql + Sql3 + Sql2 + Sql4 + " or " + Sql3 + Sql2 + Sql5 + " order by ClassData.Status,ClassData.Nu desc ";

        //測試用
        // Label1.Text = Sql;

        this.SqlDataSource1.SelectCommand = Sql;
        this.SqlDataSource1.SelectCommandType = SqlDataSourceCommandType.Text;
        //==

    }


    protected void GridView1_Sorted(object sender, EventArgs e)
    {

        string Sql = string.Format(@" 
select ClassData.AutoNo 'AutoNo',
ClassData.ClassCode 'ClassCode',
ClassData.ClassName 'ClassName',
ClassData.ClassTxt 'ClassTxt',
ClassData.ModifyDate 'ModifyDate',
ClassData.Nu 'Nu',
ClassData.Status 'Status' 
from ClassData ClassData  
where ");

        string Sql3 = " ClassData.Status not in(9) ";
        string Sql2 = "";
        string Sql4 = "";
        string Sql5 = "";
        string Sql6 = "";
        string Sql7 = "";
        string Sql8 = "";

        if (KeyWordTxt.Text == "" && Status.SelectedValue == "0")
        {

        }
        else
        {

            if (Status.SelectedValue != "0")
            {
                Sql2 = Sql2 + " and ClassData.Status=" + Status.SelectedValue + " ";
            }


            if (KeyWordTxt.Text != "")
            {
                Sql4 = Sql4 + " and ClassData.ClassName like '%" + KeyWordTxt.Text + "%'";
                Sql5 = Sql5 + " and ClassData.ClassCode like '%" + KeyWordTxt.Text + "%'";
            }

        }
        Sql8 = "";

        if (ViewState["mySorting"].ToString() == "Ascending")
        {
            Sql8 = " order by " + GridView1.SortExpression + " ";
        }
        else
        {
            Sql8 = " order by " + GridView1.SortExpression + " desc ";
        }

        Sql = Sql + Sql3 + Sql2 + Sql4 + " or " + Sql3 + Sql2 + Sql5 + Sql8;

        this.SqlDataSource1.SelectCommand = Sql;
        this.SqlDataSource1.SelectCommandType = SqlDataSourceCommandType.Text;
        //==

    }

    protected void GridView1_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (ViewState["mySorting"] == null)
        {
            e.SortDirection = SortDirection.Ascending;
            ViewState["mySorting"] = "Ascending";
        }
        else
        {
            if (ViewState["mySorting"].ToString() == "Ascending")
            {
                e.SortDirection = SortDirection.Descending;
                ViewState["mySorting"] = "Descending";

            }
            else
            {

                e.SortDirection = SortDirection.Ascending;
                ViewState["mySorting"] = "Ascending";
            }
        }
        //===    
    }
    //====


}