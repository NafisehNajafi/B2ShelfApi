using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using B2ShelfApi.Models;
using B2ShelfApi.Services;
using System.Text.Json;
using Swashbuckle.AspNetCore.SwaggerGen;
using static B2ShelfApi.Models.Public;
using B2ShelfApi.RuleService;

namespace B2ShelfApi.Controller
{


    [ApiController]
    [Route("/api/[controller]")]
    public class RegisterController : ControllerBase
    {
         private IRegisterService _Register;
        

        public RegisterController(IRegisterService RegisterService)

        {
            _Register = RegisterService;

        }


        [HttpGet("get-agentCode/{AgentCode}", Name = "GetAgentCode")]
        public IActionResult GetAgentCode(int AgentCode)
        {
            try
            {
                // string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                var ConfirmCode = _Register.GetAgentCode(AgentCode);

               // return ConfirmCode;
               // return Content(JsonSerializer.Serialize(ConfirmCode));

                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "کد معرف مورد تائید میباشد.", ResultCode = 200 }));

            }
            catch (Exception ex)
            {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "کد معرف مورد تائید نمیباشد.", ResultCode = -30 }));
            }
        }

        [HttpPost("Ins-UserInfo/{FirstName}/{LastName}/{Mobile}/{AgentCode}", Name = "InsUserInfo")]
        public string InsUserInfo(string FirstName,string LastName,string Mobile, int AgentCode)
        {
            try
            {
                // string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                var UserCode = _Register.InsertUserInfo(FirstName, LastName, Mobile, AgentCode);


                return UserCode;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        
        [HttpPost("Update-UserInfo", Name = "UpdUserInfo")]
        public IActionResult UpdUserInfo ([FromBody] IEnumerable<DBFile> file )
         {

            JsonSerializerOptions jso = new JsonSerializerOptions();
            jso.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
            ResultMessage r = _Register.UpdateUserInfo(JsonSerializer.Serialize(file, jso));
            
            if (r.Success)
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "ثبت نام با موفقیت انجام شد.", ResultCode = 10 }));
            else
              //  return Content(JsonSerializer.Serialize(r));
              return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "خطا در ثبت اطلاعات", ResultCode = -10 }));

        }


        [HttpPost("upload-docFile", Name = "UploadDocFile")]
        public IActionResult UploadFile([FromForm(Name = "formFile")] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "فایل معتبر نمی باشد", ResultCode = 10 }));

            // string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;


            //Getting FileName
            var fileName = Path.GetFileName(file.FileName);
            //Getting file Extension
            var fileExtension = Path.GetExtension(fileName);
            // concatenating  FileName + FileExtension
            var newFileName = String.Concat(Convert.ToString(Guid.NewGuid()), fileExtension);

            ImageFile objfile = new ImageFile()
            {
                Name = newFileName,
                FileType = fileExtension,


            };

            using (var target = new MemoryStream())
            {
                file.CopyTo(target);
                objfile.DocFile = target.ToArray();
            }

            int uniqueFileID = _Register.SaveFileToDB(objfile);

            if (uniqueFileID > 0) // && DataIntract.SetProfile(mobile, "DocPath", uniqueFileID.ToString(), 12).Success)
            {

                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = file.Length.ToString(), ResultCode = uniqueFileID }));
            }
            else
            {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "خطا در بارگزاری فایل", ResultCode = -1 }));
            }


        }


        [HttpPost("Send-Otp", Name = "SendOTP")]
               public IActionResult Post(string mobile)
            {

                if (int.Parse(_Register.GetConfig("TestMode")) == 0)
                {
                    if (RuleContract.SendConfirmationCode(mobile.Trim()))
                    //if (true==true)
                    {

                        return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "کد ورود ارسال شد.", ResultCode = 10 }));
                    }
                    else
                    {
                        return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "امکان ارسال پیامک وجود ندارد.", ResultCode = -10 }));
                    }
                }
                else
                {
                    return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "کد ورود ارسال شد.", ResultCode = 10 }));
                }
            }




    [HttpPost("Confirm-Otp", Name = "ConfirmOTP")]
    public IActionResult ConfirmOtp ([FromBody] AuthUsers user)
        {

        if (_Register.ConfirmOtp(user))
        {
                //if (RuleContract.SendConfirmationCode(mobile.Trim()))
                ////if (true==true)
                //{

                //    return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "کد ورود ارسال شد.", ResultCode = 10 }));
                //}
                //else
                //{
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "کد ورود صحیح میباشد.", ResultCode = -30 }));
                //}
            }
        else
        {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "کد ورود یا شماره همراه شما نادرست است.", ResultCode = -30 }));
            }
    }



}
}
