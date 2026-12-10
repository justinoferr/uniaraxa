# Guia rápido: Gerenciamento de livros

```bash
dotnet build
dotnet run --project Biblioteca.API
```

1. `POST /api/livros` com corpo válido → 201 e o livro com `id`.
2. `GET /api/livros` → 200 com a lista.
3. `POST` com o mesmo título e autor em outra caixa → 409.
4. `POST` com título `"   "` ou ano `0` → 400.
5. `PUT /api/livros/1` com dados novos → 204; `GET /api/livros/1` mostra a mudança.
6. `DELETE /api/livros/1` → 204; `GET /api/livros/1` → 404.

O documento OpenAPI fica em `/openapi/v1.json` no ambiente Development.
