using JobBuilder.Common.DTOs;

namespace JobBuilder.Application.Interfaces;

public interface IJobService
{
    Task<(List<RawDataDto> RawData, JobServiceRequest AppData)> ProcessJobCreatedRequestAsync(JobServiceRequest request);
}