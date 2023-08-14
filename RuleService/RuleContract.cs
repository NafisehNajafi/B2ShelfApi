using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Net.Sockets;
using System.Reflection;
using System.Threading.Tasks;
using B2ShelfApi.Models;
using B2ShelfApi;
using Castle.MicroKernel.Util;
using B2ShelfApi.Services;
using Dapper;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using static B2ShelfApi.Models.Public;

namespace B2ShelfApi.RuleService
{
    public static class RuleContract
    {
        public static IEnumerable<IDictionary> QueryEx(IDbConnection conn, string sql, object argSet = null)
        {
            var result = conn.Query(sql, argSet, null, true, null, commandType: CommandType.StoredProcedure) as IEnumerable<IDictionary<string, object>>;
            return result.Select(r => r.Distinct().ToDictionary(d => d.Key, d => d.Value));
        }

        static string connString = Startup.StaticConfig.GetConnectionString("DefaultConnection");

     


        public static bool IsValidPhone(string MobileNo)  //AuthUsers authUser
        {
            int result = 0;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[sms].[ControlValidPhone]";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", MobileNo);

                    result = con.ExecuteScalar<int>(sQuery, param, commandType: CommandType.StoredProcedure);


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result > 0;


        }

              
        public static bool SendConfirmationCode(string Mobile)
        {
            if (RuleContract.CouldSendConfirmation(Mobile))
            {
                int code = SMSClient.GenerateRandomUniqueNumber();

                SMSClient.SendConfirmationCode(Mobile, code);
                return RuleContract.UpdatePassword(Mobile, code);

            }
            else
            {

                return false;
            }

        }

        public static bool UpdatePassword(string MobileNo, int Password)  //AuthUsers authUser
        {
            int result = 0;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[sms].[UpdatePassword]";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", MobileNo);
                    param.Add("@Password", Password);



                    result = con.ExecuteScalar<int>(sQuery, param, commandType: CommandType.StoredProcedure);


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result > 0;

        }

        public static bool CouldSendConfirmation(string Mobile)
        {
            int result = 0;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[CheckReqCount]";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Phone", Mobile);

                    result = con.ExecuteScalar<int>(sQuery, param, commandType: CommandType.StoredProcedure);


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result > 0;

        }

        public static IEnumerable<IDictionary> GetProfileIDIC(string Mobile)
        {
            IEnumerable<IDictionary> r;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[GetCustData]";

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);

                    r = QueryEx(con, sQuery, param);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return r;

        }




      
        public static string GetConfig(string Key)
        {
            string r; ///= -1;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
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



    }

}

