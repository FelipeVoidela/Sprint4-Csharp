# Sprint 4 – ASP.NET Core Web API (.NET 8)

Projeto Web API desenvolvido com **Entity Framework Core (PostgreSQL)**, oferecendo CRUD completo, consultas LINQ avançadas e integração com a API externa **ViaCEP**.

---

## Tecnologias Utilizadas

* **.NET 8 / C# 12**
* **ASP.NET Core Web API** (com **Swagger** para documentação)
* **Entity Framework Core** + **Npgsql** (PostgreSQL)
* **LINQ** (filtros, ordenação e relacionamentos)
* **IHttpClientFactory** (para consumo de APIs externas)

---

## Estrutura do Projeto

```
sprint4-c#/
│
├── Program.cs                  → Configuração de serviços e pipeline (Swagger, Controllers, HttpClient, DbContext)
├── Data/
│   └── AppDbContext.cs         → DbContext com configuração PostgreSQL e DbSets
│
├── Models/
│   ├── Cliente.cs              → Entidade Cliente
│   └── Instituicao.cs          → Entidade Instituição
│
├── Controllers/
│   ├── ClientesController.cs   → CRUD + filtros LINQ
│   ├── InstituicoesController.cs → CRUD + filtro por nome
│   └── ExternosController.cs   → Integração com API ViaCEP
│
├── Migrations/
│   ├── *                       → Migrações geradas automaticamente
│   └── DbInitializer.cs        → Seed inicial de dados
│
└── appsettings.Development.json → Configurações de ambiente
```

---

## Funcionalidades Implementadas

* CRUD completo com **ASP.NET Core Web API** e **Entity Framework Core**
* Consultas e filtros com **LINQ**:

  * Filtro por **nome**, **email** e **instituição**
  * Ordenação dinâmica (`orderBy`)
  * Uso de **Include** e **Like**
* Integração com **API externa ViaCEP** (consulta de endereço por CEP)

---

## Configuração do Projeto

### Pré-requisitos

* **.NET 8 SDK**
* **PostgreSQL** em execução local

### 🔗 String de Conexão

O `AppDbContext` tenta ler a configuração `ConnectionStrings:Default` (ou `DefaultConnection`).
Caso não exista, é utilizado o fallback padrão:

```
Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=sprint4_db
```

Para personalizar, crie ou edite o arquivo `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=sprint4_db"
  }
}
```

---

## Como Executar

1. Restaurar dependências e compilar:

   ```bash
   dotnet build
   ```

2. Executar o projeto:

   ```bash
   dotnet run --project sprint4-c#/sprint4-c#.csproj
   ```

3. Acessar o **Swagger** em:

   ```
   https://localhost:xxxxx/swagger
   ```

> Ao iniciar, o projeto cria automaticamente o banco (EnsureCreated) e realiza um *seed* básico com instituições e clientes de exemplo.

---

## Endpoints Principais

### Clientes – `/api/clientes`

| Método     | Endpoint             | Descrição                                                                       |
| ---------- | -------------------- | ------------------------------------------------------------------------------- |
| **GET**    | `/api/clientes`      | Lista clientes (filtros opcionais: `nome`, `email`, `instituicaoId`, `orderBy`) |
| **GET**    | `/api/clientes/{id}` | Retorna cliente por ID                                                          |
| **POST**   | `/api/clientes`      | Cria novo cliente                                                               |
| **PUT**    | `/api/clientes/{id}` | Atualiza cliente existente                                                      |
| **DELETE** | `/api/clientes/{id}` | Remove cliente                                                                  |

**Exemplo de body (POST):**

```json
{
  "nome": "Ana",
  "email": "ana@example.com",
  "telefone": "+55 11 9999-0000",
  "instituicaoId": 1
}
```

---

### Instituições – `/api/instituicoes`

| Método     | Endpoint                 | Descrição                                    |
| ---------- | ------------------------ | -------------------------------------------- |
| **GET**    | `/api/instituicoes`      | Lista instituições (filtro opcional: `nome`) |
| **GET**    | `/api/instituicoes/{id}` | Retorna instituição por ID                   |
| **POST**   | `/api/instituicoes`      | Cria nova instituição                        |
| **PUT**    | `/api/instituicoes/{id}` | Atualiza instituição                         |
| **DELETE** | `/api/instituicoes/{id}` | Remove instituição                           |

---

### Integração Externa – **ViaCEP**

| Método  | Endpoint                     | Descrição                                                        |
| ------- | ---------------------------- | ---------------------------------------------------------------- |
| **GET** | `/api/externos/viacep/{cep}` | Consulta endereço por CEP (ex.: `/api/externos/viacep/01001000`) |

---

## Observações

* Swagger habilitado em ambiente de desenvolvimento.
* Documentação XML pode ser incluída na build (para comentários automáticos).
* Para usar migrações completas (em vez de EnsureCreated):

  ```bash
  dotnet ef migrations add InitialCreate
  dotnet ef database update
  ```

---

## Licença

Uso **acadêmico e didático** apenas.

# NOMES

Felipe Voidela Toledo - 98595

Kayky Oliveira Schunck - 99756

Leonardo Schunck Rainha - 99902

Paulo Lopes Junior - 551137

Ricardo Augusto de Matos Filho - 95906