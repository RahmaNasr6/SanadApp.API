using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.BLL.Interfaces;
using Sanad.BLL.Services;
using Sanad.Core.DTOs;
using Sanad.Core.Entities;
using System.Security.Claims;

namespace SanadApp.API.Controllers
{
    [ApiController]
    [Route("api/medications")]
    [Authorize]
    public class MedicineController : ControllerBase
    {
        private readonly IMedicineService _medicineService;

        public MedicineController(IMedicineService medicineService)
        {
            _medicineService = medicineService;
        }


        [HttpPost]
        public async Task<IActionResult> AddMedicine(
     AddMedicineDto dto)
        {
            var result = await _medicineService
                .AddMedicineAsync(dto);

            return Ok(new
            {
                statusCode = 200,
                message = "تمت العملية بنجاح",
                data = result,
                isSuccess = true,
                errors = (object?)null
            });
        }


        [HttpGet]
        public async Task<IActionResult> GetMedicines()
        {
            var result = await _medicineService
                .GetMedicinesAsync();

            return Ok(new
            {
                statusCode = 200,
                message = "تمت العملية بنجاح",
                data = result,
                isSuccess = true,
                errors = (object?)null
            });
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteMedicine(
    DeleteMedicineDto dto)
        {
            var result = await _medicineService
                .DeleteMedicineAsync(dto);

            return Ok(new
            {
                statusCode = 200,
                message = "تمت العملية بنجاح",
                data = result,
                isSuccess = true,
                errors = (object?)null
            });
        }
        [HttpGet("by-day")]
        public async Task<IActionResult> GetMedicinesByDay([FromQuery] string day)
        {
            var result = await _medicineService.GetMedicinesByDayAsync(day);

            return Ok(new
            {
                statusCode = 200,
                message = "تمت العملية بنجاح",
                data = result,
                isSuccess = true,
                errors = (object?)null
            });
        }
    }
}

