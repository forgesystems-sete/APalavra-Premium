Changelog

Todas as mudanças notáveis deste projeto serão documentadas neste arquivo.

O formato é baseado em Keep a Changelog,
e este projeto adere ao Versionamento Semântico.

[1.0.0] – 2024-07-15

Adicionado

· Páginas públicas: Início, Palavras, Livro, Comunidade, Sobre
· Autenticação completa (login, cadastro, logout) via Razor Pages + Cookie Auth
· Painel administrativo com Dashboard, CRUD de Palavras e Categorias
· Gerenciamento de usuários (listar e cadastrar)
· Menu condicional: seção Admin visível apenas para papel Admin
· 7 categorias padrão criadas automaticamente (seeder)
· Layout responsivo com tema escuro (CSS customizado)
· Confirmação de exclusão em todas as operações
· HTML sanitizado com Ganss.Xss
· Senhas hasheadas com BCrypt
· Arquitetura Clean Architecture (Domain, Application, Infrastructure, Web)
· Arquivos de deploy: Render, Fly.io, Railway, Dockerfile
· Documentação completa: README, CHANGELOG, architecture.puml, XML summaries

Corrigido

· Conflitos de roteamento entre Blazor e Razor Pages (projeto migrado 100% para Razor Pages)
· Menu administrativo aparecendo para usuários não autenticados
· Dropdown de categorias vazio no formulário de palavras
· Exclusão de categorias sem confirmação
· Erro de RenderBody no layout administrativo
· AmbiguousMatchException entre Blazor e Razor Pages

Removido

· Blazor Server (toda a área administrativa e pública migrada para Razor Pages)
· MVC Controller (AdminController substituído por Razor Pages)
· Dependências desnecessárias (SignalR, InteractiveServer)

Migração

· Projeto Web recriado do zero como Razor Pages puro
· Todos os serviços e repositórios preservados da versão anterior

[0.1.0] – 2024-06-01

Adicionado

· Versão inicial com Blazor Server
· CRUD básico de palavras e categorias
· Autenticação via Blazor (com problemas de HttpContext)

---

