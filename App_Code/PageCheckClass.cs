using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// PageCheckClass 的摘要描述
/// </summary>
public class PageCheckClass
{

    public DataTable myTableDate;

	public int PageCheck(string AccountName,string PagePathTxt)
	{
		//
		// TODO: 在此加入建構函式的程式碼
		//

        string InputString = "";
        int DataInt;

        InputString = string.Format(@" select * from Account Account 
join AAccountRelated AAccountRelated on AAccountRelated.AccountNo=Account.AutoNo 
join AccountGroups AccountGroups on AccountGroups.CodeTxt=AAccountRelated.GroupsCode 
join AuthorityRelated AuthorityRelated on AuthorityRelated.GroupsCode=AccountGroups.CodeTxt 
join PageOptions PageOptions on PageOptions.CodeTxt=AuthorityRelated.OptionsCode
join OPageRelated OPageRelated on OPageRelated.OptionsCode=AuthorityRelated.OptionsCode
join PageFile PageFile on PageFile.PageCode=OPageRelated.PageCode
where PageOptions.Status=1 and PageFile.Status=1 and Account.AccountName='{0}' and PageFile.PathTxt='{1}' ", AccountName, PagePathTxt);


        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        SqlDataAdapter da = new SqlDataAdapter(InputString, conn);

        DataSet myDataSet = new DataSet();

        DataTable myTable2 = new DataTable("SearchTable");
        da.Fill(myTable2);

        myTableDate = myTable2;

        DataInt = myTable2.Rows.Count;

        return DataInt;


	}
}