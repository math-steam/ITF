using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_FileLinkShow : System.Web.UI.Page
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

            SqlDataSource1_Load(SqlDataSource1, e);

        }
        //====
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
        //Server.Transfer("Groups_Show.aspx?ID=" + AccountTxt_D);
        Response.Redirect("PageFile_Show.aspx?ID=" + AccountTxt_D + "&PageIndex=" + PageIndexTxt);
    }


    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteData")
        {

            //刪除檔案
            int IndexInt = Convert.ToInt32(e.CommandArgument);

            string SQLtxt = string.Format(@" select * from FileRecord where AutoNo={0} ", IndexInt);
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable FileTable = SearchTable.SearchTable(SQLtxt);

            string FileNo = FileTable.Rows[0]["FileNo"].ToString();
            string FileName = FileTable.Rows[0]["FileName"].ToString();

            FileClass FileClass = new FileClass();
            FileClass.FileDelete2(FileName);

            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);
            conn.Open();

            string SQLtxt2 = string.Format("delete from FileRecord where AutoNo={0}", IndexInt);
            SqlCommand Command2 = new SqlCommand(SQLtxt2, conn);
            Command2.ExecuteNonQuery();

            string SQLtxt3 = string.Format("delete from P_FileRelated where FileNo='{0}'", FileNo);
            SqlCommand Command3 = new SqlCommand(SQLtxt3, conn);
            Command3.ExecuteNonQuery();

            conn.Close();

            SqlDataSource1_Load(SqlDataSource1, e);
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

    protected void Button1_Click(object sender, EventArgs e)
    {
        //新增檔案
        StringClass StringClass;
        String ErrorMessageTxt = "";

        string PhotoFile1 = "";
        string PhotoFile2 = "";
        string PhotoFile3 = "";
        string PhotoFile4 = "";
        string PhotoFile5 = "";

        int isokint = 6;

        //檔案一 檢驗
        if (FileUpload1.HasFile == false)
        {

        }
        else
        {
            String FileUpload1Txt = FileUpload1.FileName.ToString(); //檔案名字

            char dod = Convert.ToChar(".");
            string[] PhotoFileName = FileUpload1Txt.Split(dod);

            if (PhotoFileName[1].ToString() == "xlsx" || PhotoFileName[1].ToString() == "html" || PhotoFileName[1].ToString() == "doc" || PhotoFileName[1].ToString() == "DOC" || PhotoFileName[1].ToString() == "xml" || PhotoFileName[1].ToString() == "XML" || PhotoFileName[1].ToString() == "pdf" || PhotoFileName[1].ToString() == "PDF" || PhotoFileName[1].ToString() == "docx" || PhotoFileName[1].ToString() == "DOCX" || PhotoFileName[1].ToString() == "zip" || PhotoFileName[1].ToString() == "ZIP" || PhotoFileName[1].ToString() == "rar" || PhotoFileName[1].ToString() == "RAR")
            {

                PhotoFile1 = FileUpload1.FileName.ToString();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選用正確的檔案格式" + "');", true);
                isokint = isokint - 1; //1
            }

        }

        //檔案二 檢驗
        if (FileUpload2.HasFile == false)
        {

        }
        else
        {
            String FileUpload1Txt = FileUpload2.FileName.ToString(); //檔案名字

            char dod = Convert.ToChar(".");
            string[] PhotoFileName = FileUpload1Txt.Split(dod);

            if (PhotoFileName[1].ToString() == "xlsx" || PhotoFileName[1].ToString() == "html" || PhotoFileName[1].ToString() == "doc" || PhotoFileName[1].ToString() == "DOC" || PhotoFileName[1].ToString() == "xml" || PhotoFileName[1].ToString() == "XML" || PhotoFileName[1].ToString() == "pdf" || PhotoFileName[1].ToString() == "PDF" || PhotoFileName[1].ToString() == "docx" || PhotoFileName[1].ToString() == "DOCX" || PhotoFileName[1].ToString() == "zip" || PhotoFileName[1].ToString() == "ZIP" || PhotoFileName[1].ToString() == "rar" || PhotoFileName[1].ToString() == "RAR")
            {

                PhotoFile2 = FileUpload2.FileName.ToString();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選用正確的檔案格式" + "');", true);
                isokint = isokint - 1; //2
            }

        }

        //檔案三 檢驗
        if (FileUpload3.HasFile == false)
        {

        }
        else
        {
            String FileUpload1Txt = FileUpload3.FileName.ToString(); //檔案名字

            char dod = Convert.ToChar(".");
            string[] PhotoFileName = FileUpload1Txt.Split(dod);

            if (PhotoFileName[1].ToString() == "xlsx" || PhotoFileName[1].ToString() == "html" || PhotoFileName[1].ToString() == "doc" || PhotoFileName[1].ToString() == "DOC" || PhotoFileName[1].ToString() == "xml" || PhotoFileName[1].ToString() == "XML" || PhotoFileName[1].ToString() == "pdf" || PhotoFileName[1].ToString() == "PDF" || PhotoFileName[1].ToString() == "docx" || PhotoFileName[1].ToString() == "DOCX" || PhotoFileName[1].ToString() == "zip" || PhotoFileName[1].ToString() == "ZIP" || PhotoFileName[1].ToString() == "rar" || PhotoFileName[1].ToString() == "RAR")
            {

                PhotoFile3 = FileUpload3.FileName.ToString();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選用正確的檔案格式" + "');", true);
                isokint = isokint - 1; //3
            }

        }

        //檔案四 檢驗
        if (FileUpload4.HasFile == false)
        {

        }
        else
        {
            String FileUpload1Txt = FileUpload4.FileName.ToString(); //檔案名字

            char dod = Convert.ToChar(".");
            string[] PhotoFileName = FileUpload1Txt.Split(dod);

            if (PhotoFileName[1].ToString() == "xlsx" || PhotoFileName[1].ToString() == "html" || PhotoFileName[1].ToString() == "doc" || PhotoFileName[1].ToString() == "DOC" || PhotoFileName[1].ToString() == "xml" || PhotoFileName[1].ToString() == "XML" || PhotoFileName[1].ToString() == "pdf" || PhotoFileName[1].ToString() == "PDF" || PhotoFileName[1].ToString() == "docx" || PhotoFileName[1].ToString() == "DOCX" || PhotoFileName[1].ToString() == "zip" || PhotoFileName[1].ToString() == "ZIP" || PhotoFileName[1].ToString() == "rar" || PhotoFileName[1].ToString() == "RAR")
            {

                PhotoFile4 = FileUpload4.FileName.ToString();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選用正確的檔案格式" + "');", true);
                isokint = isokint - 1; //4
            }

        }

        //檔案五 檢驗
        if (FileUpload5.HasFile == false)
        {

        }
        else
        {
            String FileUpload1Txt = FileUpload5.FileName.ToString(); //檔案名字

            char dod = Convert.ToChar(".");
            string[] PhotoFileName = FileUpload1Txt.Split(dod);

            if (PhotoFileName[1].ToString() == "xlsx" || PhotoFileName[1].ToString() == "html" || PhotoFileName[1].ToString() == "doc" || PhotoFileName[1].ToString() == "DOC" || PhotoFileName[1].ToString() == "xml" || PhotoFileName[1].ToString() == "XML" || PhotoFileName[1].ToString() == "pdf" || PhotoFileName[1].ToString() == "PDF" || PhotoFileName[1].ToString() == "docx" || PhotoFileName[1].ToString() == "DOCX" || PhotoFileName[1].ToString() == "zip" || PhotoFileName[1].ToString() == "ZIP" || PhotoFileName[1].ToString() == "rar" || PhotoFileName[1].ToString() == "RAR")
            {

                PhotoFile5 = FileUpload5.FileName.ToString();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選用正確的檔案格式" + "');", true);
                isokint = isokint - 1; //5
            }

        }
        //====檢驗結束

        if (isokint != 6)
        {

        }
        else
        {

            string FileNameTxt2 = PhotoFile1 + "," + PhotoFile2 + "," + PhotoFile3 + "," + PhotoFile4 + "," + PhotoFile5;

            char dod2 = Convert.ToChar(",");
            string[] FileName;
            FileName = FileNameTxt2.Split(dod2);
            int testint2 = 0;

            Security mySecurity = new Security();
            string indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

            /*
            string SQLtxt = string.Format(@"select AutoNo,NewsNo from NewsTitle where AutoNo={0}", indexTxt);
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);

            string NewsNoTxt = "";
            NewsNoTxt = MyDataTable.Rows[0]["NewsNo"].ToString();
            */
            string PageCodeTxt = "";
            PageCodeTxt = indexTxt;

            foreach (string m in FileName)
            {
                if (m == "")
                {
                    testint2 = testint2 + 1;
                }
                else
                {
                    testint2 = testint2 + 1;

                    //======================
                    //======================
                    //======================
                    CounterClass CounterTxt = new CounterClass();
                    string CounterNotxt2 = "";
                    string FileNameTxt = "";
                    FileClass FileClass = new FileClass();

                    String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
                    SqlConnection conn = new SqlConnection(rootWebConfigTxt);

                    string SQLtxt1 = "";
                    string SQLtxt2 = "";

                    switch (testint2)
                    {
                        case 1:
                            SQLtxt1 = "";
                            SQLtxt2 = "";

                            CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "F", "", "FileNo", 3, 8, "w");
                            FileNameTxt = CounterNotxt2;
                            string[] FileName_Txt1 = m.Split(Convert.ToChar("."));
                            string FileNameTxt31 = m.ToString();

                            FileClass.FileUpload2(FileUpload1, FileUpload1.FileName.ToString());

                            SQLtxt1 = string.Format(@" INSERT FileRecord (FileNo,FileName,Nu,Status,ModifyDate,EditUser) VALUES ('{0}','{1}',{2},{3},GETDATE(),'{4}') ", FileNameTxt, FileNameTxt31, 200, 1, Convert.ToString(ViewState["AccountID"]));
                            SQLtxt2 = string.Format(@" INSERT P_FileRelated (PageCode,FileNo,Status,CreateUser) VALUES ('{0}','{1}','{2}','{3}')", PageCodeTxt, FileNameTxt, 1, Convert.ToString(ViewState["AccountID"]));

                            break;

                        case 2:
                            SQLtxt1 = "";
                            SQLtxt2 = "";

                            CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "F", "", "FileNo", 3, 8, "w");
                            FileNameTxt = CounterNotxt2;
                            string[] FileName_Txt2 = m.Split(Convert.ToChar("."));
                            string FileNameTxt32 = m.ToString();

                            FileClass.FileUpload2(FileUpload2, FileUpload2.FileName.ToString());

                            SQLtxt1 = string.Format(@" INSERT FileRecord (FileNo,FileName,Nu,Status,ModifyDate,EditUser) VALUES ('{0}','{1}',{2},{3},GETDATE(),'{4}') ", FileNameTxt, FileNameTxt32, 200, 1, Convert.ToString(ViewState["AccountID"]));
                            SQLtxt2 = string.Format(@" INSERT P_FileRelated (PageCode,FileNo,Status,CreateUser) VALUES ('{0}','{1}','{2}','{3}')", PageCodeTxt, FileNameTxt, 1, Convert.ToString(ViewState["AccountID"]));

                            // Response.Write("<h3>" + testint2 + "," + m + "</h3>");
                            break;

                        case 3:
                            SQLtxt1 = "";
                            SQLtxt2 = "";

                            CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "F", "", "FileNo", 3, 8, "w");
                            FileNameTxt = CounterNotxt2;
                            string[] FileName_Txt3 = m.Split(Convert.ToChar("."));
                            string FileNameTxt33 = m.ToString();

                            FileClass.FileUpload2(FileUpload3, FileUpload3.FileName.ToString());

                            SQLtxt1 = string.Format(@" INSERT FileRecord (FileNo,FileName,Nu,Status,ModifyDate,EditUser) VALUES ('{0}','{1}',{2},{3},GETDATE(),'{4}') ", FileNameTxt, FileNameTxt33, 200, 1, Convert.ToString(ViewState["AccountID"]));
                            SQLtxt2 = string.Format(@" INSERT P_FileRelated (PageCode,FileNo,Status,CreateUser) VALUES ('{0}','{1}','{2}','{3}')", PageCodeTxt, FileNameTxt, 1, Convert.ToString(ViewState["AccountID"]));

                            // Response.Write("<h3>" + testint2 + "," + m + "</h3>");
                            break;

                        case 4:
                            SQLtxt1 = "";
                            SQLtxt2 = "";

                            CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "F", "", "FileNo", 3, 8, "w");
                            FileNameTxt = CounterNotxt2;
                            string[] FileName_Txt4 = m.Split(Convert.ToChar("."));
                            string FileNameTxt34 = m.ToString();

                            FileClass.FileUpload2(FileUpload4, FileUpload4.FileName.ToString());

                            SQLtxt1 = string.Format(@" INSERT FileRecord (FileNo,FileName,Nu,Status,ModifyDate,EditUser) VALUES ('{0}','{1}',{2},{3},GETDATE(),'{4}') ", FileNameTxt, FileNameTxt34, 200, 1, Convert.ToString(ViewState["AccountID"]));
                            SQLtxt2 = string.Format(@" INSERT P_FileRelated (PageCode,FileNo,Status,CreateUser) VALUES ('{0}','{1}','{2}','{3}')", PageCodeTxt, FileNameTxt, 1, Convert.ToString(ViewState["AccountID"]));

                            // Response.Write("<h3>" + testint2 + "," + m + "</h3>");
                            break;

                        case 5:
                            SQLtxt1 = "";
                            SQLtxt2 = "";

                            CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "F", "", "FileNo", 3, 8, "w");
                            FileNameTxt = CounterNotxt2;
                            string[] FileName_Txt5 = m.Split(Convert.ToChar("."));
                            string FileNameTxt35 = m.ToString();

                            FileClass.FileUpload2(FileUpload5, FileUpload5.FileName.ToString());

                            SQLtxt1 = string.Format(@" INSERT FileRecord (FileNo,FileName,Nu,Status,ModifyDate,EditUser) VALUES ('{0}','{1}',{2},{3},GETDATE(),'{4}') ", FileNameTxt, FileNameTxt35, 200, 1, Convert.ToString(ViewState["AccountID"]));
                            SQLtxt2 = string.Format(@" INSERT P_FileRelated (PageCode,FileNo,Status,CreateUser) VALUES ('{0}','{1}','{2}','{3}')", PageCodeTxt, FileNameTxt, 1, Convert.ToString(ViewState["AccountID"]));

                            // Response.Write("<h3>" + testint2 + "," + m + "</h3>");
                            break;

                        default:
                            break;
                    }

                    conn.Open();

                    SqlCommand Command = new SqlCommand(SQLtxt1, conn);
                    Command.ExecuteNonQuery();
                    SqlCommand Command2 = new SqlCommand(SQLtxt2, conn);
                    Command2.ExecuteNonQuery();

                    conn.Close();

                    SqlDataSource1_Load(SqlDataSource1, e);

                    //======================
                    //======================
                    //======================

                }
            }

            //===
        }


        //===========================================
    }

    public string FilePath(string FileName)
    {
        string UploadPath = "/upload/File/";
        return UploadPath + FileName;
    }


    protected void SqlDataSource1_Load(object sender, EventArgs e)
    {

        Security mySecurity = new Security();
        string indexTxt = "";
        string UploadPath = "/EasyGo/upload/File/";
        if (Request.QueryString["index"] != null || Request.QueryString["index"] != "")
        {

            indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

        }

        string Sql = string.Format(@" select FileRecord.AutoNo 'AutoNo','{0}'+FileRecord.FileName 'FilePath',FileRecord.* from P_FileRelated P_FileRelated
 Join PageFile PageFile on PageFile.PageCode=P_FileRelated.PageCode
 Join FileRecord FileRecord on FileRecord.FileNo=P_FileRelated.FileNo
 where PageFile.PageCode='{1}'", UploadPath, indexTxt);

        this.SqlDataSource1.SelectCommand = Sql;
        this.SqlDataSource1.SelectCommandType = SqlDataSourceCommandType.Text;

    }
}