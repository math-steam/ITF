using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_Member_Pay : System.Web.UI.Page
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
            string teststr = Convert.ToString(Session["AccountNoTxt1"]);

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
            
            if (Request.QueryString["index"] != null || Request.QueryString["index"] != "")
            {
                string indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

                ViewState["MbNoTxt1"] = indexTxt;

                string SQLtxt = string.Format(@"select AutoNo 'AutoNo',
MbCode 'MbCode',
MbName 'MbName' from Member 
where MbCode='{0}' ", indexTxt);

                SearchTableClass SearchTable = new SearchTableClass();
                DataTable MyDataTable2 = SearchTable.SearchTable(SQLtxt);

                MbCodeLb.Text = MyDataTable2.Rows[0]["MbCode"].ToString();
                MbName.Text = MyDataTable2.Rows[0]["MbName"].ToString();

                SQLtxt = "";
                MyDataTable2.Dispose();

            }
            //===
            Panel1.Visible = false;

            SqlDataSource1_Load(SqlDataSource1, e);
            GridView1.DataBind();
            GridView1.Focus();
        }
        //===
    }
    protected void GoBackBtn_Click(object sender, EventArgs e)
    {
        //回上一頁
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("Member_Show.aspx?ID=" + AccountTxt_D);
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
        if (e.CommandName == "DelData")
        {

            //刪除檔案
            int IndexInt = Convert.ToInt32(e.CommandArgument);
            string indexStr = Convert.ToString(GridView1.DataKeys[IndexInt]["AutoNo"].ToString());

            //ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選擇繳費日期" +IndexInt+ "');", true);
            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);
            conn.Open();

            string SQLtxt2 = string.Format("delete from TuitionRecord where AutoNo={0}", indexStr);
            SqlCommand Command2 = new SqlCommand(SQLtxt2, conn);
            Command2.ExecuteNonQuery();

            conn.Close();

            SqlDataSource1_Load(SqlDataSource1, e);
            GridView1.DataBind();
            GridView1.Focus();

        }

    }

    protected void SqlDataSource1_Load(object sender, EventArgs e)
    {
        Security mySecurity = new Security();
        string indexTxt = "";
        if (Request.QueryString["index"] != null || Request.QueryString["index"] != "")
        {

            //  indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

        }

        indexTxt = Convert.ToString(ViewState["MbNoTxt1"]);

        string Sql = string.Format(@" select TuitionRecord.AutoNo 'AutoNo',
 TuitionRecord.MbCode 'MbCode',
TuitionRecord.PaymentDate 'PaymentDate',
TuitionRecord.Price 'Price',
TuitionRecord.CreateDate 'CreateDate' 
from TuitionRecord TuitionRecord 
 where TuitionRecord.MbCode='{0}' order by TuitionRecord.PaymentDate desc ", Convert.ToString(ViewState["MbNoTxt1"]));

        this.SqlDataSource1.SelectCommand = Sql;
        this.SqlDataSource1.SelectCommandType = SqlDataSourceCommandType.Text;

        // Label1.Text = Sql;
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        //新增繳費記錄

        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;



        if (PaymentDate.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選擇繳費日期" + "');", true);
            isokint = isokint - 1; //3      
        }


        //Price
        if (Price.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入繳費金額" + "');", true);
            isokint = isokint - 1; //2
        }
        else
        {

            StringClass = new StringClass(Price.Text, 6);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //2
            }

        }

                if (isokint != 12)
        {

        }
        else
        {
            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            conn.Open();

            SqlCommand Command = new SqlCommand(@"INSERT TuitionRecord (MbCode,PaymentDate,Price,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@MbCode,@PaymentDate,@Price,GetDate(),@CreateUser,@EditUser,1,1)", conn);
            Command.Parameters.Add("@MbCode", SqlDbType.NVarChar, 100, "MbCode").Value = MbCodeLb.Text;
            Command.Parameters.Add("@PaymentDate", SqlDbType.DateTime, 8, "PaymentDate").Value = PaymentDate.Text;
            Command.Parameters.Add("@Price", SqlDbType.Int, 4, "Price").Value = Convert.ToInt32(Price.Text);
            Command.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.ExecuteNonQuery();

            conn.Close();

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);

            Security mySecurity = new Security();

            string AccountTxt_D = "";
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));

            //===========記錄檔======================
            string AccountTxt = Convert.ToString(ViewState["AccountID"]);
            string IpTxt = "";
            string AcctionTxt = "新增繳費記錄(" + MbCodeLb.Text + "；金額：" + Price.Text + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Session["AccountNoTxt1"].ToString(), PageName, AcctionTxt, IpTxt);
            //=================================
            SqlDataSource1_Load(SqlDataSource1, e);
            GridView1.DataBind();
            GridView1.Focus();
        }
    }

    protected void PaymentDateBtn_Click(object sender, ImageClickEventArgs e)
    {
        //繳費日期選擇
        Panel1.Visible = true;
    }

    protected void CloseWinBtn_Click(object sender, EventArgs e)
    {
        char dod = Convert.ToChar(" ");
        string Calendar0txt = Calendar1.SelectedDate.ToString();
        string[] Calendar1txt = Calendar0txt.Split(dod);
        PaymentDate.Focus();
        PaymentDate.Text = Calendar1txt[0];
        Panel1.Visible = false;
    }

}