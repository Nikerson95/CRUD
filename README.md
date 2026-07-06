# WebMarket — Lista de Tarefas (CRUD em ASP.NET MVC)

Projeto de estudo em **C# / ASP.NET MVC (.NET Framework 4.8)**, estruturado em camadas no estilo usado por sistemas corporativos/ERP: Domínio, Aplicação, Repositório e Integração — cada uma como um projeto separado dentro da mesma solução.

> **Status: em desenvolvimento.** A camada de dados (Domínio/Repositório/Aplicação) já está implementada, mas a integração com o Controller e a View ainda está incompleta.

## Tecnologias

- C# / ASP.NET MVC 5 (.NET Framework 4.8)
- ADO.NET puro (`SqlCommand` / `SqlConnection`) com chamadas a **stored procedures** — sem uso de ORM nessa funcionalidade
- ASP.NET Identity (scaffolding padrão do template para login/registro de usuários)
- Bootstrap + jQuery (front-end das views)

## Arquitetura

O projeto separa responsabilidades em múltiplos projetos dentro da solução:

- **`_Dominio`** — entidades e modelos de negócio (`ListaFazerDominio`, `StatusProcessamento`)
- **`_Repositorio`** — acesso a dados via ADO.NET, incluindo `Contexto` (gerencia conexão e execução de comandos SQL) e `ListaFazerRepositorio` (chama as stored procedures `AtividadeRecuperar` e `AtividadeIncluir`)
- **`_Aplicacao`** — camada intermediária que orquestra o repositório (`ListaFazerAplicacao`)
- **`_Integracao`** — projeto reservado para integrações externas (ainda vazio)
- **WebMarket (projeto principal)** — Controllers e Views do MVC, incluindo o scaffolding padrão de conta/login gerado pelo template do Visual Studio

## Funcionalidade planejada: Lista de Tarefas (To-Do)

O domínio já modelado permite:
- Cadastrar uma atividade (nome, descrição e status) via stored procedure `AtividadeIncluir`
- Consultar atividades cadastradas via stored procedure `AtividadeRecuperar`

**Pendente:** conectar essas operações ao `ListaFazerController` (hoje vazio) e finalizar a view `ListaFazer.cshtml` com o formulário de cadastro e a listagem.

## Como executar

Requer Visual Studio com suporte a .NET Framework 4.8 e um SQL Server com as stored procedures `AtividadeIncluir` e `AtividadeRecuperar` criadas (não incluídas neste repositório).

1. Configure a connection string `DbConnection` no `Web.config`
2. Restaure os pacotes NuGet (`packages.config`)
3. Rode via IIS Express pelo Visual Studio

## O que aprendi com esse projeto

- Organização de uma aplicação em múltiplos projetos por responsabilidade (Domínio/Aplicação/Repositório), um padrão comum em sistemas corporativos maiores.
- Acesso a dados via ADO.NET puro e stored procedures, sem depender de um ORM — relevante para quem vai trabalhar com sistemas legados.
- Tratamento de erros de banco com log em arquivo (`ExceptionUtility` em `Contexto.cs`).
