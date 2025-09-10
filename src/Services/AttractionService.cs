using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.Attraction;
using DTOs.Response.Attraction;
using Services.Interfaces;

namespace Services;

public class AttractionService(IRepository<Attraction> attractionRepository, IMapper mapper) : IAttractionService
{
    private readonly IRepository<Attraction> _attractionRepository = attractionRepository;
    private readonly IMapper _mapper = mapper;
    public IEnumerable<AttractionSummaryDto> GetAttractionSummaries()
    {
        return _mapper.Map<IEnumerable<AttractionSummaryDto>>(_attractionRepository.GetAll());
    }

    public AttractionDetailDto? GetAttractionById(Guid id)
    {
        return _mapper.Map<AttractionDetailDto>(_attractionRepository.GetById(id));
    }

    public void AddAttraction(AttractionCreationDto dto)
    {
        if(_attractionRepository.GetAll().Any(a => a.Name == dto.Name))
        {
            throw new ArgumentException($"Attraction with name {dto.Name} already exists");
        }

        var attraction = _mapper.Map<Attraction>(dto);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
    }

    public void UpdateAttraction(Guid id, AttractionCreationDto dto)
    {
        var attraction = _attractionRepository.GetById(id);
        if(attraction == null)
        {
            throw new ArgumentException($"Attraction with id {id} not found");
        }

        attraction.Name = dto.Name;
        attraction.Description = dto.Description;
        attraction.Capacity = dto.Capacity;
        attraction.MinimumAge = dto.MinimumAge;
        attraction.Type = dto.Type;

        _attractionRepository.Update(attraction);
        _attractionRepository.Save();
    }

    public void DeleteAttraction(Guid id)
    {
        var attraction = _attractionRepository.GetById(id);
        if(attraction == null)
        {
            throw new ArgumentException($"Attraction with id {id} not found");
        }

        _attractionRepository.Delete(id);
        _attractionRepository.Save();
    }
}
