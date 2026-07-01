using Microsoft.EntityFrameworkCore;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;
using Sanad.Core.Entities;
using Sanad.DAL.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanad.BLL.Services
{
    public class MedicineService : IMedicineService
    {
        private readonly ApplicationDbContext _context;
        public MedicineService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<MedicineResponseDto> AddMedicineAsync(AddMedicineDto dto)
        {

            var medicine = new Medicine
            {
                MedicineName = dto.MedicineName,
                Time = dto.Time,
                Notes = dto.Notes
            };

            foreach (var day in dto.Days)
            {
                medicine.MedicineDays.Add(new MedicineDay
                {
                    Day = day
                });
            }

            _context.Medicines.Add(medicine);

            await _context.SaveChangesAsync();

            return new MedicineResponseDto
            {
                Id = medicine.Id,
                MedicineName = medicine.MedicineName,
                Time = medicine.Time,
                Notes = medicine.Notes,
                Days = dto.Days
            };
        }

        public async Task<List<MedicineResponseDto>> GetMedicinesAsync()
        {
            return await _context.Medicines
                .Include(x => x.MedicineDays)
                .Select(x => new MedicineResponseDto
                {
                    Id = x.Id,
                    MedicineName = x.MedicineName,
                    Time = x.Time,
                    Notes = x.Notes,
                    Days = x.MedicineDays
                        .Select(d => d.Day)
                        .ToList()
                })
                .ToListAsync();
        }

        public async Task<MedicineResponseDto> DeleteMedicineAsync(DeleteMedicineDto dto)
        {
            var medicine = await _context.Medicines
                .Include(x => x.MedicineDays)
                .FirstOrDefaultAsync(x => x.Id == dto.Id);

            if (medicine == null)
                throw new Exception("Medicine Not Found");

            var deletedDays = medicine.MedicineDays
                .Where(x => dto.Days.Contains(x.Day))
                .ToList();

            foreach (var day in deletedDays)
            {
                _context.MedicineDays.Remove(day);
            }

            await _context.SaveChangesAsync();

            if (!medicine.MedicineDays
                .Except(deletedDays)
                .Any())
            {
                _context.Medicines.Remove(medicine);
                await _context.SaveChangesAsync();
            }

            return new MedicineResponseDto
            {
                Id = medicine.Id,
                MedicineName = medicine.MedicineName,
                Time = medicine.Time,
                Notes = medicine.Notes,
                Days = deletedDays
                    .Select(x => x.Day)
                    .ToList()
            };
        }

        public async Task<List<MedicineResponseDto>> GetMedicinesByDayAsync(string day)
        {
            return await _context.Medicines
                .Include(x => x.MedicineDays)
                .Where(x => x.MedicineDays.Any(d => d.Day == day))
                .Select(x => new MedicineResponseDto
                {
                    Id = x.Id,
                    MedicineName = x.MedicineName,
                    Time = x.Time,
                    Notes = x.Notes,
                    Days = x.MedicineDays.Select(d => d.Day).ToList()
                })
                .ToListAsync();
        }
    }
}
