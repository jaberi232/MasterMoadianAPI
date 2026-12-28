namespace MSI.Domain.Entities.Was
{
    public class SyncLock
    {
        public string SyncName { get; set; }

        public bool IsLocked { get; set; }

        public DateTime? LockedAt { get; set; }

        public string LockedBy { get; set; }
    }
}
