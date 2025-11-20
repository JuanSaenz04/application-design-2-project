using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.Attraction;
using DTOs.Response.Attraction;
using DTOs.Response.Incident;
using Services.Exceptions;
using Services.Interfaces;

namespace Services;

public class AttractionService(IRepository<Attraction> attractionRepository, IMapper mapper, ITimeService clock) : IAttractionService
{
    private readonly IRepository<Attraction> _attractionRepository = attractionRepository;
    private readonly IMapper _mapper = mapper;
    private readonly ITimeService _clock = clock;
    public IEnumerable<AttractionSummaryDto> GetAttractionSummaries()
    {
        return _mapper.Map<IEnumerable<AttractionSummaryDto>>(_attractionRepository.GetAll());
    }

    public AttractionDetailDto? GetAttractionById(Guid id)
    {
        var attraction = _attractionRepository.GetById(id);
        var dto = _mapper.Map<AttractionDetailDto>(attraction);
        if (attraction is not null)
        {
            dto.HasActiveIncident = attraction.HasActiveIncidentAt(_clock.CurrentTime);
        }

        return dto;
    }

    public Guid AddAttraction(AttractionCreationDto dto)
    {
        if (_attractionRepository.GetAll().Any(a => a.Name == dto.Name))
        {
            throw new UniqueConstraintViolatedException<Attraction>(dto.Name);
        }

        var attraction = _mapper.Map<Attraction>(dto);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        return attraction.AttractionId;
    }

    public void UpdateAttraction(Guid id, AttractionCreationDto dto)
    {
        var attraction = _attractionRepository.GetById(id) ?? throw new NotFoundException<Attraction>(id);

        if (_attractionRepository.GetAll().Any(a => a.Name == dto.Name && a.AttractionId != id))
        {
            throw new UniqueConstraintViolatedException<Attraction>(dto.Name);
        }

        _mapper.Map(dto, attraction);

        _attractionRepository.Update(attraction);
        _attractionRepository.Save();
    }

    public void DeleteAttraction(Guid id)
    {
        var attraction = _attractionRepository.GetById(id);
        if (attraction is null)
        {
            throw new NotFoundException<Attraction>(id);
        }

        _attractionRepository.Delete(id);
        _attractionRepository.Save();
    }

    public IEnumerable<IncidentDto> GetIncidentsOfAttraction(Guid attractionId)
    {
        var attraction = _attractionRepository.GetById(attractionId) ?? throw new NotFoundException<Attraction>(attractionId);
        return _mapper.Map<IEnumerable<IncidentDto>>(attraction.Incidents);
    }

    public Guid AddIncidentToAttraction(Guid attractionId, IncidentDto dto)
    {
        var attraction = _attractionRepository.GetById(attractionId) ?? throw new NotFoundException<Attraction>(attractionId);
        var incident = _mapper.Map<Incident>(dto);

        attraction.Incidents.Add(incident);
        _attractionRepository.Update(attraction);
        _attractionRepository.Save();
        return incident.IncidentId;
    }
}
