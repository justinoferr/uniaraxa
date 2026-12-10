# Modelo de dados: Gerenciamento de livros

## Book (entidade de domínio)

| Campo | Tipo | Regras |
|-------|------|--------|
| Id | int | Gerado pelo repositório, sequencial a partir de 1; nunca reaproveitado após exclusão; o cliente não altera |
| Title | string | Obrigatório, sem espaços nas pontas, não pode ser só espaços |
| Author | string | Obrigatório, sem espaços nas pontas, não pode ser só espaços |
| PublicationYear | int | Maior que zero e não maior que o ano atual |
| Available | bool | Disponibilidade no acervo |

Unicidade: não pode haver dois livros com o mesmo `Title` e `Author`, ignorando maiúsculas e
minúsculas.

Correspondência com o enunciado: `Book` = Livro, `Title` = Titulo, `Author` = Autor,
`PublicationYear` = AnoPublicacao, `Available` = Disponivel.

## DTOs (Application)

- **BookRequest**: `Title`, `Author`, `PublicationYear`, `Available` (usado no POST e no PUT; sem
  id).
- **BookResponse**: `Id`, `Title`, `Author`, `PublicationYear`, `Available`.
