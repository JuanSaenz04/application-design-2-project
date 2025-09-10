using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Response.Incident;
using Services.Interfaces;

namespace Services;

public class IncidentService(IRepository<Incident> incidentRepository, IMapper mapper) : IIncidentService
{
    private readonly IRepository<Incident> _incidentRepository = incidentRepository;
    private readonly IMapper _mapper = mapper;
    public IEnumerable<IncidentDto> GetIncidents()
    {
        return _mapper.Map<IEnumerable<IncidentDto>>(_incidentRepository.GetAll());
    }

    public IncidentDto? GetIncidentById(Guid id)
    {
        return _mapper.Map<IncidentDto>(_incidentRepository.GetById(id));
    }

    public void AddIncident(IncidentDto dto)
    {
        var incident = new Incident(dto.Reason);
        _incidentRepository.Add(incident);
        _incidentRepository.Save();
    }

    public void UpdateIncident(Guid id, IncidentDto dto)
    {
        var incident = _incidentRepository.GetById(id);
        if(incident == null)
        {
            throw new ArgumentException($"Incident with id {id} not found");
        }

        incident.Reason = dto.Reason;
        incident.IsActive = dto.IsActive;
        _incidentRepository.Update(incident);
        _incidentRepository.Save();
    }

    public void DeleteIncident(Guid id)
    {
        var incident = incidentRepository.GetById(id);
        if(incident == null)
        {
            throw new ArgumentException($"Incident with id {id} not found");
        }

        incidentRepository.Delete(id);
        incidentRepository.Save();
    }
}
