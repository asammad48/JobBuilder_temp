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
        public JobController(IJobService jobService)
        {
            _jobService = jobService;
        }

        [HttpPost(nameof(TransformJob))]
        public async Task<ActionResult<Response<bool>>> TransformJob(JobServiceRequest request)
        {
            try
            {
                await _jobService.ProcessJobCreatedRequestAsync(request);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest();
            }

        }
    }
}
