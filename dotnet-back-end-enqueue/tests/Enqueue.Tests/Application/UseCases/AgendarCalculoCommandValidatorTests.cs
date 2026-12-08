using Enqueue.Application.UseCases.AgendarCalculo;

namespace Enqueue.Tests.Application.UseCases;

public class AgendarCalculoCommandValidatorTests
{
    [Theory]
    [InlineData(6, 3, 0)]
    [InlineData(0, 0, 0)]
    [InlineData(null, 3, 1)]
    [InlineData(6, null, 1)]
    [InlineData(null, null, 2)]
    public void Validar_DeveApontarCadaParcelaAusente(int? primeira, int? segunda, int errosEsperados)
    {
        var erros = new AgendarCalculoCommandValidator().Validar(new AgendarCalculoCommand(primeira, segunda));

        Assert.Equal(errosEsperados, erros.Count());
    }
}