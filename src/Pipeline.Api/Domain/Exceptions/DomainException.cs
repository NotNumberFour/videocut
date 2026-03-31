namespace Pipeline.Domain.Exceptions;

public class DomainException(string message) : Exception(message);
public class UsuarioNaoEncontradoException() : DomainException("Usuário não encontrado.");
public class EmailJaCadastradoException() : DomainException("Este e-mail já está cadastrado.");
public class CredenciaisInvalidasException() : DomainException("E-mail ou senha incorretos.");
public class ContaSocialNaoEncontradaException() : DomainException("Conta social não encontrada.");
public class NotFoundException(string message) : DomainException(message);
public class UnauthorizedException(string message) : DomainException(message);
public class ValidationException(string message) : DomainException(message);
