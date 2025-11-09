using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_Auth_Show : System.Web.UI.Page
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
            Label1.Text = PageName;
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

    protected void DelBtn2_Click(object sender, EventArgs e)
    {
        //確定刪除
    }
    protected void CancelBtn_Click(object sender, EventArgs e)
    {
        //取消刪除
    }

    protected void SqlDataSource1_Load(object sender, EventArgs e)
    { 
        /*
    select AccountGroups2.AutoNo,AccountGroups2.CodeTxt,AccountGroups2.GroupsName,Groups.Nu2,
AccountGroups2.ModifyDate,AccountGroups2.Nu,AccountGroups2.Status from 
(select AccountGroups.CodeTxt,COUNT(AuthorityRelated.GroupsCode)'Nu2' from AccountGroups AccountGroups 
left Join AuthorityRelated AuthorityRelated on AuthorityRelated.GroupsCode=AccountGroups.CodeTxt
where AccountGroups.Status<>3
group by AccountGroups.CodeTxt) Groups 
right Join AccountGroups AccountGroups2 on AccountGroups2.CodeTxt=Groups.CodeTxt
where AccountGroups2.Status<>3 order by AccountGroups2.Status,AccountGroups2.Nu desc
    */

        string Sql = string.Format(@"select AccountGroups2.AutoNo,AccountGroups2.CodeTxt,AccountGroups2.GroupsName,Groups.Nu2,
AccountGroups2.ModifyDate,AccountGroups2.Nu,AccountGroups2.Status from 
(select AccountGroups.CodeTxt,COUNT(AuthorityRelated.GroupsCode)'Nu2' from AccountGroups AccountGroups 
left Join AuthorityRelated AuthorityRelated on AuthorityRelated.GroupsCode=AccountGroups.CodeTxt
where AccountGroups.Status<>3
group by AccountGroups.CodeTxt) Groups 
right Join AccountGroups AccountGroups2 on AccountGroups2.CodeTxt=Groups.CodeTxt
where ");

        string Sql2 = " AccountGroups2.Status<>3 ";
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
                Sql3 = Sql3 + " and AccountGroups2.Status=" + Status.SelectedValue + "";
            }

            if (KeyWordTxt.Text != "")
            {
                Sql4 = Sql4 + " and AccountGroups2.GroupsName like '%" + KeyWordTxt.Text + "%'";
                Sql5 = Sql5 + " and AccountGroups2.CodeTxt like '%" + KeyWordTxt.Text + "%'";
            }
        }

        Sql = Sql + Sql2 + Sql3 + Sql4 + " or " + Sql2 + Sql3 + Sql5 + " order by AccountGroups2.Status,AccountGroups2.Nu desc ";

        this.SqlDataSource1.SelectCommand = Sql;
        this.SqlDataSource1.SelectCommandType = SqlDataSourceCommandType.Text;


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
            //============================很重要====抓選取的值===開始======
            //==int indexint = Convert.ToInt32(e.CommandArgument);
            string indexint = Convert.ToString(e.CommandArgument);
            //Label1.Text = Convert.ToString(GridView1.DataKeys[indexint]["AutoNo"].ToString());
            //==string indexStr = Convert.ToString(GridView1.DataKeys[indexint]["PageCode"].ToString());
            string indexStr = indexint;

            string PageStr = Convert.ToString(GridView1.PageIndex); //取得頁面頁數值
            // Label1.Text = Convert.ToString(GridView1.PageIndex); 
            //============================很重要====抓選取的值===結束======

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
            Security mySecurity = new Security();
            string AccountTxt_D = "";
            string indexTxt = mySecurity.Encrypt(indexStr);
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
            Response.Redirect("Auth_Edit.aspx?ID=" + AccountTxt_D + "&index=" + indexTxt + "&PageIndex=" + PageStr);

        }

    }


}