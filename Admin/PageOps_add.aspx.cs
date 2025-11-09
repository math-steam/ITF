using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_PageOps_add : System.Web.UI.Page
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
                // Server.Transfer("Login.aspx");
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

                CounterClass CounterTxt = new CounterClass();
                string CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "OPS", "", "PageOpsNo", 3, 7, "w");

                ViewState["PageOpsNoTxt"] = CounterNotxt2;

                PageOpsNoLb.Text = Convert.ToString(ViewState["PageOpsNoTxt"]);


                string SQLtxt = "select CodeTxt,LevelName from PageLevel where status=1 order by Nu desc ";
                SearchTableClass SearchTable = new SearchTableClass();
                DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);
                PageLevelDL.Items.Clear();
                if (MyDataTable.Rows.Count < 1)
                {

                    PageLevelDL.Items.Add(new ListItem("==請選擇類別==", "0"));

                }
                else
                {
                    PageLevelDL.Items.Add(new ListItem("==請選擇類別==", "0"));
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
        Response.Redirect("PageOps_Show.aspx?ID=" + AccountTxt_D);

    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位
        PageLevelDL.SelectedValue="0";
        OptionsName.Text="";
        NuTxt.Text = "";
        Status.SelectedValue = "0";

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        //新增資料
        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;

        //PageLevelDL
        if (PageLevelDL.SelectedValue == "0")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選擇一個類別" + "');", true);
            isokint = isokint - 1; //1
        }


        //OptionsName
        if (OptionsName.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入選項名稱" + "');", true);
            isokint = isokint - 1; //2
        }
        else
        {

            StringClass = new StringClass(OptionsName.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //2
            }

        }

        //===

        //NuTxt
        if (NuTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入排序數據" + "');", true);
            isokint = isokint - 1; //3
        }
        else
        {

            StringClass = new StringClass(NuTxt.Text, 6);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }

        }

        //===
        if (isokint != 12)
        {

        }
        else
        {

            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            conn.Open();

            SqlCommand Command = new SqlCommand("INSERT PageOptions (CodeTxt,OptionsName,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@CodeTxt,@OptionsName,GETDATE(),@CreateUser,@EditUser,@Nu,@Status)", conn);
            //CodeTxt,OptionsName,

            Command.Parameters.Add("@CodeTxt", SqlDbType.NVarChar, 100, "CodeTxt").Value = PageOpsNoLb.Text;
            Command.Parameters.Add("@OptionsName", SqlDbType.NVarChar, 100, "OptionsName").Value = OptionsName.Text;
            Command.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;

            Command.ExecuteNonQuery();


            string PageLevelDLTxt = PageLevelDL.SelectedValue;

            SqlCommand Command2 = new SqlCommand("INSERT PLevelRelated (LevelCode,OptionsCode,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@LevelCode,@OptionsCode,GETDATE(),@CreateUser,@EditUser,@Nu,@Status)", conn);

            Command2.Parameters.Add("@LevelCode", SqlDbType.NVarChar, 100, "LevelCode").Value = PageLevelDLTxt;
            Command2.Parameters.Add("@OptionsCode", SqlDbType.NVarChar, 100, "OptionsCode").Value = PageOpsNoLb.Text;

            Command2.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command2.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command2.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command2.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;

            Command2.ExecuteNonQuery();


            conn.Close();

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);

            Security mySecurity = new Security();

            string AccountTxt_D = "";
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));

            //===========記錄檔======================
            string AccountTxt = Convert.ToString(ViewState["AccountID"]);
            string IpTxt = "";
            string AcctionTxt = "新增一筆功能選項(" + PageOpsNoLb.Text + "；名稱為：" + OptionsName.Text + "；類別為：" + PageLevelDLTxt + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            Response.Redirect("PageOps_Show.aspx?ID=" + AccountTxt_D);

        }



    }

}