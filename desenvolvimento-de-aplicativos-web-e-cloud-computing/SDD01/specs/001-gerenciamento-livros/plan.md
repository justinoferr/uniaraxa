# Plano de implementação: Gerenciamento de livros

**Branch**: `001-gerenciamento-livros` | **Data**: 2026-12-09 | **Especificação**: [spec.md](spec.md)

## Resumo

API REST para cadastrar, listar, consultar, atualizar e excluir livros. ASP.NET Core Web API com
Controllers em .NET 10, dividida em quatro projetos (DDD simplificado). A entidade `Book` valida os
próprios dados, o serviço da Application garante unicidade e existência, e um repositório em
memória registrado como singleton mantém os livros entre requisições. O serviço também é
singleton e faz verificação e gravação juntas, para não entrar duplicado em requisições simultâneas. Os erros viram respostas
`ProblemDetails` com 400, 404 e 409.

## Contexto técnico

**Linguagem/Versão**: C# 14 / .NET 10
**Dependências principais**: ASP.NET Core (Controllers), Microsoft.AspNetCore.OpenApi
**Armazenamento**: `List<Book>` em memória dentro de um repositório singleton, protegida por lock
**Testes**: requisições manuais pelo arquivo `Biblioteca.API.http` ou Postman
**Plataforma**: qualquer sistema com o runtime do .NET 10
**Tipo de projeto**: serviço web (API REST)
**Desempenho**: não é crítico; acervo pequeno
**Restrições**: sem banco de dados, sem Entity Framework, sem autenticação, sem interface gráfica
**Escopo**: uma entidade, cinco endpoints

## Verificação da constituição

| Princípio | Verificação | Status |
|-----------|-------------|--------|
| I. Código simples | Uma entidade, um serviço, um repositório, um controller, dois DTOs | OK |
| II. Separação de responsabilidades | Domain sem referências; Application e Infrastructure só referenciam Domain; API referencia as duas | OK |
| III. Repository Pattern e DI | `IBookRepository` no Domain, `BookRepository` na Infrastructure, tudo registrado no `Program.cs` | OK |
| IV. Validação das regras | Regras de campo na `Book`, unicidade e existência no `BookService`, DTOs na borda da API | OK |
| V. HTTP e documentação | 200/201/204/400/404/409 conforme contrato, OpenAPI nativo, README | OK |

Nova verificação após o design: OK, sem violações.

## Estrutura

### Documentação

```text
specs/001-gerenciamento-livros/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── api-livros.md
└── tasks.md
```

### Código-fonte

```text
Biblioteca.slnx
Biblioteca.Domain/
├── Entities/Book.cs
├── Exceptions/DomainValidationException.cs
└── Interfaces/IBookRepository.cs
Biblioteca.Application/
├── DTOs/BookRequest.cs
├── DTOs/BookResponse.cs
├── Exceptions/BookNotFoundException.cs
├── Exceptions/DuplicateBookException.cs
└── Services/IBookService.cs, BookService.cs
Biblioteca.Infrastructure/
└── Repositories/BookRepository.cs
Biblioteca.API/
├── Controllers/BooksController.cs
├── ExceptionHandling/ProblemDetailsExceptionHandler.cs
├── Program.cs
└── Biblioteca.API.http
```

**Decisão de estrutura**: os quatro projetos da seção 3.5 do enunciado. Classes, métodos e
variáveis em inglês. Referências: Application → Domain, Infrastructure → Domain, API → Application
e Infrastructure.

## Controle de complexidade

Sem violações para justificar.
