using System.ComponentModel.DataAnnotations;

namespace ApexBiApi.Models
{
    public class SIMRecord
    {
        [Key]
        public int Id { get; set; }

        public int DataSetId { get; set; }

        public int? TenantId { get; set; }

        [Required]
        [StringLength(32)]
        public string MSISDN { get; set; } = string.Empty;

        [Required]
        public long MSISDN_Int { get; set; }

        [Required]
        public long MSISDN_Num { get; set; }

        [StringLength(32)]
        public string? IMEI { get; set; }

        [StringLength(64)]
        public string? SIMNumber { get; set; }

        public DateTime? AddedDate { get; set; }

        [StringLength(32)]
        public string? SIMStatus { get; set; }

        public bool? Locked { get; set; }

        public DateTime? LockDate { get; set; }

        [Required]
        public bool CanLock { get; set; }
    }

    public class DataSet
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime UploadedDateTime { get; set; }

        public List<SIMRecord> Records { get; set; } = new List<SIMRecord>();
    }
}
