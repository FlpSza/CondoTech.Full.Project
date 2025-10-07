namespace CondoTech.Shared.Constants;

public static class AppConstants
{
    public const string API_VERSION = "v1";
    public const string APP_NAME = "CondoTech";
    
    public static class Roles
    {
        public const string ADMIN = "Admin";
        public const string SINDICO = "Sindico";
        public const string MORADOR = "Morador";
        public const string PORTEIRO = "Porteiro";
    }
    
    public static class ErrorMessages
    {
        public const string NOT_FOUND = "Recurso não encontrado";
        public const string UNAUTHORIZED = "Não autorizado";
        public const string INVALID_DATA = "Dados inválidos";
        public const string INTERNAL_ERROR = "Erro interno do servidor";
    }
}

