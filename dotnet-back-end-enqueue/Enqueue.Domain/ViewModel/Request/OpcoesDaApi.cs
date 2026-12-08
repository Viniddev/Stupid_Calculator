namespace Enqueue.Domain.ViewModel.Request;

public class OpcoesDaApi
{
    public string FrontEndUrl { get; set; } = string.Empty;
    public int RequisicoesPorMinuto { get; set; } = 60;
}