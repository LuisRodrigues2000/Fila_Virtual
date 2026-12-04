# Fila Virtual

![C#](https://img.shields.io/badge/C%23-512BD4?style=flat-square)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-512BD4?style=flat-square)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=flat-square)
![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework%20Core-512BD4?style=flat-square)
![Status](https://img.shields.io/badge/Status-Em%20desenvolvimento-EAB308?style=flat-square)

Sistema de gerenciamento de filas virtuais individuais, desenvolvido como projeto integrador do curso técnico em Informática, na área de Desenvolvimento de Sistemas.

A aplicação tem como objetivo organizar o acesso a serviços presenciais, permitindo que o cliente ingresse em uma fila, acompanhe sua posição pelo navegador e receba uma estimativa de espera. O funcionário consulta a fila e realiza a chamada das senhas em ordem de chegada (FIFO).

> O sistema gerencia a participação na fila, desde o ingresso até a chamada ou o cancelamento voluntário. A execução do atendimento presencial ocorre fora do sistema.

## Sumário

- [Funcionalidades](#funcionalidades)
- [Fluxo da fila](#fluxo-da-fila)
- [Estimativa de espera](#estimativa-de-espera)
- [Tecnologias](#tecnologias)
- [Arquitetura](#arquitetura)
- [API REST](#api-rest)
- [Como executar](#como-executar)
- [Documentação técnica](#documentação-técnica)
- [Testes e estágio do projeto](#testes-e-estágio-do-projeto)
- [Segurança e privacidade](#segurança-e-privacidade)

## Funcionalidades

O back-end disponibiliza:

- Cadastro individual com nome e CPF, incluindo validação matemática do CPF.
- Restrição de uma participação ativa por CPF.
- Emissão de senha e token individual de acompanhamento.
- Consulta da posição atual e da quantidade de pessoas à frente.
- Estimativa de espera baseada no histórico de chamadas.
- Cancelamento voluntário antes da chamada.
- Autenticação de funcionários e acesso às operações administrativas.
- Listagem da fila e chamada do próximo cliente conforme a ordem FIFO.
- Persistência de dados no SQL Server e documentação interativa da API.

O MVP contempla uma única fila individual por instalação, sem prioridades, reservas ou gerenciamento do atendimento presencial.

## Fluxo da fila

```mermaid
stateDiagram-v2
    [*] --> Waiting: Ingresso na fila
    Waiting --> Completed: Chamada da senha
    Waiting --> Cancelled: Cancelamento voluntário
    Completed --> [*]
    Cancelled --> [*]
```

| Estado | Descrição |
| --- | --- |
| `Waiting` | Participação ativa, aguardando chamada. |
| `Completed` | Participação encerrada pela chamada, independentemente do comparecimento do cliente. |
| `Cancelled` | Participação encerrada por desistência antes da chamada. |

Participações encerradas não ocupam posições na fila. O cliente pode ingressar novamente após o encerramento de sua participação anterior.

## Estimativa de espera

O serviço `WaitTimeEstimator` utiliza a mediana dos intervalos entre chamadas consecutivas de senhas concluídas. O cálculo considera até 10 intervalos válidos, exige pelo menos 3 amostras e descarta intervalos superiores a 30 minutos.

Para clientes com pessoas à frente, a estimativa corresponde à quantidade de pessoas à frente multiplicada pela mediana dos intervalos, com arredondamento para cima em minutos. Para o primeiro cliente, o algoritmo considera o tempo decorrido desde a última chamada.

Quando não há histórico suficiente, a API retorna `null` no campo `estimatedWaitTimeMinutes`. A estimativa representa uma referência baseada no ritmo de chamadas, e não uma garantia de horário.

## Tecnologias

| Tecnologia | Aplicação |
| --- | --- |
| C# / .NET | Plataforma de desenvolvimento |
| ASP.NET Core | API REST e estrutura Web |
| Entity Framework Core | Mapeamento objeto-relacional e migrations |
| SQL Server / LocalDB | Persistência e banco de desenvolvimento |
| ASP.NET Core Identity | Gerenciamento de credenciais dos funcionários |
| JWT Bearer | Autenticação das requisições administrativas |
| Swagger / OpenAPI | Documentação e exploração dos endpoints |
| Windows Forms | Interfaces de totem e funcionários (previstas) |
| NUnit | Testes unitários e de integração (previstos) |

A versão do SDK e dos pacotes deve corresponder às versões declaradas nos arquivos `.csproj` da solução.

## Arquitetura

O back-end utiliza uma arquitetura em quatro camadas, com separação de responsabilidades e injeção de dependências. O núcleo do domínio permanece independente de HTTP, banco de dados e interfaces gráficas.

```mermaid
flowchart TD
    W[Web / API REST] --> A[Application]
    W --> I[Infrastructure]
    W --> D[Domain]
    A --> D
    I --> A
    I --> D
    I --> S[(SQL Server)]
```

As setas representam dependências entre os projetos do back-end e o acesso da Infrastructure ao banco de dados.

| Camada | Responsabilidade |
| --- | --- |
| `FilaVirtual.Domain` | Entidades, objetos de valor, regras de negócio, exceções e contratos de persistência. |
| `FilaVirtual.Application` | Casos de uso, DTOs, serviços e cálculo da estimativa de espera. |
| `FilaVirtual.Infrastructure` | Contexto do EF Core, repositórios, migrations e persistência. |
| `FilaVirtual.Web` | Controllers, autenticação, tratamento de erros, Swagger e composição de dependências. |

### Estrutura da solução

```text
FilaVirtual/
├── src/
│   ├── FilaVirtual.Domain/
│   ├── FilaVirtual.Application/
│   ├── FilaVirtual.Infrastructure/
│   └── FilaVirtual.Web/
├── docs/
└── README.md
```

Os projetos `FilaVirtual.Desktop` e `FilaVirtual.Tests` integram a estrutura planejada. As aplicações Desktop deverão consumir a API via HTTP(S), sem acesso direto ao banco de dados.

## API REST

A API utiliza JSON e oferece os seguintes endpoints principais:

| Método | Endpoint | Finalidade | Acesso |
| --- | --- | --- | --- |
| `POST` | `/api/Account/login` | Autenticar funcionário | Público |
| `POST` | `/api/Tickets` | Ingressar na fila | Público |
| `GET` | `/api/Tickets/by-token/{token}` | Consultar participação | Token de acompanhamento |
| `GET` | `/api/Tickets/position/{token}` | Consultar posição e estimativa | Token de acompanhamento |
| `POST` | `/api/Tickets/{token}/cancel` | Cancelar a própria participação | Token de acompanhamento |
| `GET` | `/api/Tickets/queue` | Listar a fila ativa | JWT |
| `POST` | `/api/Tickets/call-next` | Chamar a próxima senha | JWT |

As rotas administrativas exigem autenticação Bearer:

```http
Authorization: Bearer <JWT>
```

O token de acompanhamento do cliente é distinto do JWT do funcionário. Os contratos e códigos de resposta efetivos podem ser consultados no Swagger da aplicação em execução.

## Como executar

### Pré-requisitos

- SDK do .NET compatível com os projetos da solução.
- SQL Server LocalDB (ambiente de desenvolvimento Windows) ou instância compatível do SQL Server.
- Ferramenta `dotnet ef` compatível com a versão do Entity Framework Core utilizada.
- IDE compatível, como Visual Studio ou Visual Studio Code (opcional para execução pela CLI).

### 1. Restaurar as dependências

Clone o repositório utilizando a opção **Code** do GitHub, abra o terminal na raiz da solução e execute:

```bash
dotnet --info
dotnet restore
```

### 2. Configurar o ambiente

Configure a string de conexão do SQL Server na aplicação Web. A fábrica de contexto de design também aceita a variável de ambiente `FILA_VIRTUAL_CONNECTION_STRING`.

Configure `Jwt:Secret`, `Jwt:Issuer` e `Jwt:Audience` utilizando uma fonte de configuração segura. Não versione chaves, senhas ou credenciais reais.

### 3. Aplicar as migrations

```bash
dotnet ef database update --project src/FilaVirtual.Infrastructure --startup-project src/FilaVirtual.Web
```

### 4. Compilar e iniciar a API

```bash
dotnet build
dotnet run --project src/FilaVirtual.Web
```

### 5. Acessar o Swagger

Com a aplicação executando no ambiente `Development`, abra `/swagger` na URL HTTPS informada pelo terminal.

A porta é definida pela configuração de execução do projeto Web. Utilize credenciais de desenvolvimento autorizadas para testar as rotas protegidas.

## Documentação técnica

O projeto dispõe de um portal HTML navegável, com pesquisa, diagramas, referência da API, regras de negócio, documentação das camadas, instalação e matriz de rastreabilidade.

Consulte o portal em `docs/Portal_Documentacao_Fila_Virtual.html`. Baixe o arquivo e abra-o no navegador para utilizar a navegação interativa, sem necessidade de servidor ou conexão com a internet.

## Testes e estágio do projeto

| Componente | Situação |
| --- | --- |
| Domain, Application e Infrastructure | Implementação documentada |
| Web / API REST | Implementação documentada |
| Estimativa de espera | Implementação documentada |
| Totem e Desktop (Windows Forms) | Desenvolvimento previsto |
| Portal Web do cliente (MVC) | Desenvolvimento previsto |
| Testes automatizados (NUnit) | Etapa prevista |

Os testes NUnit deverão cobrir validação de CPF, regras de transição, ordenação FIFO, estimativa de espera, persistência, autenticação e concorrência. Resultados e evidências serão registrados após a execução dos testes.

A consistência da geração de senhas em cadastros simultâneos e os demais pontos técnicos identificados na auditoria permanecem sujeitos à validação. O projeto encontra-se em desenvolvimento e não é apresentado como uma solução pronta para produção.

## Segurança e privacidade

O projeto utiliza validação de CPF, tokens de acompanhamento gerados por mecanismo criptográfico, autenticação com ASP.NET Core Identity e JWT, além de restrições de unicidade e controle otimista de concorrência na persistência.

A proteção de tokens nas respostas e nos logs, a gestão de segredos, a autorização administrativa e a política de retenção de dados devem ser verificadas antes de qualquer implantação. Utilize apenas dados sintéticos em testes e demonstrações.

---

Projeto acadêmico desenvolvido no contexto do curso técnico em Informática, com foco em desenvolvimento de software, arquitetura em camadas, integração de sistemas e documentação técnica.
