using DTOs.Request.Attraction;
using DTOs.Response.Attraction;

namespace Services.Interfaces;

public interface IAttractionService
{
    IEnumerable<AttractionSummaryDto> GetAttractionSummaries();
    AttractionDetailDto? GetAttractionById(Guid id);
    void AddAttraction(AttractionCreationDto dto);
    void UpdateAttraction(Guid id, AttractionCreationDto dto);
    void DeleteAttraction(Guid id);
}
