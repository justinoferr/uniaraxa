# Respostas

## Questão 1 - Conceitos de SDD

Spec-Driven Development é desenvolver a partir de uma especificação. Antes de pedir código para a
IA, a gente escreve o que o sistema precisa fazer, as regras e como ele vai ser montado. A IA
trabalha em cima desses documentos, e não de um prompt solto.

A diferença para usar só prompts é que, no prompt solto, a IA preenche as lacunas chutando, e o
contexto se perde de uma conversa para outra. No SDD as decisões ficam escritas no repositório e
as dúvidas são resolvidas antes de codar.

Duas vantagens:

1. A IA erra menos, porque as regras já estão definidas e ela não precisa inventar comportamento.
2. Fica fácil revisar: cada requisito vira tarefa e código, e dá para ver o que falta.

## Questão 2 - GitHub Spec Kit

- **Constitution**: os princípios do projeto, como arquitetura, padrão de código e escopo.
- **Specify**: o que o sistema faz e por quê: histórias de usuário, requisitos e critérios de
  aceitação.
- **Plan**: como vai ser feito: tecnologia, estrutura dos projetos e decisões técnicas.
- **Tasks**: o plano quebrado em tarefas pequenas e em ordem.
- **Implement**: a IA executa as tarefas e gera o código.

Definir tudo isso antes é importante porque a IA só sabe o que a gente diz para ela. Com as regras
claras, o código já sai certo na primeira vez, e corrigir um documento é bem mais barato do que
corrigir código.

## Questão 3 - Arquitetura de software

- **Domínio**: as entidades e suas regras de negócio, além das interfaces de repositório. Não
  depende de ninguém.
- **Aplicação**: os casos de uso. Os serviços recebem DTOs, chamam o domínio e o repositório.
- **Infraestrutura**: os detalhes técnicos, como o armazenamento. Aqui é a implementação do
  repositório com uma lista em memória.
- **Apresentação (API)**: recebe as requisições HTTP, chama os serviços e devolve as respostas.

O SDD ajuda porque a constituição e o plano já dizem qual projeto pode referenciar qual, que a
interface do repositório fica no domínio e a implementação na infraestrutura. Cada tarefa já diz
em que arquivo e camada o código vai, então a IA não tem como colocar regra no controller ou
acesso a dados fora do repositório.

## Relato do desenvolvimento

**Dificuldades**: o Spec Kit mudou desde o roteiro: o `specify init` agora usa `--integration` em
vez de `--ai`, e os comandos viraram `/speckit-specify` em vez de `/speckit.specify`. Também levei
um tempo para decidir onde ficava cada regra: as de campo foram para a entidade e as que dependem
do acervo inteiro ficaram no serviço.

**Correções no código**: o analyze mostrou que dois cadastros iguais ao mesmo tempo podiam passar
pela verificação de duplicidade juntos. Ajustei o plano e o serviço passou a fazer a verificação e
a gravação juntas; num teste com 30 requisições iguais simultâneas, só uma foi cadastrada. Também
atualizei o pacote de OpenAPI do template, que tinha uma vulnerabilidade conhecida, e removi os
arquivos de exemplo (`WeatherForecast`).

**Usaria SDD de novo?** Sim. No começo demora mais, mas a implementação sai com poucas correções,
e o analyze pegou um bug antes de existir código.
