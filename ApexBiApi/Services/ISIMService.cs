using ApexBiApi.DTOs;

namespace ApexBiApi.Services
{
    public interface ISIMService
    {
        Task<int> UploadSIMDataAsync(List<SIMRecordDto> records);
        Task<List<DataSetInfoDto>> GetDataSetsAsync();
        Task<DataSetMetricsDto?> GetDataSetMetricsAsync(int id);
        bool ValidateRecord(SIMRecordDto record);
    }
}
