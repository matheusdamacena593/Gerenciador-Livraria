namespace Livraria.Communication.Responses
{
    public class ReturnResponse<T>
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public T Data { get; set; }
    }
}
