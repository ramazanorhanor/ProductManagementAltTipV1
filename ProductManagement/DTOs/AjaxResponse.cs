namespace ProductManagement.DTOs
{
    public class AjaxResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }

        public AjaxResponse()
        {
            Success = false;
            Message = string.Empty;
            Data = null;
        }

        public AjaxResponse(bool success, string message, object data = null)
        {
            Success = success;
            Message = message;
            Data = data;
        }
    }
}