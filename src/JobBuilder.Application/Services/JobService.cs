using JobBuilder.Application.Interfaces;
using JobBuilder.Common.DTOs;

namespace JobBuilder.Application.Services;

public class JobService : IJobService
{
    public async Task ProcessJobCreatedRequestAsync(JobServiceRequest request)
    {
        var rawDataList = MapToRawDataList(request);
        var appJson = MapToAppJson(request);

        await Task.CompletedTask;
    }

    private List<RawDataDto> MapToRawDataList(JobServiceRequest request)
    {
        var result = new List<RawDataDto>();

        foreach (var task in request.Tasks)
        {
            result.Add(new RawDataDto
            {
                LigaId = task.SystemKeys.LigaId,
                OrderId = task.SystemKeys.SubscriptionId,
                Action = task.Actions.FirstOrDefault()?.Type ?? string.Empty,
                RecipientStreet = task.Address.Street,
                RecipientHouseNo = task.Address.Number,
                RecipientExt = task.Address.Litra,
                RecipientZipcode = task.Address.PostalCode,
                RecipientCity = task.Address.City,
                RecipientLatitude = task.Address.Location.Latitude.ToString(),
                RecipientLongitude = task.Address.Location.Longitude.ToString(),
                RecipientId = task.Recipient.Id,
                RecipientName = task.Recipient.Name,
                ProductId = task.Item.Id,
                ProductCode = task.Item.Code,
                ProductSort = task.Item.Name,
                ProductQuantity = task.Item.Quantity.ToString(),
                DeliveryInstruction = task.Item.AdditionalInfo,
                CalculatedSequence = task.Header.Sequence,
                SortKey = task.Header.Id,
                DistributonDate = request.Body.SystemKeys.Date,
                RoundsmenId = request.Body.Roundsmen.Id,
                RoundsmenName = request.Body.Roundsmen.Name,
                RoundsmenEmail = request.Body.Roundsmen.Email,
                DistributionAreaId = request.Body.DistributionArea.Id,
                DistributionAreaName = request.Body.DistributionArea.Name,
                RecipientCountry = string.Empty,
                DepoId = 0,
                DepoName = string.Empty,
                DepoStreet = string.Empty,
                DepoHouseNo = string.Empty,
                DepoHouseNoExt = string.Empty,
                DepoZipcode = string.Empty,
                DepoCity = string.Empty,
                DepoLatitude = string.Empty,
                DepoLongitude = string.Empty,
                DistrictNo = string.Empty,
                DistrictName = string.Empty,
                Transport = string.Empty,
                VariantCode = string.Empty,
                DeliveryCode = string.Empty,
                ScheduleCode = string.Empty,
                DeliveryReceipt = string.Empty,
                SegmentId = string.Empty,
                SegmentUuid = string.Empty,
                SegmentName = string.Empty,
                RowNo = 0,
                DomIdentifier = string.Empty,
                AddressId = 0,
                Bundle = string.Empty,
                DelivererUUID = string.Empty,
            });
        }

        return result;
    }

    private JobServiceRequest MapToAppJson(JobServiceRequest request)
    {
        return new JobServiceRequest
        {
            Header = new JobServiceHeader
            {
                Id = request.Header.Id,
                Type = request.Header.Type,
                SpId = request.Header.SpId
            },
            Body = new JobServiceBody
            {
                JobNumber = request.Body.JobNumber,
                Title = request.Body.Title,
                Status = request.Body.Status,
                SystemKeys = new JobSystemKeys
                {
                    JobType = request.Body.SystemKeys.JobType,
                    SortOrder = request.Body.SystemKeys.SortOrder,
                    Date = request.Body.SystemKeys.Date,
                    DiomNo = request.Body.SystemKeys.DiomNo,
                    JostNo = request.Body.SystemKeys.JostNo
                },
                OptionalData = new JobOptionalData
                {
                    Summaries = new JobSummaries
                    {
                        Subscriptions = request.Body.OptionalData.Summaries.Subscriptions,
                        Products = request.Body.OptionalData.Summaries.Products,
                        Labels = request.Body.OptionalData.Summaries.Labels,
                        Keys = request.Body.OptionalData.Summaries.Keys,
                        Homebox = request.Body.OptionalData.Summaries.Homebox,
                        Shop = request.Body.OptionalData.Summaries.Shop
                    },
                    Salary = request.Body.OptionalData.Salary.Select(s => new JobSalary
                    {
                        Sequence = s.Sequence,
                        Quantity = s.Quantity,
                        Amount = s.Amount,
                        Description = s.Description
                    }).ToList()
                },
                Roundsmen = new JobRoundsmen
                {
                    Id = request.Body.Roundsmen.Id,
                    Name = request.Body.Roundsmen.Name,
                    Email = request.Body.Roundsmen.Email
                },
                DistributionArea = new JobDistributionArea
                {
                    Id = request.Body.DistributionArea.Id,
                    Name = request.Body.DistributionArea.Name
                }
            },
            Tasks = request.Tasks.Select((task, index) => new JobTask
            {
                Header = new JobTaskHeader
                {
                    Id = task.Header.Id,
                    Sequence = task.Header.Sequence,
                    Status = task.Header.Status
                },
                Address = new JobTaskAddress
                {
                    Id = task.Address.Id,
                    Street = task.Address.Street,
                    Number = task.Address.Number,
                    Litra = task.Address.Litra,
                    Floor = task.Address.Floor,
                    Door = task.Address.Door,
                    PostalCode = task.Address.PostalCode,
                    City = task.Address.City,
                    Location = new JobLocation
                    {
                        Latitude = task.Address.Location.Latitude,
                        Longitude = task.Address.Location.Longitude
                    }
                },
                Recipient = new JobTaskRecipient
                {
                    Id = task.Recipient.Id,
                    Name = task.Recipient.Name
                },
                Item = new JobTaskItem
                {
                    Id = task.Item.Id,
                    Code = task.Item.Code,
                    Name = task.Item.Name,
                    Quantity = task.Item.Quantity,
                    AdditionalInfo = task.Item.AdditionalInfo
                },
                Actions = task.Actions.Select(a => new JobTaskAction
                {
                    Type = a.Type,
                    LocationType = a.LocationType,
                    PhotoRequired = a.PhotoRequired,
                    BarcodeRequired = a.BarcodeRequired,
                    SignatureRequired = a.SignatureRequired
                }).ToList(),
                SystemKeys = new JobTaskSystemKeys
                {
                    LigaId = task.SystemKeys.LigaId,
                    SubscriptionId = task.SystemKeys.SubscriptionId
                }
            }).ToList()
        };
    }
}