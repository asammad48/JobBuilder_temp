using JobBuilder.Common.DTOs;

namespace JobBuilder.Application.Interfaces;

public interface IRawPublisher
{
    Task PublishAsync(List<RawDataDto> rawDataList, CancellationToken cancellationToken = default);
}
