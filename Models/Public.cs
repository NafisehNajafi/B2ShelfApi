namespace B2ShelfApi.Models
{
    public class Public
    {

        public class ResultMessage
        {

            public bool Success { get; set; }
            public string Message { get; set; }
            public int ResultCode { get; set; }
            public string Data { get; set; }

        }

        public class AuthOption
        {
            public string SecureKey { get; set; }
            public string Issuer { get; set; }
            public string Audience { get; set; }
            public int ExpiresInMinutes { get; set; }
        }
        public class PreviewKeyData
        {
            public string KeyName { get; set; }
            public string keyTitle { get; set; }
            public string keyData { get; set; }
        }

    }
}
