# Loja de Jogos Físicos — ASP.NET Core MVC & API REST

Solução completa desenvolvida em **C# / .NET Core** utilizando arquitetura em camadas, persistência com **Entity Framework Core (Code-First)** e **PostgreSQL**, interface web em **ASP.NET Core MVC (Razor)** e exposição de recursos via **API RESTful** documentada com **Swagger**.

---

## 1. Identificação

* **Integrante:** Ítalo Rodrigues Boaventura
* **Disciplina:** Desenvolvimento em C# e .NET Core
* **Curso / Instituição:** Sistemas de Informação — UNIPAM
* **Domínio Escolhido:** Loja de Jogos Físicos (Jogos de Tabuleiro, Cartas e RPG)
* **Relacionamento 1:N:** `Categoria` (1) → `Jogo` (N)

---

## 2. Arquitetura da Solução

O projeto está organizado em quatro camadas com responsabilidades bem definidas:

* **`LojaJogos.Domain`**: Entidades de domínio (`Categoria`, `Jogo`), exceção personalizada (`RegraNegocioException`) e interfaces dos repositórios. Sem dependência de outros projetos.
* **`LojaJogos.Infrastructure`**: `AppDbContext`, mapeamentos Fluent API do relacionamento 1:N, histórico de Migrations (PostgreSQL) e implementação do Repository Pattern.
* **`LojaJogos.Application`**: Camada de serviços (`CategoriaService`, `JogoService`) responsável por todas as validações e regras de negócio.
* **`LojaJogos.Web`**: Interface Web MVC (Controllers e Views Razor com Tag Helpers), DTOs e endpoints da API RESTful com Swagger.

### Regras de Negócio Implementadas (`Application`)
1. **Integridade na Exclusão:** Impede a exclusão de uma `Categoria` caso existam `Jogos` vinculados a ela.
2. **Validação de Valores Limites:** Impede o cadastro ou atualização de um `Jogo` com `Preco <= 0`, `QuantidadeEstoque < 0`, `AnoLancamento` fora do intervalo válido ou `CategoriaId` inexistente.

---

## 3. Pré-requisitos e Comandos de Execução

Certifique-se de ter instalados em sua máquina:
* **.NET SDK** (8.0 ou superior)
* **PostgreSQL** em execução localmente
* **EF Core CLI** (`dotnet tool install --global dotnet-ef`)

### Passo a passo para executar

1. **Clone o repositório e acesse a pasta raiz:**
   ```bash
   git clone https://github.com/unipItalo/atividade-loja-fisica
   cd atividade-loja-fisica
   ```

2. **Verifique a string de conexão:**
   O arquivo `LojaJogos.Web/appsettings.json` está configurado com o padrão local:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=trabalho_dotnet;Username=postgres;Password=postgres"
   }
   ```
   *(Caso utilize outra senha no PostgreSQL local, ajuste via `dotnet user-secrets` sem alterar o arquivo versionado.)*

3. **Aplique as Migrations no PostgreSQL:**
   ```bash
   dotnet ef database update --project LojaJogos.Infrastructure --startup-project LojaJogos.Web
   ```

4. **Inicie a aplicação:**
   ```bash
   dotnet run --project LojaJogos.Web
   ```

5. **Acesse no navegador:**
   * **Interface Web (MVC):** `http://localhost:5000` *(ou a porta exibida no terminal)*
   * **Documentação da API (Swagger):** `http://localhost:5000/swagger`

---

## 4. Endpoints da API REST e Exemplos JSON

A API está disponível na rota base `/api/jogos` com suporte completo a CRUD e códigos HTTP semânticos (`200 OK`, `201 Created`, `400 Bad Request`, `404 Not Found`):

| Método | Rota | Descrição |
| :--- | :--- | :--- |
| `GET` | `/api/jogos` | Lista todos os jogos cadastrados com o nome da categoria |
| `GET` | `/api/jogos/{id}` | Busca um jogo específico pelo ID (`404` se inexistente) |
| `POST` | `/api/jogos` | Cadastra um novo jogo (`201 Created`) |
| `PUT` | `/api/jogos/{id}` | Atualiza os dados de um jogo existente (`200 OK`) |
| `DELETE` | `/api/jogos/{id}` | Remove um jogo existente (`200 OK`) |

> **Observação:** Antes de testar o `POST`, cadastre ao menos uma categoria pela interface web em `/Categorias` para utilizar um `categoriaId` válido.

### Exemplo de Requisição — `POST /api/jogos`
```json
{
  "nome": "Catan: O Jogo",
  "preco": 249.90,
  "quantidadeEstoque": 15,
  "anoLancamento": 1995,
  "categoriaId": 1
}
```

### Exemplo de Requisição — `PUT /api/jogos/1`
```json
{
  "nome": "Catan: O Jogo (Edição Revisada)",
  "preco": 269.90,
  "quantidadeEstoque": 10,
  "anoLancamento": 1995,
  "categoriaId": 1
}
```