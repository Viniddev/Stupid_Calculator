namespace WebSocket.Domain.Entities;

public enum StatusDoCalculo
{
    Requested,
    Queued,
    Processing,
    Completed,
    Failed
}