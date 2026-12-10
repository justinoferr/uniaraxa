# Tarefas: Gerenciamento de livros

**Entrada**: documentos de design em `/specs/001-gerenciamento-livros/`
**Pré-requisitos**: plan.md, spec.md, research.md, data-model.md, contracts/api-livros.md

**Testes**: não solicitados; cada história é verificada manualmente com `Biblioteca.API/Biblioteca.API.http`.

## Formato: `[ID] [P?] [História] Descrição`

## Fase 1: Preparação

- [ ] T001 Criar a solução `Biblioteca.slnx` e os projetos `Biblioteca.Domain`, `Biblioteca.Application`, `Biblioteca.Infrastructure` (class libraries) e `Biblioteca.API` (Web API com Controllers), todos em .NET 10
- [ ] T002 Adicionar as referências: Application → Domain, Infrastructure → Domain, API → Application e Infrastructure; remover os arquivos de exemplo do template
- [ ] T003 [P] Adicionar `.gitignore` para `bin/` e `obj/`

## Fase 2: Base

- [ ] T004 [P] Criar `DomainValidationException` em `Biblioteca.Domain/Exceptions/DomainValidationException.cs`
- [ ] T005 Criar a entidade `Book` em `Biblioteca.Domain/Entities/Book.cs` validando `Book.Title`, `Book.Author` e `Book.PublicationYear` conforme data-model.md (remover espaços, não vazio, 0 < ano <= ano atual), com `Book.Id` definido só por `AssignId`
- [ ] T006 Criar `IBookRepository` em `Biblioteca.Domain/Interfaces/IBookRepository.cs` (GetAll, GetById, Add, Update, Delete, ExistsByTitleAndAuthor)
- [ ] T007 Implementar `BookRepository` com `List<Book>`, id sequencial e `lock` em `Biblioteca.Infrastructure/Repositories/BookRepository.cs`
- [ ] T008 [P] Criar os DTOs `BookRequest` e `BookResponse` em `Biblioteca.Application/DTOs/`
- [ ] T009 [P] Criar `BookNotFoundException` e `DuplicateBookException` em `Biblioteca.Application/Exceptions/`
- [ ] T010 Criar `IBookService` e o esqueleto do `BookService` com um objeto de lock privado em `Biblioteca.Application/Services/`
- [ ] T011 Criar `ProblemDetailsExceptionHandler` mapeando 400/404/409 em `Biblioteca.API/ExceptionHandling/ProblemDetailsExceptionHandler.cs`
- [ ] T012 Registrar repositório (singleton), serviço (singleton), tratador de exceções, controllers e OpenAPI em `Biblioteca.API/Program.cs`

## Fase 3: História 1 - Cadastrar livro (P1)

**Objetivo**: cadastrar livros com validação e unicidade.
**Teste independente**: POST válido → 201; título em branco ou ano 0 → 400; mesmo título e autor → 409.

- [ ] T013 [H1] Implementar `BookService.Add` com verificação de duplicidade (ignorando maiúsculas e minúsculas) e gravação dentro do lock do serviço em `Biblioteca.Application/Services/BookService.cs`
- [ ] T014 [H1] Implementar `POST /api/livros` devolvendo 201 com `Location` em `Biblioteca.API/Controllers/BooksController.cs`, marcado com `[ApiController]` para que corpo ausente ou inválido devolva 400

## Fase 4: História 2 - Listar e consultar livros (P1)

**Objetivo**: listar o acervo e consultar um livro pelo id.
**Teste independente**: GET da lista → 200 (lista vazia se não houver livros); GET por id → 200 ou 404.

- [ ] T015 [H2] Implementar `BookService.GetAll` e `BookService.GetById` (lança `BookNotFoundException`)
- [ ] T016 [H2] Implementar `GET /api/livros` e `GET /api/livros/{id}` no `BooksController`

## Fase 5: História 3 - Atualizar livro (P2)

**Objetivo**: alterar os dados de um livro mantendo o id.
**Teste independente**: PUT válido → 204; id inexistente → 404; título e autor de outro livro → 409; próprio título → 204.

- [ ] T017 [H3] Implementar `BookService.Update` verificando existência e depois duplicidade, ignorando o próprio livro, dentro do lock do serviço
- [ ] T018 [H3] Implementar `PUT /api/livros/{id}` devolvendo 204 no `BooksController`

## Fase 6: História 4 - Excluir livro (P3)

**Objetivo**: remover um livro.
**Teste independente**: DELETE → 204 e depois GET → 404; DELETE de id inexistente → 404.

- [ ] T019 [H4] Implementar `BookService.Delete` verificando existência dentro do lock do serviço
- [ ] T020 [H4] Implementar `DELETE /api/livros/{id}` devolvendo 204 no `BooksController`

## Fase 7: Acabamento

- [ ] T021 [P] Criar `Biblioteca.API/Biblioteca.API.http` com requisições para cada cenário de aceitação
- [ ] T022 [P] Escrever o `README.md` com as instruções de execução
- [ ] T023 Compilar sem warnings e rodar os cenários do quickstart.md
- [ ] T024 [P] Escrever o `respostas.md` com as questões teóricas e o relato do desenvolvimento

## Dependências

- Preparação → Base → H1 → H2 → H3 → H4 → Acabamento.
- H2, H3 e H4 dependem da H1 só para ter dados.

## Execução em paralelo

- Base: T004, T008 e T009 mexem em arquivos diferentes.
- Acabamento: T021 e T022.

## Estratégia

O MVP é H1 + H2 (cadastrar e consultar). H3 e H4 entram depois, e por último o acabamento.
