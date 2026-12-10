# API Biblioteca

API REST para gerenciar os livros de uma biblioteca, desenvolvida com Spec-Driven Development usando
o GitHub Spec Kit.

## Requisitos

- .NET 10 SDK

## Como executar

```bash
dotnet build
dotnet run --project Biblioteca.API
```

A API sobe na URL mostrada no console (`http://localhost:5248` por padrão).
No ambiente Development o documento OpenAPI fica em `/openapi/v1.json`.
O arquivo `Biblioteca.API/Biblioteca.API.http` tem requisições prontas para todos os cenários.

## Endpoints

| Método | Rota | Sucesso | Erros |
|--------|------|---------|-------|
| GET | `/api/livros` | 200 | - |
| GET | `/api/livros/{id}` | 200 | 404 |
| POST | `/api/livros` | 201 | 400, 409 |
| PUT | `/api/livros/{id}` | 204 | 400, 404, 409 |
| DELETE | `/api/livros/{id}` | 204 | 404 |

Corpo do POST e do PUT:

```json
{ "title": "Dom Casmurro", "author": "Machado de Assis", "publicationYear": 1899, "available": true }
```

## Estrutura

| Projeto | Responsabilidade |
|---------|------------------|
| `Biblioteca.Domain` | Entidade `Book`, suas regras e `IBookRepository` |
| `Biblioteca.Application` | `BookService`, DTOs e casos de uso |
| `Biblioteca.Infrastructure` | `BookRepository` com lista em memória |
| `Biblioteca.API` | Controller, tratamento de erros e injeção de dependência |

Os dados ficam em memória enquanto a aplicação roda e são perdidos ao reiniciar.

## Documentos do Spec Kit

- Constituição: `.specify/memory/constitution.md`
- Especificação, esclarecimentos, plano, tarefas e análise: `specs/001-gerenciamento-livros/`
- Respostas teóricas e relato: `respostas.md`
