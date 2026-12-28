namespace MSI.Domain.Entities.Was
{
    public class SyncError
    {
        public long Id { get; set; }

        public string SyncName { get; set; }

        public string EntityId { get; set; }

        public string ErrorMessage { get; set; }

        public string StackTrace { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
