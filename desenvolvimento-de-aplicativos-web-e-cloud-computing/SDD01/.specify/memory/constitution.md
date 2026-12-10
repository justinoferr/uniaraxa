# Constituição do Projeto Biblioteca

## Princípios

### I. Código simples

- O código DEVE resolver apenas o requisito atual, com o menor número possível de classes e
  arquivos.
- Nomes de classes, métodos e variáveis DEVEM estar em inglês, completos e descritivos; nomes de
  uma letra ou abreviados não são permitidos.
- O código NÃO DEVE ter código comentado nem comentários que repetem o que o código faz.

Motivo: código pequeno e legível é mais fácil de revisar e manter.

### II. Separação de responsabilidades (DDD)

- A solução DEVE ter quatro projetos: `Biblioteca.Domain`, `Biblioteca.Application`,
  `Biblioteca.Infrastructure` e `Biblioteca.API`.
- `Biblioteca.Domain` NÃO DEVE referenciar nenhum outro projeto.
- `Biblioteca.Application` e `Biblioteca.Infrastructure` DEVEM referenciar apenas o Domain.
- `Biblioteca.API` referencia Application e Infrastructure, e usa a Infrastructure apenas para
  registrar a implementação na injeção de dependência.
- Controllers NÃO DEVEM conter regras de negócio nem acesso a dados.

Motivo: cada camada tem um único motivo para mudar e o domínio fica independente.

### III. Repository Pattern e injeção de dependência

- O acesso a dados DEVE passar por uma interface de repositório declarada no Domain.
- A implementação do repositório DEVE ficar na Infrastructure.
- Toda dependência DEVE ser recebida pelo construtor e registrada no `Program.cs`.

Motivo: o armazenamento pode ser trocado sem alterar domínio ou aplicação.

### IV. Validação das regras de negócio

- Regras de negócio DEVEM ficar na entidade e nos serviços da Application, nunca no controller.
- Dados inválidos DEVEM ser rejeitados antes de qualquer gravação.
- A API DEVE expor DTOs; a entidade de domínio não é recebida nem devolvida ao cliente.

Motivo: as regras ficam num lugar só e o contrato público não depende do modelo de domínio.

### V. Padronização HTTP e documentação

- Os endpoints DEVEM seguir REST e devolver os códigos definidos na especificação (200, 201, 204,
  400, 404 e 409).
- A API DEVE publicar um documento OpenAPI.
- O repositório DEVE ter um README com as instruções de execução.

Motivo: respostas previsíveis e documentação facilitam o uso e a avaliação da API.

## Restrições técnicas

- Stack: C#, .NET 10, ASP.NET Core Web API com Controllers e OpenAPI nativo.
- Armazenamento: `List` em memória mantida enquanto a aplicação roda; os dados podem ser perdidos
  ao reiniciar.
- Fora do escopo: banco de dados, Entity Framework, autenticação, interface gráfica, empréstimos,
  usuários e qualquer funcionalidade fora da especificação.

## Fluxo de desenvolvimento

- O trabalho DEVE seguir o fluxo do Spec Kit: constitution, specify, clarify, plan, tasks,
  analyze, implement.
- Cada etapa DEVE ter seu próprio commit, para que o histórico mostre o processo.
- A solução DEVE compilar sem warnings e todos os endpoints DEVEM ser testados antes da entrega.

## Governança

- Esta constituição prevalece sobre qualquer outra prática do projeto.
- Alterações DEVEM ser registradas aqui com nova versão: MAJOR para princípios removidos ou
  redefinidos, MINOR para princípios ou seções novas, PATCH para ajustes de texto.
- Todo plano DEVE ter uma verificação da constituição, e toda revisão DEVE conferir os princípios
  acima. Qualquer desvio DEVE ser justificado no plano.

**Versão**: 1.0.0 | **Ratificada em**: 2026-12-09 | **Última alteração**: 2026-12-09
