using System;
using System.Collections.Generic;
using System.Web;

/// <summary>
/// GetRandomClass 的摘要描述
/// </summary>
public class GetRandomClass
{
	public GetRandomClass()
	{
		//
		// TODO: 在此加入建構函式的程式碼
		//
	}
    public static string GetRandom(int length, int seed)
    {
        //
        // TODO: 在此加入建構函式的程式碼
        //
        try
        {
            Random r;
            if (seed.ToString() == "-1")
                r = new Random();
            else
                r = new Random(DateTime.Now.Millisecond + seed);
            string code = "";
            for (int i = 0; i < length; i++)
            {
                switch (r.Next(0, 3))
                {
                    case 0: code += r.Next(0, 10); break;
                    case 1: code += (char)r.Next(65, 91); break;
                    case 2: code += (char)r.Next(97, 122); break;

                }
            }
            return code;
        }
        catch (Exception e)
        {
            return null;
        }

        //==
    }
}