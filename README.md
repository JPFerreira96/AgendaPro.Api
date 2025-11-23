# Agenda API (Backend)

Projeto backend em **.NET 8** para o desafio de CRUD de agenda de contatos com autenticação JWT.

A ideia é simples: uma API limpa, organizada em camadas, preparada para **MySQL** (ou **SQLite** em modo dev) e fácil de rodar em qualquer máquina ou container.

---

## Tecnologias e arquitetura

- **.NET 8 Web API**
- **Entity Framework Core** com **Pomelo MySQL**
- Padrões:
  - Controllers → Services → Repositories
  - DTOs + AutoMapper
  - Injeção de dependência via `Program.cs`
- **FluentValidation** (validações na borda da API)
- **Autenticação JWT**
  - `POST /api/auth/register`
  - `POST /api/auth/login`
- **Swagger** com suporte a Bearer token
- **Serilog** para logging estruturado

---

## Como rodar localmente (sem Docker)

### 1. Configurar a connection string

Você pode usar **MySQL** ou deixar o fallback em **SQLite**.

Por padrão, a API tenta ler a connection string na seguinte ordem:

1. Variável de ambiente `DEFAULT_CONNECTION`
2. `ConnectionStrings:DefaultConnection` em `appsettings*.json`
3. Fallback automático para `Data Source=agenda_dev.db` (SQLite) se nada for definido

Exemplo de `appsettings.Development.json` (somente exemplo, sem senha real):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=db_agenda;User=agenda_user;Password=CHANGEME"
  },
  "Jwt": {
    "Key": "CHANGEME_JWT_KEY",
    "Issuer": "Agenda.Api",
    "Audience": "Agenda.Api",
    "ExpiresInMinutes": 60
  }
}
```

Você também pode definir a connection string apenas para a sessão atual do terminal (exemplo em PowerShell):

```powershell
$env:DEFAULT_CONNECTION = "Server=127.0.0.1;Port=3306;Database=db_agenda;User=agenda_user;Password=SUA_SENHA_AQUI"
```

---

### 2. Preparar o banco de dados (MySQL via script SQL)

O backend utiliza **MySQL** para armazenar usuários e contatos.

O script de criação do schema está em:

```text
src/sql/schema_mysql.sql
```

Ele cria:

- Banco `db_agenda`;
- Tabela `Users`;
- Tabela `Contacts` (relacionada a `Users` com `ON DELETE CASCADE`).

Você pode executar esse script de duas formas:

**Via terminal MySQL:**

```bash
mysql -u agenda_user -p
```

E dentro do cliente MySQL:

```sql
SOURCE /caminho/absoluto/até/sql/schema_mysql.sql;
```

**Ou via cliente gráfico** (MySQL Workbench, DBeaver, etc.):  
abra o conteúdo de `sql/schema_mysql.sql` e execute.

---

### 3. (Opcional) Criar o banco via migrations do EF Core

Se preferir trabalhar com migrations:

```powershell
cd Agenda.Api

dotnet restore
dotnet build

dotnet ef migrations add InitialCreate
dotnet ef database update
```

As migrations usarão a connection string configurada (variável de ambiente ou `appsettings*.json`).

---

### 4. Subir a API

Depois de configurar o banco e a connection string:

```powershell
cd Agenda.Api
dotnet run
```

A API ficará disponível nas portas configuradas pelo `launchSettings.json`.  
Exemplo comum em desenvolvimento:

- Swagger em `http://localhost:5000/swagger`  
  ou  
- `https://localhost:5001/swagger` (se HTTPS estiver habilitado)

---

## Ambiente & Banco Local

- A API permite sobrescrever a connection string usando a variável de ambiente `DEFAULT_CONNECTION` (útil para CI, Docker ou ajustes locais).
- Se nenhuma connection string estiver configurada, a aplicação utiliza um arquivo SQLite local `agenda_dev.db` como fallback para facilitar o desenvolvimento rápido.

Arquivos relevantes:

- `appsettings.json` — exemplo de configuração padrão (`Jwt`, `ConnectionStrings` etc.).
- `appsettings.Development.json.example` — pode ser usado como base para o seu `appsettings.Development.json`.
- `sql/schema_mysql.sql` — script de criação do banco `db_agenda`, incluindo tabelas `Users` e `Contacts`.

Observações:

- Não há nenhuma senha real commitada no repositório: a ideia é sempre usar **variáveis de ambiente** ou um `appsettings.Development.json` local (não versionado) para segredos.
- Se você não tiver MySQL instalado, pode usar o fallback para SQLite (`agenda_dev.db`) apenas ajustando a connection string.
- Garanta que `Jwt:Key` (ou `Jwt__Key` via ambiente) esteja configurado antes de rodar a API com autenticação habilitada.
