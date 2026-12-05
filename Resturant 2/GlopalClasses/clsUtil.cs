using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resturant_2.GlopalClasses
{
    public class clsUtil
    {
        public static string GeneratedGUID()
        {
            Guid Newguid = Guid.NewGuid();
            return Newguid.ToString();
        }
        public static string ReplaceFileNameWithGUID(string SourceFile)
        {
            FileInfo fileInfo = new FileInfo(SourceFile);//للحصول على معلومات الصوره
            string Extension = fileInfo.Extension;//استخراج لاحقه السم
            return GeneratedGUID() + Extension;//دمج اللاحقه مع الاسم الفريد
        }
        public static bool GreateFolderIfDoesNotExist(string FolderPath)
        {
            if (!Directory.Exists(FolderPath))//التحقق مما إذا كان المجلد موجودًا بالفعل
            {
                try
                {
                    Directory.CreateDirectory(FolderPath);//انشاء الملف
                    return true;//ارجاع
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); return false; }//اذا لم يتم الانشاء

            }
            return true;
        }
        public static bool CopyImageToProjectImagesFolder(ref string SourceFile)
        {

            string DestinationFolder = AppDomain.CurrentDomain.BaseDirectory + @"ProjectImage\";// مسار تشغيل تطبيقي على الجهاز + اسم الملف اللي رح احفظ فيه الصور
            if (!GreateFolderIfDoesNotExist(DestinationFolder))//في حال عدم وجوده ننشئ الملف ونتحقق
            {
                return false;//اذا لم يتم انشاؤه نخرج
            }
            string DestinationFile=DestinationFolder+ReplaceFileNameWithGUID(SourceFile);//نضيف اسم الصوره الجديد الى المسار ليصبح كامل
            try
            {
                File.Copy(SourceFile, DestinationFile, true);//ننسخ الصوره القديمه الى العنوان الجديد
                return true;
            }
            catch (IOException iox)
            {
                MessageBox.Show(iox.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);//
                return false;
            }
            SourceFile = DestinationFile;//استبدال اسم الصوره بالاسم الجديد ليرجع في الريفرنس
            return true;
        }
    }
}
