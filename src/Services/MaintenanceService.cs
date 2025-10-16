using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.Maintenance;
using DTOs.Response.Maintenance;
using Services.Exceptions;
using Services.Interfaces;
public class MaintenanceService(IRepository<Maintenance> maintenanceRepository, IRepository<Attraction> attractionRepository, IRepository<Incident> incidentRepository, IMapper mapper, ITimeService clock) : IMaintenanceService
{
    private readonly IRepository<Maintenance> _maintenanceRepository = maintenanceRepository;
    private readonly IRepository<Attraction> _attractionRepository = attractionRepository;
    private readonly IRepository<Incident> _incidentRepository = incidentRepository;
    private readonly IMapper _mapper = mapper;
    private readonly ITimeService _clock = clock;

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
        throw new NotImplementedException();
    }

    public bool IsAttractionUnderMaintenance(Guid attractionId)
    {
        throw new NotImplementedException();
    }

    public Guid ScheduleMaintenance(MaintenanceCreationDto dto)
    {
        if (_attractionRepository.GetById(dto.AttractionId) == null)
        {
            throw new NotFoundException<Attraction>("Attraction doesnt exists");
        }

        if (dto.ScheduledStart < _clock.CurrentTime)
        {
            throw new InvalidOperationException("Cannot schedule maintenance in the past");
        }

        var incident = new Incident($"Mantenimiento preventivo: {dto.Description}")
        {
            Reason = dto.Description,
            IsActive = true
        };

        _incidentRepository.Add(incident);
        _incidentRepository.Save();

        var maintenance = _mapper.Map<Maintenance>(dto);

        _maintenanceRepository.Add(maintenance);
        _maintenanceRepository.Save();

        return maintenance.Id;
    }
}