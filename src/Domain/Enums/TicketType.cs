namespace Domain.Enums;

/// <summary>
/// Represents the type of ticket used for entry.
/// </summary>
public enum TicketType
{
    /// <summary>
    /// Ticket type using a QR code.
    /// </summary>
    QR,

    /// <summary>
    /// Ticket type using NFC technology.
    /// </summary>
    NFC
}
