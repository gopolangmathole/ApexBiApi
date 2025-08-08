using Microsoft.EntityFrameworkCore;
using ApexBiApi.Data;
using ApexBiApi.DTOs;
using ApexBiApi.Models;
using System.Text.RegularExpressions;

namespace ApexBiApi.Services
{
    public class SIMService : ISIMService
    {
        private readonly SIMContext _context;

        public SIMService(SIMContext context)
        {
            _context = context;
        }

        public async Task<int> UploadSIMDataAsync(List<SIMRecordDto> records)
        {
            var dataSet = new DataSet
            {
                UploadedDateTime = DateTime.UtcNow
            };

            _context.DataSets.Add(dataSet);
            await _context.SaveChangesAsync();

            var simRecords = records.Select(dto => new SIMRecord
            {
                DataSetId = dataSet.Id,
                TenantId = dto.TenantId,
                MSISDN = dto.MSISDN,
                MSISDN_Int = dto.MSISDN_Int,
                MSISDN_Num = dto.MSISDN_Num,
                IMEI = dto.IMEI,
                SIMNumber = dto.SIMNumber,
                AddedDate = dto.AddedDate,
                SIMStatus = dto.SIMStatus,
                Locked = dto.Locked,
                LockDate = dto.LockDate,
                CanLock = dto.CanLock
            }).ToList();

            _context.SIMRecords.AddRange(simRecords);
            await _context.SaveChangesAsync();

            return dataSet.Id;
        }

        public async Task<List<DataSetInfoDto>> GetDataSetsAsync()
        {
            return await _context.DataSets
                .Select(ds => new DataSetInfoDto
                {
                    Id = ds.Id,
                    UploadedDateTime = ds.UploadedDateTime
                })
                .OrderByDescending(ds => ds.UploadedDateTime)
                .ToListAsync();
        }

        public async Task<DataSetMetricsDto?> GetDataSetMetricsAsync(int id)
        {
            var dataSet = await _context.DataSets.FindAsync(id);
            if (dataSet == null)
                return null;

            var records = await _context.SIMRecords
                .Where(r => r.DataSetId == id)
                .ToListAsync();

            var rowCount = records.Count;

            var areaCodes = records
                .Select(r => ExtractAreaCode(r.MSISDN))
                .Where(ac => !string.IsNullOrEmpty(ac))
                .GroupBy(ac => ac)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            var mostCommonAreaCode = areaCodes?.Key ?? "";

            var countContaining123 = records
                .Count(r => r.MSISDN.Contains("123"));

            return new DataSetMetricsDto
            {
                Id = id,
                RowCount = rowCount,
                MostCommonAreaCode = mostCommonAreaCode,
                CountContaining123 = countContaining123
            };
        }

        public bool ValidateRecord(SIMRecordDto record)
        {
            
            if (string.IsNullOrWhiteSpace(record.MSISDN))
                return false;

            if (record.MSISDN.Length > 32)
                return false;

            if (!string.IsNullOrEmpty(record.IMEI) && record.IMEI.Length > 32)
                return false;

            if (!string.IsNullOrEmpty(record.SIMNumber) && record.SIMNumber.Length > 64)
                return false;

            if (!string.IsNullOrEmpty(record.SIMStatus) && record.SIMStatus.Length > 32)
                return false;

            if (!IsNumericString(record.MSISDN))
                return false;


            return true;
        }

        private string ExtractAreaCode(string msisdn)
        {
            
            var digits = Regex.Replace(msisdn, @"\D", "");

            if (digits.StartsWith("0") && digits.Length >= 4)
            {
                return digits.Substring(1, 2);
            }
            else if (digits.StartsWith("27") && digits.Length >= 5)
            {
                return digits.Substring(2, 2);
            }
            else if (digits.Length >= 3)
            {
                return digits.Substring(0, 3);
            }

            return "";
        }

        private bool IsNumericString(string input)
        {
            return !string.IsNullOrEmpty(input) && input.All(char.IsDigit);
        }
    }
}
