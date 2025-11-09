using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// EventClass 的摘要描述
/// </summary>
public class EventClass
{
    public EventClass(string AccountName, string AccountNo, string PageName, string ActionTxt, string Iptxt)
	{
		//
		// TODO: 在此加入建構函式的程式碼
		//

        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);

        conn.Open();
        SqlCommand Command = new SqlCommand("INSERT EventRecord (AccountNo,AccountName,PageName,EventTxt,Iptxt) VALUES (@AccountNo,@AccountName,@PageName,@EventTxt,@Iptxt)", conn);
        Command.Parameters.Add("@AccountNo", SqlDbType.Int, 4, "AccountNo").Value = Convert.ToInt32(AccountNo);
        Command.Parameters.Add("@AccountName", SqlDbType.NVarChar, 30, "AccountName").Value = AccountName;
        Command.Parameters.Add("@PageName", SqlDbType.NVarChar, 50, "PageName").Value = PageName;
        Command.Parameters.Add("@EventTxt", SqlDbType.NVarChar, 150, "EventTxt").Value = ActionTxt;
        Command.Parameters.Add("@Iptxt", SqlDbType.NVarChar, 150, "Iptxt").Value = Iptxt;
        Command.ExecuteNonQuery();
        conn.Close();

	}

}