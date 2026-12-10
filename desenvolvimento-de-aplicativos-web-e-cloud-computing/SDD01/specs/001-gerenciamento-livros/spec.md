# Especificação: Gerenciamento de livros

**Branch**: `001-gerenciamento-livros`

**Criado em**: 2026-12-09

**Status**: Implementado

**Entrada**: "Desenvolva um sistema de gerenciamento de livros de uma biblioteca. Considere todos os atributos, operações e regras de negócio da seção 3 deste enunciado. Defina requisitos funcionais, histórias de usuário e critérios de aceitação. Não inclua empréstimos, usuários ou autenticação."

## Esclarecimentos

### Sessão 2026-12-09

- P: Os espaços no começo e no fim do título e do autor são mantidos? → R: Não, são removidos antes de validar, comparar e salvar.
- P: Qual ano vale como "ano atual" na regra do ano de publicação? → R: O ano atual do servidor no momento da requisição.
- P: O cliente pode mandar o identificador no corpo da requisição? → R: Não, o corpo não tem identificador; vale só o da rota.
- P: Como responder a corpo ausente ou campo com tipo errado? → R: 400 Bad Request.
- P: Como tratar alterações simultâneas no acervo? → R: Elas são feitas uma de cada vez, sem perder dados.

## Cenários de usuário e testes

### História 1 - Cadastrar livro (Prioridade: P1)

O bibliotecário cadastra um livro com título, autor, ano de publicação e disponibilidade, e recebe
o livro salvo com o identificador gerado.

**Por que essa prioridade**: sem cadastro não existe acervo para gerenciar.

**Teste independente**: enviar um livro válido e conferir que volta com um identificador novo.

**Cenários de aceitação**:

1. **Dado** um acervo vazio, **quando** um livro válido é cadastrado, **então** ele é salvo,
   recebe um identificador e a resposta é 201 Created com o livro e sua localização.
2. **Dado** qualquer acervo, **quando** o título ou o autor está vazio ou só com espaços,
   **então** o cadastro é recusado com 400 Bad Request.
3. **Dado** qualquer acervo, **quando** o ano é zero, negativo ou maior que o ano atual,
   **então** o cadastro é recusado com 400 Bad Request.
4. **Dado** o livro "Dom Casmurro" de "Machado de Assis", **quando** "dom casmurro" de
   "MACHADO DE ASSIS" é cadastrado, **então** é recusado com 409 Conflict.

---

### História 2 - Listar e consultar livros (Prioridade: P1)

O bibliotecário lista todo o acervo ou consulta um livro pelo identificador.

**Por que essa prioridade**: consultar o acervo é o uso principal do dia a dia.

**Teste independente**: cadastrar livros, listar e consultar um pelo identificador.

**Cenários de aceitação**:

1. **Dado** livros cadastrados, **quando** o acervo é listado, **então** todos voltam com 200 OK.
2. **Dado** um acervo vazio, **quando** o acervo é listado, **então** volta uma lista vazia com
   200 OK.
3. **Dado** um livro cadastrado, **quando** ele é consultado pelo identificador, **então** volta
   com 200 OK.
4. **Dado** um identificador inexistente, **quando** ele é consultado, **então** a resposta é
   404 Not Found.

---

### História 3 - Atualizar livro (Prioridade: P2)

O bibliotecário corrige os dados de um livro ou muda sua disponibilidade.

**Por que essa prioridade**: os dados mudam com o tempo, mas o acervo funciona sem isso.

**Teste independente**: cadastrar, atualizar e consultar de novo para ver os dados novos.

**Cenários de aceitação**:

1. **Dado** um livro cadastrado, **quando** dados válidos são enviados para o seu identificador,
   **então** ele é atualizado, mantém o identificador e a resposta é 204 No Content.
2. **Dado** um identificador inexistente, **quando** uma atualização é enviada, **então** a
   resposta é 404 Not Found.
3. **Dado** os livros A e B, **quando** B recebe o mesmo título e autor de A (ignorando
   maiúsculas e minúsculas), **então** a resposta é 409 Conflict.
4. **Dado** um livro cadastrado, **quando** ele é atualizado mantendo o próprio título e autor,
   **então** a atualização é aceita.
5. **Dado** um livro cadastrado, **quando** dados inválidos são enviados, **então** a resposta é
   400 Bad Request e o livro não muda.

---

### História 4 - Excluir livro (Prioridade: P3)

O bibliotecário remove um livro que saiu do acervo.

**Por que essa prioridade**: exclusões são raras comparadas a cadastro e consulta.

**Teste independente**: cadastrar, excluir e conferir que não é mais encontrado.

**Cenários de aceitação**:

1. **Dado** um livro cadastrado, **quando** ele é excluído, **então** a resposta é 204 No Content
   e ele não é mais encontrado.
2. **Dado** um identificador inexistente, **quando** a exclusão é pedida, **então** a resposta é
   404 Not Found.

### Casos de borda

- Título ou autor com espaços no começo ou no fim: os espaços são removidos, então " Duna " e
  "Duna" são iguais.
- Ano de publicação igual ao ano atual do servidor é válido; o ano seguinte não.
- Corpo da requisição ausente ou com campo de tipo errado: 400 Bad Request.
- Várias requisições alterando o acervo ao mesmo tempo: são feitas uma de cada vez e nenhuma se
  perde.
- Reinício da aplicação: os livros podem ser perdidos.

## Requisitos

### Requisitos funcionais

- **FR-001**: O sistema DEVE cadastrar livro com título, autor, ano de publicação e
  disponibilidade.
- **FR-002**: O sistema DEVE gerar um identificador único para cada livro; o cliente não pode
  definir nem alterar o identificador.
- **FR-003**: O sistema DEVE listar todos os livros, devolvendo lista vazia quando não houver
  nenhum.
- **FR-004**: O sistema DEVE devolver um livro pelo identificador.
- **FR-005**: O sistema DEVE atualizar título, autor, ano e disponibilidade de um livro existente.
- **FR-006**: O sistema DEVE excluir um livro existente pelo identificador.
- **FR-007**: O sistema DEVE recusar título ou autor vazio ou só com espaços.
- **FR-008**: O sistema DEVE recusar ano de publicação que não seja maior que zero ou que seja
  maior que o ano atual.
- **FR-009**: O sistema DEVE recusar livro com mesmo título e autor de outro, ignorando
  maiúsculas e minúsculas, no cadastro e na atualização de outro livro.
- **FR-010**: O sistema DEVE responder 404 para livro inexistente, 400 para dados inválidos e
  409 para duplicidade.
- **FR-011**: O sistema DEVE manter os livros entre requisições enquanto estiver rodando.
- **FR-012**: O sistema DEVE publicar a documentação das suas operações.
- **FR-013**: O sistema DEVE remover os espaços do começo e do fim do título e do autor antes de
  validar, comparar e salvar.
- **FR-014**: O sistema NÃO DEVE aceitar identificador no corpo da requisição; vale o da rota.
- **FR-015**: O sistema DEVE responder 400 para corpo ausente ou campo com tipo errado.
- **FR-016**: O sistema DEVE fazer as alterações no acervo uma de cada vez, sem perder dados em
  requisições simultâneas.

### Entidades

- **Livro**: item do acervo. Atributos: identificador, título, autor, ano de publicação e
  disponibilidade.

## Critérios de sucesso

### Resultados mensuráveis

- **SC-001**: 100% dos cenários de aceitação passam nos testes manuais.
- **SC-002**: o bibliotecário cadastra e consulta um livro em duas requisições.
- **SC-003**: nenhum livro inválido ou duplicado fica salvo após rodar os cenários negativos.
- **SC-004**: todas as operações aparecem na documentação publicada.

## Premissas

- Existe só o papel de bibliotecário; não há usuários, empréstimos nem autenticação.
- O acervo é pequeno o bastante para ficar em memória.
- Perder os dados ao reiniciar a aplicação é aceitável.
