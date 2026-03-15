using AutoMapper;
using CarApp.Application.DTOs;
using CarApp.Application.Interfaces.Repositories;
using CarApp.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarApp.Application.Services
{
    public class LookupService : ILookupService
    {
        private readonly ILookupRepository _repo;
        private readonly IMapper _mapper;
        public LookupService(ILookupRepository repo,IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<BrandDto>> GetBrandsAsync() 
        {
            var brands=await _repo.GetBrandsAsync();
            return _mapper.Map<List<BrandDto>>(brands);
        }
        public async Task<List<CarClassDto>> GetCarClassesAsync() 
        {
            var classes=await _repo.GetCarClassesAsync();
            return _mapper.Map<List<CarClassDto>>(classes);
        }
    }
}
