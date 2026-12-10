## Relatório de análise da especificação

| ID | Categoria | Severidade | Local | Resumo | Recomendação |
|----|-----------|------------|-------|--------|--------------|
| I1 | Inconsistência | ALTA | spec.md FR-009, FR-016; research.md "Acesso concorrente"; tasks.md T013, T017 | O lock protege só cada chamada ao repositório. A verificação de duplicidade e a gravação são duas chamadas, então dois POSTs iguais ao mesmo tempo podem passar pela verificação e salvar um duplicado. | Registrar o `BookService` como singleton e fazer verificação + gravação de Add, Update e Delete dentro de um lock do serviço. |
| C1 | Cobertura | MÉDIA | tasks.md | A entrega exige `respostas.md` com as questões teóricas, mas nenhuma tarefa o produz. | Adicionar uma tarefa de acabamento para o `respostas.md`. |
| U1 | Subespecificação | BAIXA | data-model.md Book.Id | Não está dito se o id de um livro excluído pode ser reaproveitado. | Definir que ids nunca são reaproveitados. |
| C2 | Cobertura | BAIXA | spec.md FR-015; tasks.md T012 | O 400 automático do `[ApiController]` está só implícito na T012. | Citar `[ApiController]` na T014. |

**Cobertura dos requisitos:**

| Requisito | Tem tarefa? | Tarefas | Observação |
|-----------|-------------|---------|------------|
| FR-001 | Sim | T005, T013, T014 | |
| FR-002 | Sim | T005, T007 | |
| FR-003 | Sim | T015, T016 | |
| FR-004 | Sim | T015, T016 | |
| FR-005 | Sim | T017, T018 | |
| FR-006 | Sim | T019, T020 | |
| FR-007 | Sim | T005 | |
| FR-008 | Sim | T005 | |
| FR-009 | Sim | T013, T017 | Ver I1 |
| FR-010 | Sim | T011 | |
| FR-011 | Sim | T007, T012 | |
| FR-012 | Sim | T012 | |
| FR-013 | Sim | T005 | |
| FR-014 | Sim | T008 | |
| FR-015 | Sim | T012 | Ver C2 |
| FR-016 | Parcial | T007 | Ver I1 |
| SC-001..SC-004 | Sim | T021, T023 | |

**Cobertura dos campos restritos:**

| Campo | Local | Tarefas | Observação |
|-------|-------|---------|------------|
| `Book.Id` | data-model.md | T005, T007 | Ver U1 |
| `Book.Title` | data-model.md | T005 | |
| `Book.Author` | data-model.md | T005 | |
| `Book.PublicationYear` | data-model.md | T005 | |

**Problemas com a constituição:** nenhum.

**Tarefas sem requisito:** T001-T003 (preparação), T021-T023 (acabamento).

**Métricas:**

- Requisitos: 20 (16 FR + 4 SC)
- Tarefas: 23
- Cobertura: 100% (FR-016 parcial)
- Ambiguidades: 0
- Duplicações: 0
- Problemas críticos: 0

### Próximos passos

- Nenhum problema crítico. I1 é ALTA e muda o design, então foi corrigida antes do `/speckit-implement`.

### Correções aplicadas

- I1: research.md e plan.md atualizados; T010, T012, T013, T017 e T019 atualizadas.
- C1: T024 adicionada.
- U1: data-model.md atualizado.
- C2: T014 atualizada.
