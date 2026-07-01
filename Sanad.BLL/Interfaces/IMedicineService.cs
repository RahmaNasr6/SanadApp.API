using Sanad.Core.DTOs;
using Sanad.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.BLL.Interfaces
{
    public interface IMedicineService
    {

            Task<MedicineResponseDto> AddMedicineAsync(AddMedicineDto dto);

            Task<List<MedicineResponseDto>> GetMedicinesAsync();

        Task<MedicineResponseDto> DeleteMedicineAsync(DeleteMedicineDto dto);
        Task<List<MedicineResponseDto>> GetMedicinesByDayAsync(string day);



    }
}
