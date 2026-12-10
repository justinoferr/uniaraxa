# Pesquisa: Gerenciamento de livros

## Manter os dados entre requisições

- **Decisão**: registrar o `BookRepository` como singleton com uma `List<Book>` e o último id.
- **Motivo**: um repositório scoped ou transient seria recriado a cada requisição e perderia os
  dados.
- **Alternativa descartada**: lista estática (estado global escondido, difícil de trocar).

## Acesso concorrente

- **Decisão**: toda operação do repositório roda dentro de um `lock` num objeto privado, e o
  `BookService` também é singleton, com Add, Update e Delete dentro do seu próprio `lock`.
- **Motivo**: `List<T>` não é thread-safe e o singleton é compartilhado por todas as requisições.
  O lock do serviço faz da verificação de duplicidade e da gravação um passo só (achado I1 da
  análise).
- **Alternativa descartada**: `ConcurrentDictionary` (não mantém a ordem de inserção sem esforço
  extra; o lock é mais simples para esse tamanho).

## Onde fica cada regra

- **Decisão**: regras de título, autor e ano no construtor da `Book`; duplicidade e existência no
  `BookService`.
- **Motivo**: a entidade nunca fica com dados inválidos; regras que precisam do acervo inteiro
  precisam do repositório, que a entidade não conhece.

## Erros para HTTP

- **Decisão**: um único `IExceptionHandler` converte as exceções em `ProblemDetails`:
  `DomainValidationException` → 400, `BookNotFoundException` → 404,
  `DuplicateBookException` → 409.
- **Motivo**: os controllers ficam sem try/catch e todo erro tem o mesmo formato.
- **Alternativa descartada**: objetos de resultado no serviço (mais tipos sem ganho aqui).

## Corpo ausente ou tipo errado

- **Decisão**: usar a validação automática do `[ApiController]`, que responde 400.

## Documentação da API

- **Decisão**: OpenAPI nativo (`AddOpenApi` / `MapOpenApi`).
- **Motivo**: é o padrão do .NET 10 e não precisa de pacote de terceiros.
