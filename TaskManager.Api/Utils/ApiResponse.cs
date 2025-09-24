
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TaskManager.Api.Utils

{
    public class ApiResponse<T>
    {
        public T Data { get; set; }
        public bool Successful { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }

        public ApiResponse(T data, bool successful = true, string code = "200", string message = "Success")
        {
            Data = data;
            Successful = successful;
            Code = code;
            Message = message;
        }

    }
}
