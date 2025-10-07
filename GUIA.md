# CondoTech - Guia Completo de Setup

## 📋 Sumário
1. [Setup do Banco de Dados](#setup-banco)
2. [Configuração da API](#configuracao-api)
3. [Entity Framework Migrations](#ef-migrations)
4. [Comandos Úteis](#comandos-uteis)
5. [Variáveis de Ambiente](#variaveis-ambiente)
6. [Docker Setup](#docker-setup)
7. [Queries Úteis](#queries-uteis)

---

## 🗄️ Setup do Banco de Dados {#setup-banco}

### 1. Criar Banco de Dados
```bash
# Conectar ao MySQL
mysql -u root -p

# Criar database
CREATE DATABASE condotech_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

# Criar usuário
CREATE USER 'condotech_user'@'localhost' IDENTIFIED BY 'SuaSenhaForte123!';
GRANT ALL PRIVILEGES ON condotech_db.* TO 'condotech_user'@'localhost';
FLUSH PRIVILEGES;

# Executar o schema
mysql -u condotech_user -p condotech_db < schema.sql
```

### 2. Configurar Connection String

**appsettings.json**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=condotech_db;User=condotech_user;Password=SuaSenhaForte123!;SSL Mode=None;Allow User Variables=True"
  }
}
```

**appsettings.Development.json**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=condotech_db_dev;User=root;Password=root;SSL Mode=None;Allow User Variables=True"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

**appsettings.Production.json**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=${DB_HOST};Database=${DB_NAME};User=${DB_USER};Password=${DB_PASSWORD};SSL Mode=Required"
  },
  "JwtSettings": {
    "SecretKey": "${JWT_SECRET}",
    "Issuer": "CondoTech",
    "Audience": "CondoTech.App",
    "ExpirationMinutes": 60
  }
}
```

---

## ⚙️ Configuração da API {#configuracao-api}

### 1. Instalar Pacotes NuGet

```bash
# Navegar até o projeto API
cd CondoTech.API

# Entity Framework Core
dotnet add package Pomelo.EntityFrameworkCore.MySql --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0

# Authentication & Security
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.0.0
dotnet add package BCrypt.Net-Next --version 4.0.3

# AutoMapper
dotnet add package AutoMapper --version 12.0.1
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection --version 12.0.1

# FluentValidation
dotnet add package FluentValidation.AspNetCore --version 11.3.0

# Swagger
dotnet add package Swashbuckle.AspNetCore --version 6.5.0

# Background Jobs
dotnet add package Hangfire.Core --version 1.8.9
dotnet add package Hangfire.MySql --version 2.0.3
dotnet add package Hangfire.AspNetCore --version 1.8.9

# Logging
dotnet add package Serilog.AspNetCore --version 8.0.0
dotnet add package Serilog.Sinks.Console --version 5.0.1
dotnet add package Serilog.Sinks.File --version 5.0.0
dotnet add package Serilog.Sinks.MySQL --version 5.0.0

# Utilities
dotnet add package Newtonsoft.Json --version 13.0.3
dotnet add package MimeKit --version 4.3.0

# External Services
dotnet add package Twilio --version 6.16.1
dotnet add package SendGrid --version 9.28.1
dotnet add package AWSSDK.S3 --version 3.7.304
```

### 2. Estrutura do DbContext

**CondoTechDbContext.cs**
```csharp
using Microsoft.EntityFrameworkCore;
using CondoTech.Domain.Entities;

namespace CondoTech.Infrastructure.Data.Context
{
    public class CondoTechDbContext : DbContext
    {
        public CondoTechDbContext(DbContextOptions<CondoTechDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<Condominio> Condominios { get; set; }
        public DbSet<Unidade> Unidades { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Morador> Moradores { get; set; }
        public DbSet<Boleto> Boletos { get; set; }
        public DbSet<Lancamento> Lancamentos { get; set; }
        public DbSet<ContaBancaria> ContasBancarias { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<AreaComum> AreasComuns { get; set; }
        public DbSet<Ocorrencia> Ocorrencias { get; set; }
        public DbSet<Visitante> Visitantes { get; set; }
        public DbSet<Encomenda> Encomendas { get; set; }
        public DbSet<Assembleia> Assembleias { get; set; }
        public DbSet<Votacao> Votacoes { get; set; }
        public DbSet<Voto> Votos { get; set; }
        public DbSet<Comunicado> Comunicados { get; set; }
        public DbSet<Documento> Documentos { get; set; }
        public DbSet<Notificacao> Notificacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aplicar todas as configurações
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CondoTechDbContext).Assembly);

            // Configurações globais
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                // Remover cascade delete em relacionamentos (por segurança)
                foreach (var foreignKey in entityType.GetForeignKeys())
                {
                    foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
                }

                // Configurar campos DateTime para usar UTC
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime) || 
                        property.ClrType == typeof(DateTime?))
                    {
                        property.SetColumnType("timestamp");
                    }
                }
            }

            // Query Filters para Multi-Tenancy
            modelBuilder.Entity<Condominio>().HasQueryFilter(c => c.IsActive);
            modelBuilder.Entity<Unidade>().HasQueryFilter(u => u.IsActive);
            modelBuilder.Entity<Usuario>().HasQueryFilter(u => u.IsActive);
        }

        // Override SaveChanges para Audit
        public override int SaveChanges()
        {
            AddTimestamps();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            AddTimestamps();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void AddTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is BaseEntity && 
                           (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                var entity = (BaseEntity)entry.Entity;

                if (entry.State == EntityState.Added)
                {
                    entity.CreatedAt = DateTime.UtcNow;
                }

                entity.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
```

---

## 🔄 Entity Framework Migrations {#ef-migrations}

### Comandos Básicos

```bash
# Adicionar migration inicial
dotnet ef migrations add InitialCreate --project CondoTech.Infrastructure --startup-project CondoTech.API

# Atualizar banco de dados
dotnet ef database update --project CondoTech.Infrastructure --startup-project CondoTech.API

# Criar migration específica
dotnet ef migrations add AddBoletosTable --project CondoTech.Infrastructure --startup-project CondoTech.API

# Remover última migration (se não aplicada)
dotnet ef migrations remove --project CondoTech.Infrastructure --startup-project CondoTech.API

# Reverter para migration específica
dotnet ef database update NomeDaMigration --project CondoTech.Infrastructure --startup-project CondoTech.API

# Gerar script SQL
dotnet ef migrations script --project CondoTech.Infrastructure --startup-project CondoTech.API --output migration.sql

# Ver migrations aplicadas
dotnet ef migrations list --project CondoTech.Infrastructure --startup-project CondoTech.API
```

### Exemplo de Configuration (Fluent API)

**BoletoConfiguration.cs**
```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CondoTech.Domain.Entities;

namespace CondoTech.Infrastructure.Data.Configurations
{
    public class BoletoConfiguration : IEntityTypeConfiguration<Boleto>
    {
        public void Configure(EntityTypeBuilder<Boleto> builder)
        {
            builder.ToTable("boletos");

            builder.HasKey(b => b.Id);
            builder.Property(b => b.Id).HasColumnType("char(36)");

            builder.Property(b => b.NossoNumero)
                   .HasMaxLength(50)
                   .HasColumnName("nosso_numero");

            builder.Property(b => b.CodigoBarras)
                   .HasMaxLength(54)
                   .HasColumnName("codigo_barras");

            builder.Property(b => b.ValorPrincipal)
                   .HasColumnType("decimal(10,2)")
                   .HasColumnName("valor_principal");

            builder.Property(b => b.ValorTotal)
                   .HasColumnType("decimal(10,2)")
                   .HasColumnName("valor_total");

            builder.Property(b => b.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(b => b.Competencia)
                   .HasColumnType("date");

            // Relacionamentos
            builder.HasOne(b => b.Condominio)
                   .WithMany(c => c.Boletos)
                   .HasForeignKey(b => b.CondominioId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Unidade)
                   .WithMany(u => u.Boletos)
                   .HasForeignKey(b => b.UnidadeId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Índices
            builder.HasIndex(b => b.CondominioId).HasDatabaseName("idx_condominio");
            builder.HasIndex(b => b.Competencia).HasDatabaseName("idx_competencia");
            builder.HasIndex(b => b.Status).HasDatabaseName("idx_status");
        }
    }
}
```

---

## 🛠️ Comandos Úteis {#comandos-uteis}

### Build & Run

```bash
# Build da solução
dotnet build

# Rodar a API
dotnet run --project CondoTech.API

# Rodar em modo watch (hot reload)
dotnet watch run --project CondoTech.API

# Rodar testes
dotnet test

# Publicar para produção
dotnet publish -c Release -o ./publish
```

### Docker Commands

```bash
# Build da imagem
docker build -t condotech-api .

# Rodar container
docker run -d -p 5000:80 --name condotech-api condotech-api

# Ver logs
docker logs -f condotech-api

# Parar container
docker stop condotech-api

# Remover container
docker rm condotech-api
```

---

## 🔐 Variáveis de Ambiente {#variaveis-ambiente}

### .env (Desenvolvimento)
```env
# Database
DB_HOST=localhost
DB_PORT=3306
DB_NAME=condotech_db
DB_USER=condotech_user
DB_PASSWORD=SuaSenhaForte123!

# JWT
JWT_SECRET=sua-chave-secreta-super-segura-com-pelo-menos-32-caracteres
JWT_ISSUER=CondoTech
JWT_AUDIENCE=CondoTech.App
JWT_EXPIRATION_MINUTES=60

# URLs
API_URL=http://localhost:5000
FRONTEND_URL=http://localhost:5173

# AWS S3 (Arquivos)
AWS_ACCESS_KEY_ID=sua-access-key
AWS_SECRET_ACCESS_KEY=sua-secret-key
AWS_REGION=sa-east-1
AWS_BUCKET_NAME=condotech-files

# Email (SendGrid)
SENDGRID_API_KEY=sua-api-key
SENDGRID_FROM_EMAIL=noreply@condotech.app
SENDGRID_FROM_NAME=CondoTech

# SMS/WhatsApp (Twilio)
TWILIO_ACCOUNT_SID=seu-account-sid
TWILIO_AUTH_TOKEN=seu-auth-token
TWILIO_PHONE_NUMBER=+5511999999999
TWILIO_WHATSAPP_NUMBER=whatsapp:+14155238886

# Boletos (Asaas)
ASAAS_API_KEY=sua-api-key
ASAAS_ENVIRONMENT=sandbox # ou production

# Hangfire
HANGFIRE_USERNAME=admin
HANGFIRE_PASSWORD=senha-forte

# Redis (Cache)
REDIS_CONNECTION=localhost:6379
REDIS_PASSWORD=

# Logs
LOG_LEVEL=Information
LOG_PATH=/var/log/condotech/
```

### Carregar .env no Program.cs

```csharp
using DotNetEnv;

var builder = WebApplication.CreateBuilder(args);

// Carregar .env
if (builder.Environment.IsDevelopment())
{
    Env.Load();
}

// Usar variáveis
var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET");
```

---

## 🐳 Docker Setup {#docker-setup}

### Dockerfile

```dockerfile
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar csproj e restaurar dependências
COPY ["CondoTech.API/*.csproj", "CondoTech.API/"]
COPY ["CondoTech.Application/*.csproj", "CondoTech.Application/"]
COPY ["CondoTech.Domain/*.csproj", "CondoTech.Domain/"]
COPY ["CondoTech.Infrastructure/*.csproj", "CondoTech.Infrastructure/"]
COPY ["CondoTech.Shared/*.csproj", "CondoTech.Shared/"]

RUN dotnet restore "CondoTech.API/CondoTech.API.csproj"

# Copiar código e buildar
COPY . .
WORKDIR "/src/CondoTech.API"
RUN dotnet build "CondoTech.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "CondoTech.API.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 80
EXPOSE 443

ENTRYPOINT ["dotnet", "CondoTech.API.dll"]
```

### docker-compose.yml

```yaml
version: '3.8'

services:
  # MySQL Database
  mysql:
    image: mysql:8.0
    container_name: condotech-mysql
    environment:
      MYSQL_ROOT_PASSWORD: root
      MYSQL_DATABASE: condotech_db
      MYSQL_USER: condotech_user
      MYSQL_PASSWORD: SuaSenhaForte123!
    ports:
      - "3306:3306"
    volumes:
      - mysql_data:/var/lib/mysql
      - ./schema.sql:/docker-entrypoint-initdb.d/schema.sql
    networks:
      - condotech-network
    healthcheck:
      test: ["CMD", "mysqladmin", "ping", "-h", "localhost"]
      interval: 10s
      timeout: 5s
      retries: 5

  # Redis Cache
  redis:
    image: redis:7-alpine
    container_name: condotech-redis
    ports:
      - "6379:6379"
    volumes:
      - redis_data:/data
    networks:
      - condotech-network
    command: redis-server --appendonly yes

  # API .NET
  api:
    build:
      context: .
      dockerfile: Dockerfile
    container_name: condotech-api
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Server=mysql;Database=condotech_db;User=condotech_user;Password=SuaSenhaForte123!;SSL Mode=None
      - JwtSettings__SecretKey=${JWT_SECRET}
      - Redis__Connection=redis:6379
    ports:
      - "5000:80"
      - "5001:443"
    depends_on:
      mysql:
        condition: service_healthy
      redis:
        condition: service_started
    networks:
      - condotech-network
    restart: unless-stopped

  # React Frontend (opcional)
  frontend:
    build:
      context: ./condotech-frontend
      dockerfile: Dockerfile
    container_name: condotech-frontend
    ports:
      - "3000:80"
    depends_on:
      - api
    networks:
      - condotech-network
    restart: unless-stopped

volumes:
  mysql_data:
  redis_data:

networks:
  condotech-network:
    driver: bridge
```

### Comandos Docker Compose

```bash
# Subir todos os serviços
docker-compose up -d

# Ver logs
docker-compose logs -f

# Parar todos os serviços
docker-compose down

# Rebuild e restart
docker-compose up -d --build

# Ver status
docker-compose ps

# Executar comando no container
docker-compose exec api bash
docker-compose exec mysql mysql -u root -p
```

---

## 📊 Queries Úteis {#queries-uteis}

### Performance e Manutenção

```sql
-- Ver tamanho das tabelas
SELECT 
    table_name AS 'Tabela',
    ROUND(((data_length + index_length) / 1024 / 1024), 2) AS 'Tamanho (MB)'
FROM information_schema.TABLES
WHERE table_schema = 'condotech_db'
ORDER BY (data_length + index_length) DESC;

-- Ver índices de uma tabela
SHOW INDEX FROM boletos;

-- Analisar query
EXPLAIN SELECT * FROM boletos WHERE condominio_id = 'xxx' AND status = 'pendente';

-- Otimizar tabela
OPTIMIZE TABLE boletos;

-- Ver conexões ativas
SHOW PROCESSLIST;

-- Ver queries lentas
SHOW VARIABLES LIKE 'slow_query_log';
SET GLOBAL slow_query_log = 'ON';
SET GLOBAL long_query_time = 2; -- Queries > 2 segundos
```

### Backup e Restore

```bash
# Backup completo
mysqldump -u condotech_user -p condotech_db > backup_$(date +%Y%m%d).sql

# Backup apenas estrutura
mysqldump -u condotech_user -p --no-data condotech_db > schema_backup.sql

# Backup apenas dados
mysqldump -u condotech_user -p --no-create-info condotech_db > data_backup.sql

# Backup de tabelas específicas
mysqldump -u condotech_user -p condotech_db boletos lancamentos > financeiro_backup.sql

# Restore
mysql -u condotech_user -p condotech_db < backup_20241007.sql

# Backup automático (cron job)
# Adicionar ao crontab: crontab -e
# 0 2 * * * /usr/bin/mysqldump -u user -p'senha' condotech_db > /backups/condotech_$(date +\%Y\%m\%d).sql
```

### Queries de Relatórios

```sql
-- Relatório de Inadimplência
SELECT 
    c.nome AS condominio,
    CONCAT(u.bloco, ' - ', u.numero) AS unidade,
    usr.nome AS morador,
    COUNT(b.id) AS total_boletos_atrasados,
    SUM(b.valor_total) AS valor_total,
    MIN(b.data_vencimento) AS mais_antigo,
    DATEDIFF(CURDATE(), MIN(b.data_vencimento)) AS dias_atraso
FROM boletos b
JOIN unidades u ON b.unidade_id = u.id
JOIN condominios c ON b.condominio_id = c.id
LEFT JOIN moradores m ON u.id = m.unidade_id AND m.is_responsavel = TRUE
LEFT JOIN usuarios usr ON m.usuario_id = usr.id
WHERE b.status IN ('pendente', 'vencido')
  AND b.data_vencimento < CURDATE()
  AND c.id = 'condominio-id'
GROUP BY c.nome, u.bloco, u.numero, usr.nome
ORDER BY dias_atraso DESC;

-- DRE (Demonstrativo de Resultado)
SELECT 
    DATE_FORMAT(competencia, '%Y-%m') AS mes,
    SUM(CASE WHEN tipo = 'receita' AND status = 'pago' THEN valor ELSE 0 END) AS receitas,
    SUM(CASE WHEN tipo = 'despesa' AND status = 'pago' THEN valor ELSE 0 END) AS despesas,
    SUM(CASE WHEN tipo = 'receita' AND status = 'pago' THEN valor ELSE 0 END) -
    SUM(CASE WHEN tipo = 'despesa' AND status = 'pago' THEN valor ELSE 0 END) AS saldo
FROM lancamentos
WHERE condominio_id = 'condominio-id'
  AND competencia BETWEEN '2024-01-01' AND '2024-12-31'
GROUP BY DATE_FORMAT(competencia, '%Y-%m')
ORDER BY mes;

-- Reservas por Área Comum
SELECT 
    ac.nome AS area,
    COUNT(r.id) AS total_reservas,
    SUM(CASE WHEN r.status = 'aprovada' THEN 1 ELSE 0 END) AS aprovadas,
    SUM(CASE WHEN r.status = 'cancelada' THEN 1 ELSE 0 END) AS canceladas,
    SUM(r.valor_taxa) AS receita_total
FROM areas_comuns ac
LEFT JOIN reservas r ON ac.id = r.area_comum_id
WHERE ac.condominio_id = 'condominio-id'
  AND YEAR(r.data_reserva) = 2024
GROUP BY ac.nome
ORDER BY total_reservas DESC;

-- Ocorrências por Tipo e Status
SELECT 
    tipo,
    status,
    COUNT(*) AS quantidade,
    AVG(DATEDIFF(COALESCE(data_conclusao, NOW()), created_at)) AS tempo_medio_dias
FROM ocorrencias
WHERE condominio_id = 'condominio-id'
  AND created_at >= DATE_SUB(NOW(), INTERVAL 6 MONTH)
GROUP BY tipo, status
ORDER BY tipo, quantidade DESC;
```

---

## 🚀 CI/CD Pipeline (GitHub Actions)

**.github/workflows/deploy.yml**
```yaml
name: Deploy CondoTech

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 8.0.x
    
    - name: Restore dependencies
      run: dotnet restore
    
    - name: Build
      run: dotnet build --no-restore
    
    - name: Test
      run: dotnet test --no-build --verbosity normal

  deploy:
    needs: test
    runs-on: ubuntu-latest
    if: github.ref == 'refs/heads/main'
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Deploy to Azure/AWS
      run: |
        # Seus comandos de deploy aqui
        echo "Deploying..."
```

---

## 📝 Checklist de Produção

- [ ] Configurar HTTPS com certificado SSL
- [ ] Habilitar CORS apenas para domínios específicos
- [ ] Configurar rate limiting
- [ ] Implementar log estruturado (Serilog)
- [ ] Configurar monitoramento (Application Insights)
- [ ] Backup automático do banco
- [ ] Configurar alertas de erro
- [ ] Documentação da API (Swagger)
- [ ] Testes automatizados (>80% cobertura)
- [ ] Pipeline CI/CD
- [ ] Configurar CDN para assets
- [ ] Otimizar queries (índices)
- [ ] Implementar cache (Redis)
- [ ] Configurar firewall
- [ ] LGPD compliance (logs de acesso, exclusão de dados)
- [ ] Penetration testing
- [ ] Load testing

---

## 📚 Recursos Adicionais

- [Documentação .NET](https://docs.microsoft.com/dotnet)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [MySQL Documentation](https://dev.mysql.com/doc/)
- [Docker Documentation](https://docs.docker.com/)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)