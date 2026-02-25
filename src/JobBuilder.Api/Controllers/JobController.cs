using Azure;
using JobBuilder.Application.Interfaces;
using JobBuilder.Common.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace JobBuilder.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {
        private readonly IJobService _jobService;
        private readonly IRawPublisher _rawPublisher;
        private readonly IAppPublisher _appPublisher;

        public JobController(IJobService jobService, IRawPublisher rawPublisher, IAppPublisher appPublisher)
        {
            _jobService = jobService;
            _rawPublisher = rawPublisher;
            _appPublisher = appPublisher;
        }

        [HttpPost(nameof(TransformJob))]
        public async Task<ActionResult<Response<bool>>> TransformJob(JobServiceRequest request)
        {
            try
            {
                var (rawData, appData) = await _jobService.ProcessJobCreatedRequestAsync(request);

                await _rawPublisher.PublishAsync(rawData);
                await _appPublisher.PublishAsync(appData);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest();
            }

        }
    }
}
