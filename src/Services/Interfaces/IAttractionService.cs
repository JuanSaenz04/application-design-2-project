using Domain;
using DTOs.Request.Attraction;
using DTOs.Response.Attraction;
using DTOs.Response.Incident;

namespace Services.Interfaces;

public interface IAttractionService
{
    IEnumerable<AttractionSummaryDto> GetAttractionSummaries();
    AttractionDetailDto? GetAttractionById(Guid id);
    void AddAttraction(AttractionCreationDto dto);
    void UpdateAttraction(Guid id, AttractionCreationDto dto);
    void DeleteAttraction(Guid id);
    IEnumerable<IncidentDto> GetIncidentsOfAttraction(Guid attractionId);
    void AddIncidentToAttraction(Guid attractionId, IncidentDto dto);
}
