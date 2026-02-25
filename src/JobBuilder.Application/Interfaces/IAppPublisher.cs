using JobBuilder.Common.DTOs;

namespace JobBuilder.Application.Interfaces;

public interface IAppPublisher
{
    Task PublishAsync(JobServiceRequest appData, CancellationToken cancellationToken = default);
}
