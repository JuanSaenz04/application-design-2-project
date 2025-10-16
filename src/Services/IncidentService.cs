using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Response.Incident;
using Services.Exceptions;
using Services.Interfaces;

namespace Services;

public class IncidentService(IRepository<Incident> incidentRepository, IMapper mapper) : IIncidentService
{
    private readonly IMapper _mapper = mapper;
    public IEnumerable<IncidentDto> GetIncidents()
    {
        return _mapper.Map<IEnumerable<IncidentDto>>(incidentRepository.GetAll());
    }

    public IncidentDto? GetIncidentById(Guid id)
    {
        return _mapper.Map<IncidentDto>(incidentRepository.GetById(id));
    }

    public void AddIncident(IncidentDto dto)
    {
        var incident = _mapper.Map<Incident>(dto);
        incidentRepository.Add(incident);
        incidentRepository.Save();
    }

    public void UpdateIncident(Guid id, IncidentDto dto)
    {
        var incident = incidentRepository.GetById(id) ?? throw new NotFoundException<Incident>(id);
        incident.Reason = dto.Reason;
        incident.IsActive = dto.IsActive;
        incidentRepository.Update(incident);
        incidentRepository.Save();
    }

    public void DeleteIncident(Guid id)
    {
        var incident = incidentRepository.GetById(id);
        if (incident == null)
        {
            throw new NotFoundException<Incident>(id);
        }

        incidentRepository.Delete(id);
        incidentRepository.Save();
    }
}
