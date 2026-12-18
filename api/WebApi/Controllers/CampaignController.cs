
using Business.Abstract;
using DataAccess.DTO.Campaign;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    public class CampaignController : Controller
    {
        private readonly ICampaignService _campaignService;
        public CampaignController(ICampaignService campaignService)
        {

            _campaignService = campaignService;
        }

        [HttpGet("campaign-get")]
        public IActionResult Get(string domain,string lang)
        {
            var result = _campaignService.Get(domain,lang);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }
        [HttpGet("campaign-admin-get")]
        public IActionResult AdminGet(string domain)
        {
            var result = _campaignService.AdminGet(domain);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }
        [HttpPost("campaign-admin-create")]
        //[Authorize]
        public IActionResult CampaignAdminCreate([FromForm] DTOAdminCampaignCreate model)
        {
            var result = _campaignService.CampaignAdminCreate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPut("campaign-admin-update")]
        //[Authorize]
        public IActionResult CampaignAdminUpdate([FromForm] DTOAdminCampaignUpdate model)
        {
            var result = _campaignService.CampaignAdminUpdate(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpDelete("campaign-admin-remove")]
        //[Authorize]
        public IActionResult CampaignAdminRemove([FromBody] DTOCampaignRemove model)
        {
            var result = _campaignService.CampaignRemove(model);
            if (result.Success)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
    }
}
