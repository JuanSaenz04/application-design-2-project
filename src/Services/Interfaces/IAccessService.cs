public interface IAccessService
{
    void EnterAttraction(Guid attractionId, Guid ticketId);
    void ExitAttraction(Guid visitId);
}
