using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.Maintenance;
using DTOs.Response.Incident;
using DTOs.Response.Maintenance;
using Services.Exceptions;
using Services.Interfaces;
public class MaintenanceService(IRepository<Maintenance> maintenanceRepository, IRepository<Attraction> attractionRepository, IMapper mapper, ITimeService clock, IAttractionService attractionService) : IMaintenanceService
{
    private readonly IRepository<Maintenance> _maintenanceRepository = maintenanceRepository;
    private readonly IRepository<Attraction> _attractionRepository = attractionRepository;
    private readonly IMapper _mapper = mapper;
    private readonly ITimeService _clock = clock;
    private readonly IAttractionService _attractionService = attractionService;

    public IEnumerable<MaintenanceDto> GetAllMaintenances()
    {
        var maintenances = _maintenanceRepository.GetAll();
        return _mapper.Map<IEnumerable<MaintenanceDto>>(maintenances);
    }

    public MaintenanceDto GetMaintenanceById(Guid id)
    {
        var maintenance = _maintenanceRepository.GetById(id)
            ?? throw new NotFoundException<Maintenance>(id);
        return _mapper.Map<MaintenanceDto>(maintenance);
    }

    public IEnumerable<MaintenanceDto> GetMaintenancesByAttraction(Guid attractionId)
    {
        var maintenances = _maintenanceRepository.GetAll()
            .Where(m => m.AttractionId == attractionId)
            .ToList();

        return _mapper.Map<IEnumerable<MaintenanceDto>>(maintenances);
    }

    public MaintenanceStatusDto IsAttractionUnderMaintenance(Guid attractionId)
    {
        var currentTime = _clock.CurrentTime;
        var incidents = _attractionService.GetIncidentsOfAttraction(attractionId);

        var isUnderAttraction = incidents.Any(dto =>
        dto.ActiveFrom.HasValue &&
        dto.ActiveUntil.HasValue &&
        currentTime >= dto.ActiveFrom.Value &&
        currentTime < dto.ActiveUntil.Value);

        return new MaintenanceStatusDto
        {
            IsUnderMaintenance = isUnderAttraction,
            AttractionId = attractionId
        };
    }

    public Guid ScheduleMaintenance(MaintenanceCreationDto maintenanceDto)
    {
        if (_attractionRepository.GetById(maintenanceDto.AttractionId) == null)
        {
            throw new NotFoundException<Attraction>("Attraction doesnt exists");
        }

        if (maintenanceDto.ScheduledStart < _clock.CurrentTime)
        {
            throw new InvalidOperationException("Cannot schedule maintenance in the past");
        }

        var scheduledEnd = maintenanceDto.ScheduledStart.Add(maintenanceDto.EstimatedDuration);
        var incidentDto = new IncidentDto()
        {
            Reason = $"Mantenimiento preventivo: {maintenanceDto.Description}",
            IsActive = true,
            ActiveFrom = maintenanceDto.ScheduledStart,
            ActiveUntil = scheduledEnd
        };
        var incidentId = _attractionService.AddIncidentToAttraction(maintenanceDto.AttractionId, incidentDto);

        var maintenance = _mapper.Map<Maintenance>(maintenanceDto);
        maintenance.IncidentId = incidentId;

        _maintenanceRepository.Add(maintenance);
        _maintenanceRepository.Save();

        return maintenance.Id;
    }
}
