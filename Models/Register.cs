using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace B2ShelfApi.Models
{
    public class Register
    {
        public string FName { get; set; }
        public string LName { get; set; }
        public string UserCode { get; set; }
        public int NationalCode { get; set; }
        public string? Mobile { get; set; }
        public string BirthDate { get; set; }
        public int agentCode { get; set; }
        public string BankAccountNo { get; set; }
        public string Filetype { get; set; }
        public byte[] DocFile { get; set; }
        public string Name { get; set; }

    }


    public class AuthUsers
    {
        [Required(ErrorMessage = "Username is required")]
        public string Mobile { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string ConfirmCode { get; set; }

    }



   
    public class DBFile
    {

        public string UserCode { get; set; }
        public string BirthDate { get; set; }
        public string NationalCode { get; set; }
        public string BankAccount { get; set; }
        public string NationalFile { get; set; }
        public string PicFile { get; set; }
       

    }

    public class ImageFile
    {

        
       
        public string Name { get; set; }
       
        public string FileType { get; set; }
        
        public byte[] DocFile { get; set; }

        public int  UserID { get; set; }
        

    }
}
