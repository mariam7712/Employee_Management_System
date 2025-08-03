using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management_System.BL.DTOs;
using Employee_Management_System.DAL.Helpers;
using Employee_Management_System.DAL;
using Employee_Management_System.DAL.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Employee_Management_System.BL.SignatureService
{
    public class SignatureService : ISignatureService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SignatureService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task AddSignatureAsync(Guid employeeId, SignatureDto signatureDto)
        {
            var employee = await _unitOfWork.Employee.GetByIdAsync(employeeId);
            if (employee == null)
                throw new Exception("Employee not found.");

            // Check if the employee already has a signature
            if (employee.Signatures != null && employee.Signatures.Any())
                throw new Exception("Signature already exists for this employee.");

            // Create a new Signature object
            var signature = new Signature
            {
                SignaturePath = signatureDto.SignaturePath,
                SignatureType = signatureDto.SignatureType,
                EmployeeId = employeeId
            };

            // Add the signature to the database
            await _unitOfWork.Signature.AddAsync(signature);
            await _unitOfWork.CompleteAsync();
        }

    }

}
