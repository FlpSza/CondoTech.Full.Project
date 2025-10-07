# 🏢 CondoTech

Sistema completo de gerenciamento de condomínios com suporte a multi-tenancy, desenvolvido com React + Vite (frontend) e .NET 8 (backend).

## 📂 Estrutura do Projeto

```
CondoTech/
├── CondoTech.API/                 # Backend - API .NET
│   ├── src/
│   │   ├── CondoTech.API/         # Camada de Apresentação
│   │   ├── CondoTech.Application/ # Camada de Aplicação
│   │   ├── CondoTech.Domain/      # Camada de Domínio
│   │   ├── CondoTech.Infrastructure/ # Camada de Infraestrutura
│   │   └── CondoTech.Shared/      # Camada Compartilhada
│   └── tests/                     # Testes
│
└── frontend/                      # Frontend - React + Vite
    ├── public/                    # Arquivos públicos + PWA
    ├── src/
    │   ├── components/            # Componentes React
    │   ├── contexts/              # Context API
    │   ├── hooks/                 # Custom Hooks
    │   ├── services/              # Serviços de API
    │   ├── utils/                 # Utilitários
    │   └── styles/                # Estilos globais
    └── package.json
```

## 🚀 Tecnologias

### Frontend
- React 18
- Vite
- Tailwind CSS
- Axios
- Lucide Icons (ícones)
- Context API
- PWA (Progressive Web App)

### Backend
- .NET 8
- Entity Framework Core 8
- MySQL (Pomelo)
- JWT Authentication
- AutoMapper
- FluentValidation
- Swagger/OpenAPI
- BCrypt

## 📋 Pré-requisitos

### Frontend
- Node.js 18+ 
- npm ou yarn

### Backend
- .NET 8 SDK
- MySQL Server 8+
- Visual Studio 2022 ou VS Code

## ⚙️ Instalação e Configuração

### 1. Clone o repositório

```bash
git clone <repository-url>
cd CondoTech
```

### 2. Configure o Backend

```bash
cd CondoTech.API

# Configure o banco de dados em appsettings.Development.json
# Edite a connection string com suas credenciais MySQL

# Restaure os pacotes
dotnet restore

# Execute as migrations
cd src/CondoTech.API
dotnet ef database update

# Execute a API
dotnet run
```

A API estará disponível em:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger: `https://localhost:5001/swagger`

### 3. Configure o Frontend

```bash
cd frontend

# Instale as dependências
npm install

# Execute o servidor de desenvolvimento
npm run dev
```

O frontend estará disponível em: `http://localhost:3000`

## 🔧 Configuração do Ambiente

### Backend - appsettings.Development.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=condotech_dev;User=root;Password=sua_senha;"
  },
  "JwtSettings": {
    "SecretKey": "sua-chave-secreta-super-segura-minimo-32-caracteres",
    "Issuer": "CondoTechAPI",
    "Audience": "CondoTechApp",
    "ExpirationInHours": 24
  }
}
```

### Frontend - .env (criar na raiz do frontend/)

```env
VITE_API_URL=http://localhost:5000/api
```

## 📚 Funcionalidades

### ✅ Implementadas

#### Backend
- ✅ Clean Architecture (Domain, Application, Infrastructure, API)
- ✅ Autenticação JWT
- ✅ Repository Pattern
- ✅ Entity Framework Core com MySQL
- ✅ Swagger/OpenAPI
- ✅ Middlewares (Exception, Tenant, RateLimit)
- ✅ Validação com FluentValidation
- ✅ Hash de senhas com BCrypt
- ✅ Multi-tenancy (suporte a múltiplos condomínios)

#### Frontend
- ✅ Layout responsivo com Sidebar colapsável
- ✅ Dashboard com estatísticas
- ✅ Sistema de autenticação
- ✅ Context API (App e Auth)
- ✅ Componentes reutilizáveis (Button, Card, Badge)
- ✅ Utilitários de formatação (moeda, data, CPF, CNPJ, etc)
- ✅ PWA (Service Worker configurado)
- ✅ Multi-tenancy

### 🔄 Principais Entidades

- **Condominio**: Dados do condomínio
- **Unidade**: Apartamentos/casas
- **Usuario**: Usuários do sistema
- **Morador**: Moradores das unidades
- **Boleto**: Boletos de cobrança
- **Lancamento**: Lançamentos financeiros (receitas/despesas)
- **Reserva**: Reservas de áreas comuns
- **AreaComum**: Áreas comuns (salão de festas, churrasqueira, etc)
- **Ocorrencia**: Ocorrências/chamados de manutenção
- **Visitante**: Controle de portaria
- **Assembleia**: Assembleias de condomínio
- **Votacao**: Votações de assembleia
- **Documento**: Documentos do condomínio

## 🔒 Autenticação

### Login Padrão (Desenvolvimento)

```
Email: admin@condotech.app
Senha: admin123
```

### Como fazer autenticação na API

1. Faça POST em `/api/auth/login` com email e senha
2. Receba o token JWT
3. Use o token em todas as requisições: `Authorization: Bearer {token}`

## 📱 PWA (Progressive Web App)

O frontend está configurado como PWA e pode ser instalado no dispositivo:

1. Acesse o frontend
2. Clique em "Instalar" no navegador
3. O app será instalado como aplicativo standalone

**Nota**: Adicione os ícones em `public/icons/` (192x192 e 512x512)

## 🗄️ Banco de Dados

### Criar Migration

```bash
cd CondoTech.API/src/CondoTech.API
dotnet ef migrations add NomeDaMigration --project ../CondoTech.Infrastructure
```

### Aplicar Migration

```bash
dotnet ef database update
```

### Reverter Migration

```bash
dotnet ef database update NomeDaMigrationAnterior
```

## 📖 API Endpoints

### Autenticação
- `POST /api/auth/login` - Login
- `POST /api/auth/register` - Registro
- `POST /api/auth/validate` - Validar token

### Condomínios
- `GET /api/condominios` - Listar
- `GET /api/condominios/{id}` - Buscar por ID
- `POST /api/condominios` - Criar (Admin)
- `PUT /api/condominios/{id}` - Atualizar
- `DELETE /api/condominios/{id}` - Deletar (Admin)
- `GET /api/condominios/{id}/dashboard` - Estatísticas

### Outros Endpoints
- Unidades
- Moradores
- Financeiro
- Boletos
- Reservas
- Ocorrências
- Portaria
- Assembleias

Documentação completa: `https://localhost:5001/swagger`

## 🧪 Testes

### Backend

```bash
cd CondoTech.API
dotnet test
```

### Frontend

```bash
cd frontend
npm test
```

## 📦 Build para Produção

### Backend

```bash
cd CondoTech.API/src/CondoTech.API
dotnet publish -c Release -o ./publish
```

### Frontend

```bash
cd frontend
npm run build
```

Os arquivos estarão em `frontend/dist`

## 🐳 Docker (Futuro)

```bash
docker-compose up -d
```

## 🤝 Contribuindo

1. Fork o projeto
2. Crie uma branch (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## 📝 Próximos Passos

- [ ] Implementar todos os endpoints da API
- [ ] Conectar frontend com backend
- [ ] Implementar autenticação real no frontend
- [ ] Adicionar mais páginas no frontend
- [ ] Implementar testes unitários e integração
- [ ] Configurar CI/CD
- [ ] Deploy em produção
- [ ] Implementar notificações push
- [ ] Integração com gateways de pagamento (Asaas, Iugu)
- [ ] Integração com WhatsApp/SMS
- [ ] Geração de relatórios em PDF

## 📄 Licença

Este projeto está sob a licença MIT.

## 👥 Equipe

- CondoTech Development Team

## 📞 Suporte

- Email: support@condotech.app
- Website: https://condotech.app

---

**Desenvolvido com ❤️ para facilitar a gestão de condomínios**
