using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.Attraction;
using DTOs.Response.Attraction;
using DTOs.Response.Incident;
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
        if (_attractionRepository.GetAll().Any(a => a.Name == dto.Name))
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
        if (attraction == null)
        {
            throw new ArgumentException($"Attraction with id {id} not found");
        }

        _mapper.Map(dto, attraction);

        _attractionRepository.Update(attraction);
        _attractionRepository.Save();
    }

    public void DeleteAttraction(Guid id)
    {
        var attraction = _attractionRepository.GetById(id);
        if (attraction == null)
        {
            throw new ArgumentException($"Attraction with id {id} not found");
        }

        _attractionRepository.Delete(id);
        _attractionRepository.Save();
    }

    public IEnumerable<IncidentDto> GetIncidentsOfAttraction(Guid attractionId)
    {
        var attraction = _attractionRepository.GetById(attractionId);
        if (attraction == null)
        {
            throw new ArgumentException($"Attraction with id {attractionId} not found");
        }

        return _mapper.Map<IEnumerable<IncidentDto>>(attraction.Incidents);
    }

    public void AddIncidentToAttraction(Guid attractionId, IncidentDto dto)
    {
        var attraction = _attractionRepository.GetById(attractionId);
        if (attraction == null)
        {
            throw new ArgumentException($"Attraction with id {attractionId} not found");
        }

        var incident = _mapper.Map<Incident>(dto);
        attraction.Incidents.Add(incident);

        _attractionRepository.Update(attraction);
        _attractionRepository.Save();
    }
}
