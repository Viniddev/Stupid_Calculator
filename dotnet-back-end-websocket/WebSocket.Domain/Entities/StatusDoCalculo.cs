namespace WebHook.Domain.Entities;

public enum StatusDoCalculo
{
    Requested,
    Queued,
    Processing,
    Completed,
    Failed
}