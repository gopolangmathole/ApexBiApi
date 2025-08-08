namespace ApexBiApi.DTOs
{
    public class SIMUploadRequestDto
    {
        public List<SIMRecordDto?> SIMs { get; set; } = new List<SIMRecordDto?>();
    }

    public class SIMRecordDto
    {
        public int? TenantId { get; set; }
        public string MSISDN { get; set; } = string.Empty;
        public long MSISDN_Int { get; set; }
        public long MSISDN_Num { get; set; }
        public string? IMEI { get; set; }
        public string? SIMNumber { get; set; }
        public DateTime? AddedDate { get; set; }
        public string? SIMStatus { get; set; }
        public bool? Locked { get; set; }
        public DateTime? LockDate { get; set; }
        public bool CanLock { get; set; }
    }

    public class DataSetInfoDto
    {
        public int Id { get; set; }
        public DateTime UploadedDateTime { get; set; }
    }

    public class DataSetMetricsDto
    {
        public int Id { get; set; }
        public int RowCount { get; set; }
        public string MostCommonAreaCode { get; set; } = string.Empty;
        public int CountContaining123 { get; set; }
    }
}
