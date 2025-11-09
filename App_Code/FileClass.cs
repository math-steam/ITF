using System;
using System.Collections.Generic;
using System.Web;
using System.IO;
using System.Drawing.Imaging;
using System.Drawing;

/// <summary>
/// FileClass 的摘要描述
/// </summary>
public class FileClass
{
	public FileClass()
	{
		//
		// TODO: 在此加入建構函式的程式碼
		//
	}

    public void FileDelete(string FileName1)
    {

        bool fileAllow = true;

        //取得網站根目錄
        string path = HttpContext.Current.Request.MapPath("~/Upload/Photo/");

        string fileExtension = System.IO.Path.GetExtension(FileName1).ToLower();

        /*
        if (fileExtension == allowExtensions[i])
        {
            fileAllow = true;
        }
         */
        //===

        
        if (fileAllow)
        {
            try
            {
                //儲存照片
                if (File.Exists(path + FileName1))//檔案是否存在
                {
                    File.Delete(path + FileName1);//砍掉存在的檔案
                }


            }
            catch (Exception ex)
            {

            }
            //==
        }


    }

    public void FileDelete2(string FileName1)
    {

        bool fileAllow = true;

        //取得網站根目錄
        string path = HttpContext.Current.Request.MapPath("~/Upload/File/");

        string fileExtension = System.IO.Path.GetExtension(FileName1).ToLower();

        /*
        if (fileExtension == allowExtensions[i])
        {
            fileAllow = true;
        }
         */
        //===


        if (fileAllow)
        {
            try
            {
                //儲存照片
                if (File.Exists(path + FileName1))//檔案是否存在
                {
                    File.Delete(path + FileName1);//砍掉存在的檔案
                }


            }
            catch (Exception ex)
            {

            }
            //==
        }


    }


    public void FileUpload(System.Web.UI.WebControls.FileUpload myFileUpload, string FileName1)
    {
        bool fileAllow = false;
        string[] allowExtensions = { ".jpg", ".tif", ".doc", ".xml", ".pdf", ".docx" };

        //取得網站根目錄
        string path = HttpContext.Current.Request.MapPath("~/Upload/Photo/");

        string fileExtension = System.IO.Path.GetExtension(myFileUpload.FileName).ToLower();

        for (int i = 0; i < allowExtensions.Length; i++)
        {
            if (fileExtension == allowExtensions[i])
            {
                fileAllow = true;
            }
            //===
        }

        //允許上傳
        if (fileAllow)
        {
            try
            {
                //儲存照片
                if (File.Exists(path + FileName1))//檔案是否存在
                {
                    File.Delete(path + FileName1);//砍掉存在的檔案
                }


                myFileUpload.SaveAs(path + FileName1);

            }
            catch (Exception ex)
            {

            }
            //==
        }



    }
    //==

    public void FileUpload2(System.Web.UI.WebControls.FileUpload myFileUpload, string FileName1)
    {
        bool fileAllow = false;
        string[] allowExtensions = { ".xlsx", ".html", ".jpg", ".tif", ".doc", ".xml", ".pdf", ".docx" };

        //取得網站根目錄
        string path = HttpContext.Current.Request.MapPath("~/Upload/File/");

        string fileExtension = System.IO.Path.GetExtension(myFileUpload.FileName).ToLower();

        for (int i = 0; i < allowExtensions.Length; i++)
        {
            if (fileExtension == allowExtensions[i])
            {
                fileAllow = true;
            }
            //===
        }

        //允許上傳
        if (fileAllow)
        {
            try
            {
                //儲存照片
                if (File.Exists(path + FileName1))//檔案是否存在
                {
                    File.Delete(path + FileName1);//砍掉存在的檔案
                }


                myFileUpload.SaveAs(path + FileName1);

            }
            catch (Exception ex)
            {

            }
            //==
        }



    }
    //==


    public void fixPhoto(string PhotoPath, string PhotoMapPath, string FileNameTxt, Int16 maxWidth, Int16 maxHeight, Int16 NuType)
    {

        System.Drawing.Image image = System.Drawing.Image.FromFile(PhotoPath);

        ImageFormat thisFormat = image.RawFormat;
        //取得影像的格式

        int fixWidth = 0;
        int fixHeight = 0;
        //第一種縮圖用

        int maxPx = maxWidth;

        int maxPx_W = maxWidth;
        int maxPx_H = maxHeight;

        //宣告一個最大值

        if (image.Width > maxPx_W || image.Height > maxPx_H)
        //如果圖片的寬大於最大值或高大於最大值就往下執行
        {

            if (image.Width > maxPx_W)
            {
                fixWidth = maxPx_W;
                fixHeight = Convert.ToInt32((Convert.ToDouble(fixWidth) / Convert.ToDouble(image.Width)) * Convert.ToDouble(image.Height));
            }
            else
            {
                fixHeight = maxPx_H;
                fixWidth = Convert.ToInt32((Convert.ToDouble(fixHeight) / Convert.ToDouble(image.Height)) * Convert.ToDouble(image.Width));
            }


            /*
            if (image.Width >= image.Height)
            //圖片的寬大於圖片的高
           {
                fixWidth = maxPx;
                //設定修改後的圖寬
                fixHeight = Convert.ToInt32((Convert.ToDouble(fixWidth) / Convert.ToDouble(image.Width)) * Convert.ToDouble(image.Height));
                //設定修改後的圖高
            }
            else
            {
                fixHeight = maxPx;
                //設定修改後的圖高
                fixWidth = Convert.ToInt32((Convert.ToDouble(fixHeight) / Convert.ToDouble(image.Height)) * Convert.ToDouble(image.Width));
                //設定修改後的圖寬
            }
            */

        }
        else
        {
            //圖片沒有超過設定值，不執行縮圖

            fixHeight = image.Height;
            fixWidth = image.Width;

        }
        Bitmap imageOutput = new Bitmap(image, fixWidth, fixHeight);
        //輸出一個新圖(就是修改過的圖)
        string fixSaveName;
        if (NuType == 1)
        {
            fixSaveName = string.Concat(FileNameTxt + "s", ".jpg");
        }
        else
        {
            if (NuType == 3)
            {
                fixSaveName = string.Concat(FileNameTxt + "b", ".jpg");
            }
            else
            {
                fixSaveName = string.Concat(FileNameTxt + "m", ".jpg");
            }

        }

        //副檔名不應該這樣給，但因為此範例沒有讀取檔案的部份所以demo就直接給啦

        //==imageOutput.Save(string.Concat(PhotoMapPath, fixSaveName), thisFormat);
        imageOutput.Save(string.Concat(PhotoMapPath, fixSaveName), System.Drawing.Imaging.ImageFormat.Jpeg);
        //將修改過的圖存於設定的位子
        imageOutput.Dispose();
        //釋放記憶體
        image.Dispose();
        //釋放掉圖檔 
        //===
    }

    //==

}