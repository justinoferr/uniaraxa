# Contrato: API de livros

Rota base: `/api/livros`. Corpo em JSON. Erros em `application/problem+json`.

| Método | Rota | Corpo | Sucesso | Erros |
|--------|------|-------|---------|-------|
| GET | `/api/livros` | - | 200 `BookResponse[]` (lista vazia se não houver livros) | - |
| GET | `/api/livros/{id}` | - | 200 `BookResponse` | 404 |
| POST | `/api/livros` | `BookRequest` | 201 `BookResponse` + `Location` | 400, 409 |
| PUT | `/api/livros/{id}` | `BookRequest` | 204 | 400, 404, 409 |
| DELETE | `/api/livros/{id}` | - | 204 | 404 |

`BookRequest`:

```json
{ "title": "Dom Casmurro", "author": "Machado de Assis", "publicationYear": 1899, "available": true }
```
