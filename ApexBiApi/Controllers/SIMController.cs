using ApexBiApi.DTOs;
using ApexBiApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using ApexBiApi.Utilities;

namespace ApexBiApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SimDataController : ControllerBase
    {
        private readonly ISIMService _simService;
        private readonly ILogger<SimDataController> _logger;

        public SimDataController(ISIMService simService, ILogger<SimDataController> logger)
        {
            _simService = simService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> UploadSIMData([FromBody] JsonElement requestBody)
        {
            try
            {
                var jsonString = requestBody.ToString();

                // Try to clean and parse the JSON
                if (!JsonCleanupUtility.TryCleanAndParse<SIMUploadRequestDto>(jsonString, out var request))
                {
                    return StatusCode(405, "Invalid input supplied - unable to parse JSON format");
                }

                if (request == null || request.SIMs == null || !request.SIMs.Any())
                {
                    return StatusCode(405, "Invalid input supplied - no SIM data provided");
                }

                // Filter out null records that might come from malformed JSON
                var validRecords = request.SIMs.Where(record => record != null).Cast<SIMRecordDto>().ToList();

                if (!validRecords.Any())
                {
                    return StatusCode(405, "Invalid input supplied - no valid SIM records found");
                }

                // Validate all records
                var invalidRecords = validRecords.Where(r => !_simService.ValidateRecord(r)).ToList();
                if (invalidRecords.Any())
                {
                    var errorDetails = invalidRecords.Take(3).Select(number =>
                        $"MSISDN: {number?.MSISDN ?? "null"} - validation failed").ToList();
                    _logger.LogWarning($"Found {invalidRecords.Count} invalid records. Examples: {string.Join(", ", errorDetails)}");
                    return StatusCode(405, $"Invalid input supplied - {invalidRecords.Count} records failed validation");
                }

                var dataSetId = await _simService.UploadSIMDataAsync(validRecords);

                _logger.LogInformation($"Successfully uploaded {validRecords.Count} records to dataset {dataSetId} (filtered from {request.SIMs.Count} total)");

                return Ok(new
                {
                    Message = "Data uploaded successfully",
                    DataSetId = dataSetId,
                    RecordsProcessed = validRecords.Count,
                    TotalRecordsReceived = request.SIMs.Count
                });
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "JSON parsing error");
                return StatusCode(405, $"Invalid input supplied - JSON format error: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading SIM data");
                return StatusCode(405, "An exception occurred while processing the data");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDataSets()
        {
            try
            {
                var dataSets = await _simService.GetDataSetsAsync();
                return Ok(dataSets);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving datasets");
                return StatusCode(405, "An exception occurred while retrieving data");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDataSetMetrics(int id)
        {
            try
            {
                var metrics = await _simService.GetDataSetMetricsAsync(id);

                if (metrics == null)
                {
                    return BadRequest("Invalid id supplied");
                }

                return Ok(metrics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving metrics for dataset {id}");
                return StatusCode(405, "An exception occurred while retrieving metrics");
            }
        }
    }
}