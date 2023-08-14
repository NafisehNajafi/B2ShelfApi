using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace B2ShelfApi.RuleService
{
    public static class SMSClient
    {

        public static int GenerateRandomUniqueNumber()
        {
            Random rnd = new Random();

            int dice = rnd.Next(10000, 99999);   // creates a number between 1 and 6
            int realDice = dice;
            //TODO:check dice not exist in database 
            // while (!CheckDBDice(dice))
            // {
            //    realDice = dice;
            //  }

            return realDice;
        }


        //public static void Send()
        //{

        //    RestClient client = new RestClient("http://172.16.30.24:9090/api/sms");
        //    RestRequest request = new RestRequest("Default", Method.POST);
        //    request.AddJsonBody(
        //        new
        //        {
        //            recipient = "09125608740",
        //            text = "WEBSERVICE TEST IS OK!",
        //            key= "NLY7BTw6DdQ4gUU"
        //        }); //
        //    var response = client.Execute(request);
        //}

        public static string SendConfirmationCode(string Recipient, int code)
        {

            RestClient client = new RestClient("http://172.16.30.24:9090/api/sms");
            RestRequest request = new RestRequest("Default", Method.POST);
            request.AddJsonBody(
                new
                {
                    recipient = Recipient,
                    text = "به بی توو شلف " + (char)13 + "کد ورود:" + new String(' ', 1) + code.ToString(),
                    key = "NLY7BTw6DdQ4gUU"
                }); //
            var response = client.Execute(request);

            return response.StatusCode.ToString();
        }






    }

}
