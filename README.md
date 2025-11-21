# Agenda API (Backend)

Projeto backend em .NET 8 para desafio de CRUD de agenda (Contacts) com autenticação JWT.

Principais pontos implementados:
- .NET 8 Web API
- EF Core com Pomelo MySQL
- Repositórios, services, controllers e injeção de dependência
- AutoMapper
- FluentValidation
- Autenticação JWT (endpoints: /api/auth/register, /api/auth/login)
- Swagger (com suporte a Bearer token)

Como usar (local):

1. Atualize `appsettings.json` com sua connection string para MySQL (exemplo):

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=db_agenda;User=root;Password=Senha_Muito_Forte_implementada;"
}
```

2. Restore e rodar (PowerShell):

```powershell
cd AgendaCrud/backend/Agenda.Api
dotnet restore
dotnet build
dotnet ef migrations add InitialCreate -s . -p .
dotnet ef database update -s . -p .
dotnet run
```

3. Acesse Swagger: `https://localhost:5001/swagger`

Observações:
- Se não quiser rodar MySQL, troque a connection string para um SQLite local para testes rápidos.
- Próximo passo: criar o frontend Vue 3 + PrimeVue e os testes unitários xUnit.

### Ambiente & Banco Local

- A API permite sobrescrever a connection string do banco usando a variável de ambiente `DEFAULT_CONNECTION` (útil para CI ou sobrescritas locais).
- Se nenhuma connection string estiver configurada (nem no arquivo de configuração nem via variável de ambiente), a aplicação utiliza um arquivo SQLite local `agenda_dev.db` como fallback para facilitar o desenvolvimento local.

Exemplos em PowerShell (a partir da raiz do projeto `AgendaCrud/backend/Agenda.Api`):

```powershell
# Define a connection string MySQL para a sessão atual
$env:DEFAULT_CONNECTION = "Server=127.0.0.1;Port=3306;Database=db_agenda_project;User=root;Password=;"

# Ou use explicitamente SQLite (arquivo local)
$env:DEFAULT_CONNECTION = "Data Source=agenda_dev.db"

# Rodar migrações (se estiver usando o fallback SQLite você ainda pode rodar migrações EF contra o arquivo)
dotnet ef migrations add InitialCreate -s . -p .
dotnet ef database update -s . -p .

# Rodar a API
dotnet run
```

Arquivos:

- `appsettings.json` — exemplo de configuração padrão (contém `Jwt` e `ConnectionStrings`).
- `appsettings.Development.json.example` — copie e preencha para desenvolvimento local ou use variáveis de ambiente.

Observações:

- Se você não tem Docker ou MySQL instalados, use o fallback para SQLite para rodar e testar a API localmente com rapidez.
- Garanta que `Jwt:Key` esteja configurado (no arquivo de configuração ou via variável de ambiente) antes de habilitar autenticação em produção.
