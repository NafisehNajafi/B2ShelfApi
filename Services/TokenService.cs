using B2ShelfApi.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Data;
using Dapper;
using System.Collections.Generic;
using System.Data.SqlClient;


namespace B2ShelfApi.Services
{
    public interface ITokenService
    {

        bool ConfirmOtp(AuthUsers authUser);

       // string GetUserInfo(AuthUsers authUser);

    }


    public class TokenService : ITokenService
    {
        private IConfiguration _config;

        public TokenService(IConfiguration Config)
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
        //public string GetUserInfo(AuthUsers authUser)
        //{
        //    try
        //    {
        //        using (IDbConnection con = Connection)
        //        {

        //            string sQuery = "[gnr].[getUserInfo]";
        //            con.Open();
        //            DynamicParameters param = new DynamicParameters();
        //            param.Add("@Username", authUser.Mobile);
        //            param.Add("@PassWord", authUser.ConfirmCode);

        //            var result = con.ExecuteScalar<string>(sQuery, param, commandType: CommandType.StoredProcedure);

        //            return result;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}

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