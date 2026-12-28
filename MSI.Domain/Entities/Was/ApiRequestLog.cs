namespace MSI.Domain.Entities.Was
{
    public class ApiRequestLog
    {
        public long Id { get; set; }

        public string Endpoint { get; set; }

        public string Method { get; set; }

        public DateTime? RequestTime { get; set; }

        public DateTime? ResponseTime { get; set; }

        public int? StatusCode { get; set; }

        public string ClientIP { get; set; }
    }
}
