namespace CondoTech.Shared.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }

    public NotFoundException(string entity, object key) 
        : base($"Entidade '{entity}' ({key}) não encontrada")
    {
    }
}

