using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// SearchTableClass 的摘要描述
/// </summary>
public class SearchTableClass
{

    public DataTable myTableDate;

    public DataTable SearchTable(string InputString)
	{
		//
		// TODO: 在此加入建構函式的程式碼
		//
        if (InputString != "")
        {

        }
        else
        {
            InputString = " select * from Account where AutoNo='0'";
        }

       
            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);
            SqlDataAdapter da = new SqlDataAdapter(InputString, conn);

            DataSet myDataSet = new DataSet();

            DataTable myTable2 = new DataTable("SearchTable");
        try
        { 
            da.Fill(myTable2);
            myTableDate = myTable2;
        }

        finally {
            
            myTable2.Dispose();
            da.Dispose();
            conn.Dispose();
        }
        return myTableDate;
        
	}

    public Int32 getAutoNo(int indexNo,string InputString) 
    {
        SearchTableClass SearchTable = new SearchTableClass();
        DataTable myTable3 = SearchTable.SearchTable(InputString);

        return Convert.ToInt32(myTable3.Rows[indexNo]["AutoNo"].ToString());
    }

    public string getAutoNo2(int indexNo,string indexTxt, string InputString)
    {
        SearchTableClass SearchTable = new SearchTableClass();
        DataTable myTable3 = SearchTable.SearchTable(InputString);

        return Convert.ToString(myTable3.Rows[indexNo][indexTxt].ToString());
    }

}