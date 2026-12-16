namespace LabPedidos.Domain.Exceptions;

public class GlobalException
{
    /// <summary>
    /// Exceção base de todas as regras do domínio.
    /// A API (Semana 2) vai capturar esta exceção num handler global
    /// e transformar em resposta HTTP, sem o domínio conhecer HTTP.
    /// </summary>

    public class DomainException(string mensagem) : Exception(mensagem) { }

    /// <summary>Dados inválidos na criação de uma entidade.</summary>
    public class ValidacaoException(string mensagem) : DomainException(mensagem) { }

    /// <summary>Operação que quebra uma regra do negócio.</summary>
    public class RegraNegocioException(string mensagem) : DomainException(mensagem) { }
}
