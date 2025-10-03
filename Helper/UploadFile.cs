using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Diagnostics;
using System.IO;
using System.Drawing;


namespace Jmcareadmin.Helper
{
    public class UploadFile
    {

        public void create_tmp_img(
            string base64string,
            string path,
            string imgname,
            string id_detail_dokumen)
        {
            string SaveImagePath = string.Empty;
            SaveImagePath = System.Configuration.ConfigurationManager.AppSettings.Get("folderuploaddebitur");

            string new_path = SaveImagePath + path;
            //Ensure That WE have the right path and Directory  
            if (!Directory.Exists(new_path))
            {
                //If Directory Not Exists Then Create a Directory  
                Directory.CreateDirectory(new_path);
            }
            byte[] imageBytes = Convert.FromBase64String(base64string.ToString());
            string ImagePathWithImageName = new_path + imgname.ToString();
            File.WriteAllBytes(ImagePathWithImageName, imageBytes);
        }


        public string GetFileExtension(string base64String)
        {
            var data = base64String.Substring(0, 5);

            switch (data.ToUpper())
            {
                case "IVBOR":
                    return "png";
                case "/9J/4":
                    return "jpg";
                case "AAAAF":
                    return "mp4";
                case "JVBER":
                    return "pdf";
                case "AAABA":
                    return "ico";
                case "UMFYI":
                    return "rar";
                case "E1XYD":
                    return "rtf";
                case "U1PKC":
                    return "txt";
                case "MQOWM":
                case "77U/M":
                    return "srt";
                default:
                    return string.Empty;
            }
        }
        public void delete_file(string fileName)
        {
            string SaveImagePath = System.Configuration.ConfigurationManager.AppSettings.Get("folderuploaddebitur");
            if (File.Exists(Path.Combine(SaveImagePath, fileName)))
            {
                Debug.Print("delete path " + SaveImagePath + fileName);
                File.Delete(Path.Combine(SaveImagePath, fileName));
            }
            else
            {
                Debug.Print("delete path " + SaveImagePath + fileName);
                Debug.Print("File tidak ditemukan!");
            }
        }

        public void generateImageFromBase64(string base64File, string fileName, string watermark)
        {

            var folderTemp = HttpContext.Current.Server.MapPath("Temp/");
            var stream = new MemoryStream(Convert.FromBase64String(base64File));
            Image image = Image.FromStream(stream);
            Graphics ig = Graphics.FromImage(image);
            Font font = new Font("Verdana", image.Height / 20);
            StringFormat stringFormat = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Near
            };
            SizeF size;

            ig.TranslateTransform(image.Width / 2, image.Height / 2);
            ig.RotateTransform(-45);
            ig.TranslateTransform(-image.Width / 2, -image.Height / 2);
            size = ig.MeasureString(watermark, font);

            ig.DrawString(watermark, font, new SolidBrush(Color.Red), new PointF((image.Width - size.Width) / 2, (image.Height - size.Height) / 2), stringFormat);

            //File.WriteAllBytes(folderTemp + fileName, Convert.FromBase64String(image));
            string SaveImagePath = System.Configuration.ConfigurationManager.AppSettings.Get("folderuploaddebitur");
            if (File.Exists(SaveImagePath + fileName))
            {
                File.Delete(SaveImagePath + fileName);
            }
            image.Save(SaveImagePath + fileName);
            Debug.Print("Sukses image....");
            //File.Copy(folderTemp + fileName, SaveImagePath + fileName);
        }

        public double getFileSize(String base64String)
        {
            double stringLength = base64String.Length;
            var sizeInBytes = 4 * Math.Ceiling((stringLength / 3)) * 0.5624896334383812;
            var sizeInKb = sizeInBytes / 1000;
            return sizeInKb + 5;
        }

        public void generateImageFromBase64(string base64File, string fileName)
        {

            var folderTemp = HttpContext.Current.Server.MapPath("Temp/");
            var stream = new MemoryStream(Convert.FromBase64String(base64File));
            Image image = Image.FromStream(stream);
            Graphics ig = Graphics.FromImage(image);
            Font font = new Font("Verdana", image.Height / 20);
            StringFormat stringFormat = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Near
            };


            ig.TranslateTransform(image.Width / 2, image.Height / 2);
            ig.RotateTransform(-45);
            ig.TranslateTransform(-image.Width / 2, -image.Height / 2);

            //File.WriteAllBytes(folderTemp + fileName, Convert.FromBase64String(image));
            string SaveImagePath = System.Configuration.ConfigurationManager.AppSettings.Get("folderuploaddebitur");
            if (File.Exists(SaveImagePath + fileName))
            {
                File.Delete(SaveImagePath + fileName);
            }
            image.Save(SaveImagePath + fileName);
            Debug.Print("Sukses image....");
            //File.Copy(folderTemp + fileName, SaveImagePath + fileName);
        }

        //public void generatePDFFromBase64(List<string> base64Files, string fileName, string watermark)
        //{
        //    var folderTemp = HttpContext.Current.Server.MapPath("Temp/");
        //    var namaFileGambar = "";
        //    XGraphics gfx;
        //    XBrush brush;
        //    XStringFormat format;
        //    XSize size;
        //    XImage gambar;
        //    XFont fontTitle = new XFont("Verdana", 20, XFontStyle.Bold);
        //    PdfDocument document = new PdfDocument();
        //    PdfPage page;

        //    foreach (string base64File in base64Files)
        //    {

        //        var stream = new MemoryStream(Convert.FromBase64String(base64File));

        //        page = document.AddPage();
        //        gfx = XGraphics.FromPdfPage(page);
        //        gambar = XImage.FromStream(stream);
        //        var lebar = page.Width - 40;
        //        var tinggi = page.Height - 40;
        //        gfx.DrawImage(gambar, 20, 20, lebar, tinggi);

        //        //jika ada watermark, gambar watermark
        //        if (watermark.Length > 0 || watermark != "")
        //        {
        //            size = gfx.MeasureString(watermark, fontTitle);
        //            gfx.TranslateTransform(page.Width / 2, page.Height / 2);
        //            gfx.RotateTransform(-Math.Atan(page.Height / page.Width) * 180 / Math.PI);
        //            gfx.TranslateTransform(-page.Width / 2, -page.Height / 2);

        //            format = new XStringFormat
        //            {
        //                Alignment = XStringAlignment.Near,
        //                LineAlignment = XLineAlignment.Near
        //            };
        //            brush = new XSolidBrush(XColor.FromArgb(128, 255, 0, 0));
        //            gfx.DrawString(watermark, fontTitle, brush,
        //                new XPoint((page.Width - size.Width) / 2, (page.Height - size.Height) / 2),
        //                format);
        //        }
        //    }
        //    //simpan dokumen
        //    document.Save(folderTemp + fileName);
        //    string SaveImagePath = System.Configuration.ConfigurationManager.AppSettings.Get("folderuploaddebitur");
        //    if (File.Exists(SaveImagePath + fileName))
        //    {
        //        File.Delete(SaveImagePath + fileName);
        //    }
        //    File.Copy(folderTemp + fileName, SaveImagePath + fileName);
        //}
    }
}