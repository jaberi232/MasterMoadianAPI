namespace MSI.Domain.Entities.Was
{
    public class SyncState
    {
        public int Id { get; set; }

        public string SyncName { get; set; }

        public DateTime? LastSyncDate { get; set; }

        public string LastSyncStatus { get; set; }

        public int? LastSyncCount { get; set; }

        public string LastError { get; set; }

        public int? LastRunDuration { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
