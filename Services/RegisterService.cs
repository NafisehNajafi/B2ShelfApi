using B2ShelfApi.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Data;
using Dapper;
using System.Collections.Generic;
using System.Data.SqlClient;
using Swashbuckle.AspNetCore.SwaggerGen;
using static B2ShelfApi.Models.Public;
using Microsoft.AspNetCore.Identity;

namespace B2ShelfApi.Services
{
    public interface IRegisterService
    {
      string  GetAgentCode(int AgentCode);
      string InsertUserInfo(string FirstName, string LastName, string Mobile, int AgentCode);
        ResultMessage UpdateUserInfo(string UserInfo);
       int SaveFileToDB(ImageFile file);
     string GetConfig(string Key);
        bool ConfirmOtp(AuthUsers authUser);


    }
     public class RegisterService : IRegisterService

    {
        private IConfiguration _config;

        public RegisterService(IConfiguration Config)
        {

            _config = Config;
        }

        public IDbConnection Connection
        {
            get
            {
                return new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            }
        }



        public string GetAgentCode(int agentCode)
        {
            try
            {
                using (IDbConnection con = Connection)
                {

                    string sQuery = "[gnr].[GetAgentCode]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@AgentCode", agentCode);
                   

                    var result = con.ExecuteScalar<string>(sQuery, param, commandType: CommandType.StoredProcedure);

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public string InsertUserInfo(string FirstName,string LastName,string Mobile, int AgentCode)
        {
            try
            {
                using (IDbConnection con = Connection)
                {

                    string sQuery = "[mcd].[InsUserInfo]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();

                    param.Add("@FirstName", FirstName);
                    param.Add("@LastName", LastName);
                    param.Add("@Mobile", Mobile);
                    param.Add("@AgentCode", AgentCode);


                    var result = con.ExecuteScalar<string>(sQuery, param, commandType: CommandType.StoredProcedure);

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public  ResultMessage UpdateUserInfo(string UserInfo  )//string UserCode, string BirthDate,string NationalCode,string BankAccount,string NationalFile,string PicFile)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();

            try
            {
                using (IDbConnection con = Connection)
                {

                    string sQuery = "[mcd].[UpdateUserInfo]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();

                    param.Add("@UserInfo", UserInfo);

                    //param.Add("@UserCode", UserCode);
                    //param.Add("@BirthDate", BirthDate);
                    //param.Add("@NationalCode", NationalCode);
                    //param.Add("@BankAccount", BankAccount);
                    //param.Add("@NationalFile", NationalFile,DbType.Binary);
                    //param.Add("@PicFile", PicFile, DbType.Binary);

                    r = (int)con.ExecuteScalar(sQuery, param, commandType: CommandType.StoredProcedure);

                 
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0) result.Success = true;
            }


            return result;
        }

 

        public int SaveFileToDB(ImageFile file)
        {
            int r = 0;
            try
            {
                using (IDbConnection con = Connection)
                {

                    string sQuery = "[mcd].[InsertDBFile]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Name", file.Name);
                    param.Add("@FileType", file.FileType);
                    param.Add("@DataFile", file.DocFile, DbType.Binary);
                    param.Add("@UserId", file.UserID);

                    r = (int)con.ExecuteScalar(sQuery, param, commandType: CommandType.StoredProcedure);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return r;
        }

        public  string GetConfig(string Key)
        {
            string r; ///= -1;
            try
            {
                using (IDbConnection con = Connection)
                {

                    string sQuery = "SELECT KEYVALUE FROM GNR.TBLCONFIG WHERE KEYNAME=@KeyName";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@KeyName", Key);


                    r = con.ExecuteScalar<string>(sQuery, param, commandType: CommandType.Text);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return r;

        }

        public bool ConfirmOtp(AuthUsers authUser)
        {
            try
            {
                using (IDbConnection con = Connection)
                {

                    string sQuery = "[mcd].[ConfirmOtp]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Username", authUser.Mobile);
                    param.Add("@OTP", authUser.ConfirmCode);

                    var result = con.ExecuteScalar<Boolean>(sQuery, param, commandType: CommandType.StoredProcedure);

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

    }

}

