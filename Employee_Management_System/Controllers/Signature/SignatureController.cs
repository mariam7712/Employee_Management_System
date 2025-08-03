using Employee_Management_System.BL.DTOs;
using Employee_Management_System.BL.EmployeeService;
using Employee_Management_System.BL.SignatureService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System.Controllers.Signature
{
    [ApiController]
    [Route("api/[controller]")]
    public class SignatureController : ControllerBase
    {
        private readonly ISignatureService _signatureService;

        public SignatureController(ISignatureService signatureService)
        {
            _signatureService = signatureService;

        }

        [HttpPost("{employeeId}/signature")]
        public async Task<IActionResult> AddSignature(Guid employeeId, [FromBody] SignatureDto signatureDto)
        {
            try
            {
                await _signatureService.AddSignatureAsync(employeeId, signatureDto);
                return Ok("Signature added successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

}
