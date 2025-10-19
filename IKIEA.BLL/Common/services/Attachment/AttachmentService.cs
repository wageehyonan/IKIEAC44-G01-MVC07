using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace IKIEA.BLL.Common.services.Attachment
{
    public class AttachmentService : IAttachmentService
    {

        private List<string> FileTypes= new List<string>() { ".jpg", ".png", ".bmp", ".jpeg" };
        private int MaxSize = 2_000_000;
        public string UploadImage(IFormFile File, string FolderName)
      
        {
            string fileExtention = Path.GetExtension(File.FileName);
            
           if(!FileTypes.Contains(fileExtention))
            {
                throw new Exception("Invalid File Extention"); 
            }

           if(File.Length> MaxSize)
            {
                throw new Exception("Invalid File Size");
            }

           var folderpath=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot","files",FolderName);

            if (!Directory.Exists(folderpath)) 
            {
               Directory.CreateDirectory(folderpath);
            }

           var filename= ($"{Guid.NewGuid()}_{File.FileName}");

            var filepath= Path.Combine(folderpath,filename);

            using var  fs=new FileStream(filepath,FileMode.Create);
            File.CopyTo(fs);
            return filepath;
            fs.Close();
            
        }

        public bool DeleteImage(string FilePath)
        {
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
                return true;
            }
            return false;
        }
    }
}
