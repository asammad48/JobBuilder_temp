using JobBuilder.Common.DTOs;

namespace JobBuilder.Application.Interfaces;

public interface IJobService
{
    Task ProcessJobCreatedRequestAsync(JobServiceRequest request);
}