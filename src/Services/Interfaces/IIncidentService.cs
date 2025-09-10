using DTOs.Response.Incident;

namespace Services.Interfaces;

public interface IIncidentService
{
    IEnumerable<IncidentDto> GetIncidents();
    IncidentDto? GetIncidentById(Guid id);
    void AddIncident(IncidentDto dto);
    void UpdateIncident(Guid id, IncidentDto dto);
    void DeleteIncident(Guid id);
}
