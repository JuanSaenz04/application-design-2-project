public interface IAccessService
{
    Guid EnterAttraction(Guid attractionId, Guid ticketId);
    void ExitAttraction(Guid visitId);
}
