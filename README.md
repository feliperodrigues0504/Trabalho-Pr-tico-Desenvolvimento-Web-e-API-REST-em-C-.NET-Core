# 🔧 Oficina Mecânica — Trabalho Prático (C# / .NET Core)

[![CI](https://github.com/feliperodrigues0504/Trabalho-Pr-tico-Desenvolvimento-Web-e-API-REST-em-C-.NET-Core/actions/workflows/ci.yml/badge.svg)](https://github.com/feliperodrigues0504/Trabalho-Pr-tico-Desenvolvimento-Web-e-API-REST-em-C-.NET-Core/actions/workflows/ci.yml)

Trabalho Prático da disciplina **Desenvolvimento em C# e .NET Core** — Sistemas de Informação — UNIPAM.

Solução em **.NET 10** com arquitetura em camadas, persistência em **PostgreSQL** via **Entity Framework Core (Code-First)**, interface web em **ASP.NET Core MVC (Razor)** e **API REST**.

---

## 1. Identificação

| | |
|---|---|
| **Integrantes** | Felipe Rodrigues Santana<br>Roberto Souto Junior |
| **Domínio escolhido** | Oficina Mecânica |
| **Entidade pai (1)** | `Veiculo` |
| **Entidade filha (N)** | `OrdemServico` |

Um **Veículo** pode ter várias **Ordens de Serviço**. Cada Ordem de Serviço pertence a um único Veículo.

---

## 2. Comandos de Execução

### Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- PostgreSQL rodando em `localhost:5432`, com usuário `postgres` e senha `postgres`
- Ferramenta do EF Core (`dotnet-ef`)

A string de conexão fica em `src/OficinaMecanica.Web/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=trabalho_dotnet;Username=postgres;Password=postgres"
}
```

> Se a senha do seu PostgreSQL for outra, altere apenas o `Password=` nesse arquivo.
> O banco `trabalho_dotnet` é criado automaticamente pelo comando de migration.

### Passo a passo (execute a partir da raiz do repositório)

```bash
# 1. Clonar o repositório e entrar na pasta
git clone https://github.com/feliperodrigues0504/Trabalho-Pr-tico-Desenvolvimento-Web-e-API-REST-em-C-.NET-Core.git
cd Trabalho-Pr-tico-Desenvolvimento-Web-e-API-REST-em-C-.NET-Core

# 2. Instalar a ferramenta do Entity Framework (apenas se ainda não tiver)
dotnet tool install --global dotnet-ef

# 3. Restaurar os pacotes
dotnet restore

# 4. Aplicar as migrations (cria o banco, as tabelas e os dados iniciais)
dotnet ef database update --project src/OficinaMecanica.Infrastructure --startup-project src/OficinaMecanica.Web

# 5. Iniciar a aplicação
dotnet run --project src/OficinaMecanica.Web
```

Depois de iniciar, acesse:

| O quê | URL |
|---|---|
| Interface Web (MVC) | http://localhost:5080 |
| Swagger (API REST) | http://localhost:5080/swagger |

> Para rodar os testes automatizados, que não precisam do PostgreSQL: `dotnet test` (detalhes na seção 8).

---

## 3. Exemplos de Requisição JSON (API REST)

A migration já cadastra **3 veículos e 3 ordens de serviço com IDs fixos**. Por isso os exemplos abaixo funcionam direto, sem precisar copiar IDs.

| Registro inicial | ID |
|---|---|
| Veículo **Fiat Uno** (ABC1D23), com 2 OS | `a1b2c3d4-0001-4000-8000-000000000001` |
| Veículo **Volkswagen Gol** (BRA2E19), com 1 OS | `a1b2c3d4-0002-4000-8000-000000000002` |
| Veículo **Chevrolet Onix** (QWE4567), sem OS | `a1b2c3d4-0003-4000-8000-000000000003` |
| OS "Troca de óleo e filtro de óleo" (Uno) | `b1b2c3d4-0001-4000-8000-000000000001` |
| OS "Alinhamento e balanceamento" (Uno) | `b1b2c3d4-0002-4000-8000-000000000002` |
| OS "Revisão do sistema de freios" (Gol) | `b1b2c3d4-0003-4000-8000-000000000003` |

### POST `/api/OrdensServico` — retorna **201 Created**

```json
{
  "descricao": "Troca das pastilhas de freio dianteiras",
  "valor": 350.00,
  "veiculoId": "a1b2c3d4-0003-4000-8000-000000000003"
}
```

> O campo `dataEntrada` (formato `"yyyy-MM-dd"`) é **opcional**. Se não for enviado, a data de hoje é usada.
> Se for enviado, não pode ser uma data passada (regra RN05).

### PUT `/api/OrdensServico/b1b2c3d4-0001-4000-8000-000000000001` — retorna **200 OK**

```json
{
  "descricao": "Troca de óleo, filtro de óleo e filtro de ar",
  "dataEntrada": "2026-12-01",
  "valor": 230.00,
  "veiculoId": "a1b2c3d4-0001-4000-8000-000000000001"
}
```

### POST `/api/Veiculos` (entidade pai) — retorna **201 Created**

```json
{
  "placa": "XYZ9A87",
  "modelo": "Toyota Corolla",
  "ano": 2021,
  "proprietario": "Ana Beatriz Rocha"
}
```

### PUT `/api/Veiculos/a1b2c3d4-0003-4000-8000-000000000003` — retorna **200 OK**

```json
{
  "placa": "QWE4567",
  "modelo": "Chevrolet Onix Plus",
  "ano": 2023,
  "proprietario": "João Pedro Alves"
}
```

### Arquivo `.http`

O arquivo [`src/OficinaMecanica.Web/OficinaMecanica.Web.http`](src/OficinaMecanica.Web/OficinaMecanica.Web.http) tem **todas as requisições prontas**: os casos de sucesso e os casos de erro (400 e 404) de cada regra de negócio. Ele pode ser usado no VS Code (extensão *REST Client*), no Visual Studio ou no Rider.

---

## 4. Endpoints da API REST

Os controllers usam `[ApiController]` e `[Route("api/[controller]")]`.

### Entidade filha — `/api/OrdensServico`

| Método | Rota | Sucesso | Erros |
|---|---|---|---|
| GET | `/api/OrdensServico` | 200 OK | — |
| GET | `/api/OrdensServico/{id}` | 200 OK | 404 Not Found |
| POST | `/api/OrdensServico` | **201 Created**, com o header `Location` | 400 Bad Request |
| PUT | `/api/OrdensServico/{id}` | 200 OK | 400 Bad Request / 404 Not Found |
| DELETE | `/api/OrdensServico/{id}` | 204 No Content | 404 Not Found |

### Entidade pai — `/api/Veiculos` (opcional)

| Método | Rota | Sucesso | Erros |
|---|---|---|---|
| GET | `/api/Veiculos` | 200 OK | — |
| GET | `/api/Veiculos/{id}` | 200 OK | 404 Not Found |
| POST | `/api/Veiculos` | **201 Created** | 400 Bad Request |
| PUT | `/api/Veiculos/{id}` | 200 OK | 400 Bad Request / 404 Not Found |
| DELETE | `/api/Veiculos/{id}` | 204 No Content | 400 Bad Request (RN01) / 404 Not Found |

---

## 5. Arquitetura da Solução

```
OficinaMecanica.slnx
└── src/
    ├── OficinaMecanica.Domain           → Class Library (não depende de nenhum projeto)
    │   ├── Entities/                    → Veiculo, OrdemServico
    │   ├── Interfaces/                  → IRepository<T>, IVeiculoRepository, IOrdemServicoRepository, IUnitOfWork
    │   └── Exceptions/                  → RegraNegocioException, EntidadeNaoEncontradaException
    │
    ├── OficinaMecanica.Infrastructure   → Class Library (depende de Domain)
    │   ├── Data/AppDbContext.cs         → DbContext
    │   ├── Data/Configurations/         → Mapeamentos Fluent API (tabelas, colunas, FK 1:N, seed)
    │   ├── Migrations/                  → Migrations do PostgreSQL (Code-First)
    │   ├── Repositories/                → RepositoryBase<T>, VeiculoRepository, OrdemServicoRepository
    │   └── Utils/UnitOfWork.cs
    │
    ├── OficinaMecanica.Application      → Class Library (depende de Domain)
    │   ├── Services/                    → VeiculoAppService, OrdemServicoAppService (REGRAS DE NEGÓCIO)
    │   ├── DTOs/                        → DTOs de requisição e resposta
    │   └── Mappings/                    → Conversão de entidade para DTO
    │
    └── OficinaMecanica.Web              → ASP.NET Core MVC (depende das 3 camadas)
        ├── Controllers/                 → Controllers MVC (Veiculos, OrdensServico, Home)
        ├── Controllers/Api/             → Controllers da API REST
        ├── Models/ViewModels/           → ViewModels dos formulários
        └── Views/                       → Views Razor (.cshtml) com Tag Helpers
```

As dependências seguem o sentido `Web → Application → Domain ← Infrastructure`. O projeto Web referencia a Infrastructure apenas para registrar a injeção de dependência.

### Modelo de dados

| `Veiculo` (tabela `veiculos`) | Tipo | | `OrdemServico` (tabela `ordens_servico`) | Tipo |
|---|---|---|---|---|
| `Id` | Guid (PK) | | `Id` | Guid (PK) |
| `Placa` | string (única) | | `Descricao` | string |
| `Modelo` | string | | `DataEntrada` | DateOnly (`date`) |
| `Ano` | int | | `Valor` | decimal (`numeric(10,2)`) |
| `Proprietario` | string | | `VeiculoId` | Guid (**FK**) |
| `OrdensServico` | navegação (1:N) | | `Veiculo` | navegação |

O relacionamento é configurado em `OrdemServicoConfiguration` com `HasOne(o => o.Veiculo).WithMany(v => v.OrdensServico).HasForeignKey(o => o.VeiculoId)` e `DeleteBehavior.Restrict`.

---

## 6. Regras de Negócio (camada Application/Service)

Todas as regras ficam nos serviços da camada **Application**, e não nos Controllers. Quando uma regra é violada, o serviço lança uma `RegraNegocioException`, que é tratada assim:

- **no MVC**, a mensagem aparece na tela (no resumo de validação do formulário ou num alerta);
- **na API**, a resposta é **400 Bad Request** com `{ "erro": "mensagem" }`.

| # | Regra | Onde |
|---|---|---|
| RN01 | Não é permitido **excluir um veículo** que tenha ordens de serviço vinculadas | `VeiculoAppService.ExcluirAsync` |
| RN02 | O **ano do veículo** deve estar entre 1950 e o ano atual + 1 | `VeiculoAppService.ValidarAsync` |
| RN03 | A **placa** deve estar no padrão antigo (ABC1234) ou Mercosul (ABC1D23) e **não pode se repetir** | `VeiculoAppService.ValidarAsync` |
| RN04 | O **valor** da ordem de serviço deve ser **maior que zero** (não aceita valor negativo ou zerado) | `OrdemServicoAppService.ValidarValor` |
| RN05 | A **data de entrada** da OS **não pode ser retroativa** | `OrdemServicoAppService.ValidarDataNaoRetroativa` |
| RN06 | A OS deve estar vinculada a um **veículo existente** | `OrdemServicoAppService.ValidarVeiculoExistenteAsync` |

---

## 7. Interface Web (MVC)

| Tela | Rota |
|---|---|
| Início (resumo) | `/` |
| Veículos: listar, cadastrar, editar, excluir e detalhes | `/Veiculos` |
| Ordens de Serviço: listar, cadastrar, editar e excluir | `/OrdensServico` |

- A **listagem de Ordens de Serviço** mostra o modelo e a placa do veículo (entidade pai), carregados com `.Include(o => o.Veiculo)`.
- Os formulários de **cadastro e edição de OS** usam um `<select>` preenchido com um `SelectList` de veículos.
- As Views usam os Tag Helpers `asp-for`, `asp-action`, `asp-controller`, `asp-route-id`, `asp-items` e `asp-validation-for`.
- A exclusão passa por uma página de confirmação e é feita via POST com token antiforgery.

---

## 8. Testes Automatizados

O projeto `tests/OficinaMecanica.Tests` (xUnit) tem **97 testes**. Eles **não precisam do PostgreSQL**: usam o mesmo `AppDbContext` e os mesmos mapeamentos sobre um **SQLite em memória**, criado do zero para cada teste e já com os dados iniciais da migration (os IDs fixos da seção 3).

```bash
# a partir da raiz do repositório
dotnet test
```

```
tests/OficinaMecanica.Tests
├── Apoio/        → banco SQLite em memória, WebApplicationFactory e IDs dos dados iniciais
├── Servicos/     → regras de negócio na camada Application (VeiculoAppService, OrdemServicoAppService)
├── Api/          → endpoints da API REST, por HTTP, com os mesmos JSON deste README
└── Web/          → telas MVC (abrem, gravam e mostram as mensagens das regras) e Swagger
```

- **Serviços:** chamam os serviços direto, com os repositórios reais, e conferem cada regra (inclusive os limites, como o ano 1950 e o valor 0,01).
- **API e telas:** sobem a aplicação inteira (o mesmo `Program.cs`) com `WebApplicationFactory`, trocando só o PostgreSQL pelo SQLite. Conferem os códigos 200, 201 (com o header `Location`), 204, 400 e 404. Os formulários MVC são enviados com o token antiforgery, como faz o navegador.

| Regra | Serviço (`Servicos/`) | API (`Api/`) | Tela (`Web/`) |
|---|:-:|:-:|:-:|
| RN01 · não excluir veículo com OS | ✓ | ✓ | ✓ |
| RN02 · ano entre 1950 e o ano atual + 1 | ✓ | ✓ | |
| RN03 · placa válida e única | ✓ | ✓ | |
| RN04 · valor maior que zero | ✓ | ✓ | |
| RN05 · data de entrada não retroativa | ✓ | ✓ | ✓ |
| RN06 · OS ligada a um veículo existente | ✓ | ✓ | |

### Integração contínua (GitHub Actions)

O workflow [`.github/workflows/ci.yml`](.github/workflows/ci.yml) compila a solução e roda os testes a cada push na `main` e em todo pull request. O resultado aparece na aba **Actions** do GitHub e no selo do topo deste README.

---

## 9. Tecnologias

- .NET 10 / C#
- ASP.NET Core MVC (Razor) + Bootstrap 5
- Entity Framework Core 10 + Npgsql (PostgreSQL)
- OpenAPI + Swagger UI (Swashbuckle)
- xUnit + `WebApplicationFactory` + SQLite em memória (testes automatizados)
- GitHub Actions (integração contínua)
