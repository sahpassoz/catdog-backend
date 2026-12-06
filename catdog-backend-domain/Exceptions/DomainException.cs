namespace catdog_backend_domain.Exceptions
{
    public abstract class DomainException : Exception
    {
        public int StatusCode { get; }
        public string Title { get; }

        protected DomainException(int statusCode, string title, string message) : base(message)
        {
            StatusCode = statusCode;
            Title = title;
        }
    }

    public sealed class NotFoundException : DomainException
    {
        public NotFoundException(string message) : base(404, "Recurso não encontrado", message) { }
    }

    public sealed class ForbiddenException : DomainException
    {
        public ForbiddenException(string message) : base(403, "Acesso negado", message) { }
    }

    public sealed class ConflictException : DomainException
    {
        public ConflictException(string message) : base(409, "Conflito de dados", message) { }
    }

    public sealed class UnauthorizedException : DomainException
    {
        public UnauthorizedException(string message) : base(401, "Não autorizado", message) { }
    }

    public sealed class BadRequestException : DomainException
    {
        public BadRequestException(string message) : base(400, "Requisição inválida", message) { }
    }
}
