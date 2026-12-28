namespace MSI.Domain.Entities.Was
{
    public class SyncLog
    {
        public long Id { get; set; }

        public string SyncName { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int? RecordsRead { get; set; }

        public int? RecordsInserted { get; set; }

        public int? RecordsUpdated { get; set; }

        public int? RecordsSkipped { get; set; }

        public string Status { get; set; }

        public string Message { get; set; }
    }
}
