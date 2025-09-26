namespace Stara.InsightsPlatform.Application.Models.Result
{
    public class ResultViewModel
    {
        public ResultViewModel(bool isSucess = true, string message = "", int statusCode = 200)
        {
            IsSucess = isSucess;
            Message = message;
            StatusCode = statusCode;
        }

        public bool IsSucess { get; private set; }
        public string Message { get; private set; }
        public int StatusCode { get; private set; }


        public static ResultViewModel Sucess(string message = "", int statusCode = 200)
            => new(true, message, statusCode);

        public static ResultViewModel Error(string message, int statusCode = 400)
            => new(false, message, statusCode);
    }

    public class ResultViewModel<T> : ResultViewModel
    {
        public ResultViewModel(T? data, bool isSucess = true, string message = "", int statusCode = 200)
            : base(isSucess, message, statusCode)
        {
            Data = data;
        }

        public T? Data { get; private set; }

        public static ResultViewModel<T> Sucess(T data, int statusCode = 200)
            => new(data, true, string.Empty, statusCode);

        public static ResultViewModel<T> Sucess(T data, string message, int statusCode = 200)
            => new(data, true, message, statusCode);


        public static ResultViewModel<T> Error(string message, int statusCode = 400)
            => new(default, false, message, statusCode);
    }
}