using AutoMapper;
using Gimnasio.Api.Responses;
using Gimnasio.Core.DTOs;
using Gimnasio.Core.Entities;
using Gimnasio.Core.Interfaces;
using Gimnasio.Core.Services;
using Gimnasio.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
namespace Gimnasio.Api.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class SecurityController : ControllerBase
    {
        private readonly ISecurityService _securityService;
        private readonly IMapper _mapper;
        private readonly IPasswordService _passwordService;
    

        public SecurityController(ISecurityService securityService, 
            IMapper mapper, IPasswordService passwordService)
        {
            _securityService = securityService;
            _mapper = mapper;
            _passwordService = passwordService;
        }

        [HttpPost]
        public async Task<IActionResult> Post(SecurityDto securityDto)
        {
            var security = _mapper.Map<Security>(securityDto);

            security.Password = _passwordService.Hash(securityDto.Password);

            await _securityService.RegisterUser(security);

            securityDto = _mapper.Map<SecurityDto>(security);
            var response = new ApiResponse<SecurityDto>(securityDto);
            return Ok(response);
        }
    }

}