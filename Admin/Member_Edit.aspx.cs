using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_Member_Edit : System.Web.UI.Page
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
            ViewState["PasswordTxt5"] = "";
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
                /*
                MbCodeLb
                MbID

                MbName
                MbTel

                AccountTxt3
                TrialsDate

                ExamCheckBox
                PayShowCheckBox
                NuTxt
                Status

                ClassDL
                DegreeDL                 
                 */
                string SQLtxt = string.Format(@"select Member.AutoNo 'AutoNo',
Member.MbCode 'MbCode',
Member_ClassRelated.ClassCode 'ClassCode',
Member_DegreeRelated.DegreeCode 'DegreeCode',
Member.MbID 'MbID',
Member.MbName 'MbName',
Member.MbTel 'MbTel',
Member.AccountTxt 'AccountTxt',
Member.TrialsDate 'TrialsDate',
Member.Exam 'Exam',
Member.PayShow 'PayShow',
Member.ModifyDate 'ModifyDate',
Member.Nu 'Nu',
Member.Status 'Status'
from Member Member 
join Member_ClassRelated Member_ClassRelated on Member_ClassRelated.MbCode=Member.MbCode 
join Member_DegreeRelated Member_DegreeRelated on Member_DegreeRelated.MbCode=Member.MbCode 
where Member.MbCode='{0}' ", indexTxt);

                SearchTableClass SearchTable = new SearchTableClass();
                DataTable MyDataTable2 = SearchTable.SearchTable(SQLtxt);

                string ClassCodeTxt = "";
                string DegreeCodeTxt = "";
                string ExamTxt_a="";
                string PayShowTxt_a = "";

                MbCodeLb.Text = MyDataTable2.Rows[0]["MbCode"].ToString();

                ClassCodeTxt = MyDataTable2.Rows[0]["ClassCode"].ToString();
                DegreeCodeTxt = MyDataTable2.Rows[0]["DegreeCode"].ToString();

                MbID.Text = MyDataTable2.Rows[0]["MbID"].ToString();
                MbName.Text = MyDataTable2.Rows[0]["MbName"].ToString();
                MbTel.Text = MyDataTable2.Rows[0]["MbTel"].ToString();
                AccountTxt3.Text = MyDataTable2.Rows[0]["AccountTxt"].ToString();
                TrialsDate.Text = MyDataTable2.Rows[0]["TrialsDate"].ToString();
                ExamTxt_a = MyDataTable2.Rows[0]["Exam"].ToString();

                if (ExamTxt_a=="1")
                {
                    ExamCheckBox.Checked = true;
                }

                PayShowTxt_a = MyDataTable2.Rows[0]["PayShow"].ToString();

                if (PayShowTxt_a == "1")
                {
                    PayShowCheckBox.Checked = true;
                }

                NuTxt.Text = MyDataTable2.Rows[0]["Nu"].ToString();
                Status.SelectedValue = MyDataTable2.Rows[0]["Status"].ToString();

                SQLtxt = "";
                MyDataTable2.Dispose();

                string SQLtxt6 = "select DegreeCode,DegreeName from Degree where status=1 order by DegreeNu ";
                SearchTableClass SearchTable6 = new SearchTableClass();
                DataTable MyDataTable6 = SearchTable6.SearchTable(SQLtxt6);
                DegreeDL.Items.Clear();
                if (MyDataTable6.Rows.Count < 1)
                {

                    DegreeDL.Items.Add(new ListItem("==請選擇級數==", "0"));


                }
                else
                {
                    DegreeDL.Items.Add(new ListItem("==請選擇級數==", "0"));

                    int i = 0;
                    while (i < MyDataTable6.Rows.Count)
                    {
                        DegreeDL.Items.Add(new ListItem(MyDataTable6.Rows[i]["DegreeName"].ToString(), MyDataTable6.Rows[i]["DegreeCode"].ToString()));
                        i++;
                    }

                }

                DegreeDL.SelectedValue = DegreeCodeTxt;

                SQLtxt6 = "";
                MyDataTable6.Dispose();

                string SQLtxt7 = "select ClassCode,ClassName from ClassData where status=1 order by Nu desc ";
                SearchTableClass SearchTable7 = new SearchTableClass();
                DataTable MyDataTable7 = SearchTable7.SearchTable(SQLtxt7);
                ClassDL.Items.Clear();
                if (MyDataTable7.Rows.Count < 1)
                {

                    ClassDL.Items.Add(new ListItem("==請選擇班級==", "0"));


                }
                else
                {
                    ClassDL.Items.Add(new ListItem("==請選擇班級==", "0"));

                    int i = 0;
                    while (i < MyDataTable7.Rows.Count)
                    {
                        ClassDL.Items.Add(new ListItem(MyDataTable7.Rows[i]["ClassName"].ToString(), MyDataTable7.Rows[i]["ClassCode"].ToString()));
                        i++;
                    }

                }

                ClassDL.SelectedValue = ClassCodeTxt;
                

                SQLtxt7 = "";
                MyDataTable7.Dispose();

                Panel1.Visible = false;


            }
            //===
        }
        //==

    }
    protected void GoBackBtn_Click(object sender, EventArgs e)
    {
        //回上一頁
        string PageIndexTxt = Request.QueryString["PageIndex"];

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("Member_Show.aspx?ID=" + AccountTxt_D + "&PageIndex=" + PageIndexTxt);

    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位資料
        MbID.Text = "";
        DegreeDL.SelectedValue = "0";
        ClassDL.SelectedValue = "0";

        MbName.Text = "";
        MbTel.Text = "";
        AccountTxt3.Text = "";
        PasswordTxt3.Text = "";
        PasswordTxt2.Text = "";
        TrialsDate.Text = "";
        ExamCheckBox.Checked = false;
        PayShowCheckBox.Checked = false;
        Status.SelectedValue = "1";

        NuTxt.Text = "";
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        //修改資料

        
        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;

        //MbID
        if (MbID.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入學員級証編號" + "');", true);
            isokint = isokint - 1; //1
        }
        else
        {
            StringClass = new StringClass(MbID.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }
        }

        //ClassDL
        if (ClassDL.SelectedValue == "0")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選擇班級" + "');", true);
            isokint = isokint - 1; //2
        }


        //DegreeDL
        if (DegreeDL.SelectedValue == "0")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選擇學員級數" + "');", true);
            isokint = isokint - 1; //2
        }

        //MbName
        if (MbName.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入學員名字" + "');", true);
            isokint = isokint - 1; //1
        }
        else
        {
            StringClass = new StringClass(MbName.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }
        }



        //MbTel
        if (MbTel.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入手機或電話號碼" + "');", true);
            isokint = isokint - 1; //1
        }
        else
        {
            StringClass = new StringClass(MbTel.Text, 10);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }
        }

        //AccountTxt
        if (AccountTxt3.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入帳號" + "');", true);
            isokint = isokint - 1; //1
        }
        else
        {

            string SQLtxt = "select * from Member where AccountTxt='" + AccountTxt3.Text + "'";
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable AccountTable = SearchTable.SearchTable(SQLtxt);

            if (AccountTable.Rows.Count < 1)
            {

            }
            else
            {
               // ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "帳號重複,請重新輸入" + "');", true);
               // isokint = isokint - 1;
               // AccountTxt3.Text = "";
            }

            StringClass = new StringClass(AccountTxt3.Text, 1);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }
        }

        //===

        if (PasswordTxt3.Text == "" )
        {

            if (PasswordTxt2.Text!="")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入密碼" + "');", true);
                isokint = isokint - 1; //3      
            }

        }
        else
        {

            StringClass = new StringClass(PasswordTxt3.Text, 2);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }

        }

        //===

        if (PasswordTxt2.Text == "")
        {
            if (PasswordTxt3.Text != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入再次確認密碼" + "');", true);
                isokint = isokint - 1; //3            
            }
        }
        else
        {

            StringClass = new StringClass(PasswordTxt2.Text, 2);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }

        }

        //===

        if (PasswordTxt3.Text != PasswordTxt2.Text)
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "密碼與再次確認密碼並不相符" + "');", true);
            isokint = isokint - 1; //4
        }



        //NuTxt
        if (NuTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入排序數據" + "');", true);
            isokint = isokint - 1; //2
        }
        else
        {

            StringClass = new StringClass(NuTxt.Text, 6);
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
            string IpTxt = "";
            IpTxt = HttpContext.Current.Request.UserHostAddress;


            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            conn.Open();

            string SQLtxt_a = "";

            if (PasswordTxt3.Text != "") 
            {
                SQLtxt_a = string.Format(@" Update Member set MbID=@MbID,
MbName=@MbName,MbTel=@MbTel,TrialsDate=@TrialsDate,AccountTxt=@AccountTxt,
PasswordTxt=@PasswordTxt,Exam=@Exam,PayShow=@PayShow,
ModifyDate=GetDate(),EditUser=@EditUser,Nu=@Nu,Status=@Status where MbCode=@MbCode ");
            } 
            else 
            {
                SQLtxt_a = string.Format(@" Update Member set MbID=@MbID,
MbName=@MbName,MbTel=@MbTel,TrialsDate=@TrialsDate,AccountTxt=@AccountTxt,
Exam=@Exam,PayShow=@PayShow,
ModifyDate=GetDate(),EditUser=@EditUser,Nu=@Nu,Status=@Status where MbCode=@MbCode ");
            }

            SqlCommand Command = new SqlCommand(SQLtxt_a, conn);

            Command.Parameters.Add("@MbCode", SqlDbType.NVarChar, 100, "MbCode").Value = MbCodeLb.Text;
            Command.Parameters.Add("@MbID", SqlDbType.NVarChar, 50, "MbID").Value = MbID.Text;
            Command.Parameters.Add("@MbName", SqlDbType.NVarChar, 50, "MbName").Value = MbName.Text;
            Command.Parameters.Add("@MbTel", SqlDbType.NVarChar, 50, "MbTel").Value = MbTel.Text;
            Command.Parameters.Add("@TrialsDate", SqlDbType.DateTime, 8, "TrialsDate").Value = TrialsDate.Text;
            Command.Parameters.Add("@AccountTxt", SqlDbType.NVarChar, 30, "AccountTxt").Value = AccountTxt3.Text;

            if (PasswordTxt3.Text != "")
            {
                Command.Parameters.Add("@PasswordTxt", SqlDbType.NVarChar, 30, "PasswordTxt").Value = PasswordTxt3.Text;
            }

            string ExamTxt = "";
            if (ExamCheckBox.Checked == true)
            {
                ExamTxt = "1";
            }
            else
            {
                ExamTxt = "0";
            }

            Command.Parameters.Add("@Exam", SqlDbType.Int, 4, "Exam").Value = Convert.ToInt32(ExamTxt);

            string PayShowTxt = "";
            if (PayShowCheckBox.Checked == true)
            {
                PayShowTxt = "1";
            }
            else
            {
                PayShowTxt = "0";
            }

            Command.Parameters.Add("@PayShow", SqlDbType.Int, 4, "PayShow").Value = Convert.ToInt32(PayShowTxt);
            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;
            Command.ExecuteNonQuery();



            string SQLtxt4 = string.Format("delete from Member_DegreeRelated where MbCode='{0}'", MbCodeLb.Text);
            SqlCommand Command4 = new SqlCommand(SQLtxt4, conn);
            Command4.ExecuteNonQuery();

            SqlCommand Command2 = new SqlCommand(@"INSERT Member_DegreeRelated (MbCode,DegreeCode,CreateUser,Nu,Status) VALUES (@MbCode,@DegreeCode,@CreateUser,@Nu,@Status)", conn);
            Command2.Parameters.Add("@MbCode", SqlDbType.NVarChar, 100, "SkillCode").Value = MbCodeLb.Text;
            Command2.Parameters.Add("@DegreeCode", SqlDbType.NVarChar, 100, "DegreeCode").Value = DegreeDL.SelectedValue;
            Command2.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command2.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command2.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;
            Command2.ExecuteNonQuery();

            string SQLtxt5 = string.Format("delete from Member_ClassRelated where MbCode='{0}'", MbCodeLb.Text);
            SqlCommand Command5 = new SqlCommand(SQLtxt5, conn);
            Command5.ExecuteNonQuery();

            SqlCommand Command3 = new SqlCommand(@"INSERT Member_ClassRelated (MbCode,ClassCode,CreateUser,Nu,Status) VALUES (@MbCode,@ClassCode,@CreateUser,@Nu,@Status)", conn);
            Command3.Parameters.Add("@MbCode", SqlDbType.NVarChar, 100, "SkillCode").Value = MbCodeLb.Text;
            Command3.Parameters.Add("@ClassCode", SqlDbType.NVarChar, 100, "ClassCode").Value = ClassDL.SelectedValue;
            Command3.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command3.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command3.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;
            Command3.ExecuteNonQuery();

            conn.Close();

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);

            Security mySecurity = new Security();

            string AccountTxt_D = "";
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));

            //===========記錄檔======================
            string AccountTxt = Convert.ToString(ViewState["AccountID"]);
            // string IpTxt = "";
            string AcctionTxt = "修改學員資料(" + MbCodeLb.Text + ")。";
            // IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "變更資料儲存完成" + "');", true);

        }

    }

    protected void TrialsDateBtn_Click(object sender, ImageClickEventArgs e)
    {
        //選擇考試日期
        Panel1.Visible = true;
    }

    protected void CloseWinBtn_Click(object sender, EventArgs e)
    {
        char dod = Convert.ToChar(" ");
        string Calendar0txt = Calendar1.SelectedDate.ToString();
        string[] Calendar1txt = Calendar0txt.Split(dod);
        TrialsDate.Focus();
        TrialsDate.Text = Calendar1txt[0];
        Panel1.Visible = false;

    }

}