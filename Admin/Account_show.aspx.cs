using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_Account_show : System.Web.UI.Page
{

    public string PageName = HttpContext.Current.Request.CurrentExecutionFilePath;

    protected void Page_Load(object sender, EventArgs e)
    {

        //測試用
       // Label1.Visible = false;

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
                Server.Transfer("Login.aspx");
            }
            else
            {

                PageCheckClass PageCheckData = new PageCheckClass();
                int RowsCountInt = PageCheckData.PageCheck(Convert.ToString(Session["AccountID"]), PageName);
                if (RowsCountInt<1)
                {
                  //  Response.Redirect("menu.aspx?error=201&ID=" + AccountTxt_D);
                }
            }

            string SQLtxt = "select CodeTxt,GroupsName from AccountGroups where status=1 order by Nu desc ";
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);
            GroupsDL.Items.Clear();
            if (MyDataTable.Rows.Count < 1)
            {

                GroupsDL.Items.Add(new ListItem("==全部類別==", "0"));

            }
            else
            {
                GroupsDL.Items.Add(new ListItem("==全部類別==", "0"));
                int i = 0;
                while (i < MyDataTable.Rows.Count)
                {
                    GroupsDL.Items.Add(new ListItem(MyDataTable.Rows[i]["GroupsName"].ToString(), MyDataTable.Rows[i]["CodeTxt"].ToString()));
                    i++;
                }

            }

            SQLtxt = "";
            MyDataTable.Dispose();
            //====

            SqlDataSource1_Load(SqlDataSource1,e);
            string PageIndexTxt = "";
            PageIndexTxt = Request.QueryString["PageIndex"];
            if (PageIndexTxt != "")
            {
                GridView1.PageIndex = Convert.ToInt32(PageIndexTxt);
            }
            GridView1.DataBind();
            //this.GridView1.DataBind();
            Panel1.Visible = false;
        }


    }
    protected void AddAccountBtn_Click(object sender, EventArgs e)
    {
        //新增帳號 按鈕
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        //Server.Transfer("Menu.aspx?ID=" + AccountTxt_D);
        Response.Redirect("Account_add.aspx?ID=" + AccountTxt_D);

    }
    protected void GoBackBtn_Click(object sender, EventArgs e)
    {
        //回上一頁 按鈕
        //帳號群組管理
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        //Server.Transfer("Menu.aspx?ID=" + AccountTxt_D);
        Response.Redirect("Menu.aspx?ID=" + AccountTxt_D);
    }

    protected void DelBtn2_Click(object sender, EventArgs e)
    {
        //刪除按鈕

        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        conn.Open();

        string SQLtxt2 = string.Format("update Account set status=3 where AutoNo='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command = new SqlCommand(SQLtxt2, conn);
        Command.ExecuteNonQuery();

        string SQLtxt5 = string.Format("delete from AAccountRelated where AccountNo='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command3 = new SqlCommand(SQLtxt5, conn);
        Command3.ExecuteNonQuery();

        conn.Close();

        //===========記錄檔======================
        string AccountTxt = Convert.ToString(ViewState["AccountID"]);
        string IpTxt = "";
        string AcctionTxt = "刪除一筆帳號(" + Convert.ToString(Session["DelNo"]) + ")。";
        IpTxt = HttpContext.Current.Request.UserHostAddress;
        EventClass EventClass = new EventClass(AccountTxt, Session["AccountNoTxt1"].ToString(), PageName, AcctionTxt, IpTxt);
        //=================================



    }
    protected void CancelBtn_Click(object sender, EventArgs e)
    {
        //取消刪除按鈕

        Session["DelNo"] = "";
        Panel1.Visible = false;

    }
    protected void PageIndexChanging(Object sender, GridViewPageEventArgs e)
    { 
        //頁面變更
        SqlDataSource1_Load(SqlDataSource1, e);

        string PageIndexTxt = "";
        PageIndexTxt = Request.QueryString["PageIndex"];
        if (PageIndexTxt!="")
        {
            GridView1.PageIndex =Convert.ToInt32(PageIndexTxt);
        }
        

    }

    protected void GridViewRowDeleting(object sender, GridViewDeleteEventArgs e)
    {

        int testint = Convert.ToInt32(e.RowIndex);

        Label1.Text = Convert.ToString(testint);

    /*
        SearchTableClass SearchTable = new SearchTableClass();
        string indexInt = SearchTable.getAutoNo2(testint, "CodeTxt", " select * from AccountGroups order by Status,Nu desc ");

        Panel1.Visible = true;

        Session["DelNo"] = indexInt;
     */
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditData")
        {

            //============================很重要====抓選取的值===開始======
            int indexint= Convert.ToInt32(e.CommandArgument);
            //Label1.Text = Convert.ToString(GridView1.DataKeys[indexint]["AutoNo"].ToString());
            string indexStr = Convert.ToString(GridView1.DataKeys[indexint]["AutoNo"].ToString());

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
            Response.Redirect("Account_Edit.aspx?ID=" + AccountTxt_D + "&index=" + indexTxt + "&PageIndex=" + PageStr);
            
        }

        if (e.CommandName == "DelData")
        {
            //============================很重要====抓選取的值===開始======
            int indexint = Convert.ToInt32(e.CommandArgument);
            //Label1.Text = Convert.ToString(GridView1.DataKeys[indexint]["AutoNo"].ToString());
            string indexStr = Convert.ToString(GridView1.DataKeys[indexint]["AutoNo"].ToString());
            //string PageStr = Convert.ToString(GridView1.PageIndex); //取得頁面頁數值
            Label1.Text = indexStr; 
            //============================很重要====抓選取的值===結束======

            Panel1.Visible = true;

            Session["DelNo"] = indexStr;

        }
        

    }



 //   void SqlDataSource1_Selected(object sender, SqlDataSourceStatusEventArgs e)

    protected void SqlDataSource1_Load(object sender, EventArgs e)
    { 
                /*
select * from AAccountRelated AAccountRelated 
right join Account Account on Account.AutoNo=AAccountRelated.AccountNo 
left join AccountGroups AccountGroups on AccountGroups.CodeTxt= AAccountRelated.GroupsCode     
         */
        string Sql = string.Format(@"select 
Account.AutoNo 'AutoNo',
Account.AccountName 'AccountName',
Account.CName 'CName',
AccountGroups.GroupsName 'GroupsName',
Account.Email 'Email',
Account.Nu 'Nu',
Account.Status 'Status',
Account.ModifyDate 'ModifyDate' 
from AAccountRelated AAccountRelated 
right join Account Account on Account.AutoNo=AAccountRelated.AccountNo 
left join AccountGroups AccountGroups on AccountGroups.CodeTxt= AAccountRelated.GroupsCode 
        ");
        string Sql2 = "";
        string Sql3 = "";
        string Sql4 = "";
        string Sql5 = "";
        string Sql6 = "";

        if (GroupsDL.SelectedValue == "0" && KeyWordTxt.Text == "" && Status.SelectedValue == "0")
        {
            Sql6 = string.Format(@" where Account.Status not in(3) ");
        }
        else {
            Sql = Sql + string.Format(@" where ");

          
            int nuInt = 0;

            

            if (GroupsDL.SelectedValue == "0")
            {
            
            }else{

                Sql2 = Sql2 + string.Format(@" Account.Status not in(3) and AccountGroups.CodeTxt='{0}' ", GroupsDL.SelectedValue);
                nuInt = nuInt + 1;
            }



            if (Status.SelectedValue=="0")
            {
            
            }
            else
            {
                if (nuInt!=0)
                {
                    Sql2 = Sql2 + string.Format(@" and ");
                }

                Sql2 = Sql2 + string.Format(@" Account.Status not in(3) and Account.Status={0} ", Status.SelectedValue);
                nuInt = nuInt + 1;

            }



            if (KeyWordTxt.Text == "")
            {

            }
            else {
                if (nuInt != 0)
                {
                    Sql3 = Sql3 + string.Format(@" and ");
                }
                Sql5 = Sql2 + Sql3 + string.Format(@" Account.Email like '%{0}%' ", KeyWordTxt.Text);
                Sql4 = Sql2 + Sql3 + string.Format(@" Account.Cname like '%{0}%' or ", KeyWordTxt.Text);
                Sql3 = Sql3 + string.Format(@" Account.Status not in(3) and  Account.AccountName like '%{0}%' or ", KeyWordTxt.Text);

            }

        }


        Sql = Sql + Sql2 + Sql3 + Sql4 + Sql5 + Sql6 + " order by Account.Status,Account.Nu desc,Account.ModifyDate Desc ";


        this.SqlDataSource1.SelectCommand = Sql;
        this.SqlDataSource1.SelectCommandType = SqlDataSourceCommandType.Text;
        
        //測試使用
        //Label1.Text = Sql;
    }


    protected void StartSrcBtn_Click(object sender, EventArgs e)
    {
        SqlDataSource1_Load(SqlDataSource1, e);
        
        //GridView1.DataBind();
    }
}