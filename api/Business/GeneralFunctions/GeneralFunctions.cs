using Core.Utilities.Messages;
using Core.Utilities.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.GeneralFunctions
{
    public static class GeneralFunctions
    {
        //private static IResult checkUserName(object nesne, string username)
        //{
        //    var user = _userService.GetByUserName(username);
        //    if (user != null)
        //    {
        //        return new ErrorResult("Bu mail adresi daha önce kullanılmış !");
        //    }
        //    return new SuccessResult();
        //}

        public static IResult checkFileSize(long imgsize)
        {
            decimal imgMbSize = imgsize / (1024m * 1024m);
            if (imgMbSize > 5)
            {
                return new ErrorResult(Messages.FileTooLarge);
            }
            return new SuccessResult();
        }

        public static IResult CheckIfImageExtensionsAllow(string filename)
        {
            var extension = (System.IO.Path.GetExtension(filename) ?? "").ToLowerInvariant();
            List<string> AllowFileExtensions = new List<string> { ".jpeg", ".jpg", ".gif", ".png" };
            if (!AllowFileExtensions.Contains(extension))
            {
                return new ErrorResult(Messages.ImageTypeNotAllowed);
            }
            return new SuccessResult();

        }

        public static string SlugLink(string data)
        {

            string[] EskiHarfler = new[] { "ğ", "ç", "ş", "ü", "ö", "ı", "Ğ", "Ç", "Ş", "Ü", "Ö", "İ", " ", ".", ",", "?", "!", "*", "+", "-", "%", "&", "'", "\"", "(", ")", "[", "]", "|", "/" };
            string[] YeniHarfler = new[] { "g", "c", "s", "u", "o", "i", "g", "c", "s", "u", "o", "i", "-", "-", "-", "-", "-", "-", "-", "-", "-", "-", "-", "-", "-", "-", "-", "-", "-", "-" };
            string txtMetin = data;

            for (int i = 0; i < EskiHarfler.Length; i++)
            {
                txtMetin = txtMetin.Replace(EskiHarfler[i], YeniHarfler[i]);

            }
            return txtMetin.ToLower();

        }

       
    
    }
}
