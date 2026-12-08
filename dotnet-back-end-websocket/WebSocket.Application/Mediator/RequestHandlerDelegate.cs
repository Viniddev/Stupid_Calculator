namespace WebHook.Application.Mediator;

public delegate Task<TResposta> RequestHandlerDelegate<TResposta>();