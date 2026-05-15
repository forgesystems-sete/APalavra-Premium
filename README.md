# APalavra Premium v1.0

> 📖 Plataforma de conteúdo espiritual com painel administrativo, moderação e newsletter.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Razor Pages](https://img.shields.io/badge/Razor_Pages-512BD4?logo=html5)](https://docs.microsoft.com/aspnet/core/razor-pages/)
[![SQLite](https://img.shields.io/badge/SQLite-003B57?logo=sqlite)](https://sqlite.org/)
[![BCrypt](https://img.shields.io/badge/BCrypt-🔐-6B5B95)](https://github.com/BcryptNet/bcrypt.net)

## 📚 Índice

- [Sobre](#-sobre)
- [Funcionalidades](#-funcionalidades)
- [Arquitetura](#-arquitetura)
- [Tecnologias](#-tecnologias)
- [Estrutura do Projeto](#-estrutura-do-projeto)
- [Pré-requisitos](#-pré-requisitos)
- [Como Executar](#-como-executar)
- [Configuração](#-configuração)
- [Primeiro Acesso](#-primeiro-acesso)
- [Banco de Dados](#-banco-de-dados)
- [Rotas Principais](#-rotas-principais)
- [Deploy](#-deploy)
- [Contribuição](#-contribuição)

## 📖 Sobre

**APalavra Premium** é uma aplicação web desenvolvida em **.NET 8** com **Razor Pages**, seguindo os princípios de **Clean Architecture**.  
Oferece a publicação de palavras espirituais organizadas por categorias, sistema de autenticação com múltiplos papéis, moderação de comentários, newsletter e painel administrativo completo.

## ✨ Funcionalidades

### 🏠 Páginas Públicas
- **Início** – últimas palavras em destaque
- **Palavras** – listagem agrupada por categoria
- **Livro** – visão contínua de todas as palavras
- **Comunidade** – página de contato / grupo Telegram
- **Sobre** – descrição do projeto

### 🔐 Autenticação e Autorização
- Login e cadastro via Razor Pages
- Cookies de autenticação (4 horas, sliding expiration)
- Papéis: `Admin`, `Editor`, `Autor`
- Middlewares de segurança (X-Frame-Options, CSP, etc.)

### 🛠️ Painel Administrativo
- **Dashboard** com métricas (palavras, categorias)
- **Gerenciamento de palavras** – criar, editar, excluir (HTML sanitizado)
- **Categorias** – CRUD completo
- **Moderação de comentários** (em desenvolvimento)
- **Newsletter** – gerenciamento de assinantes (em desenvolvimento)
- **Usuários** – listar e cadastrar novos

### 🔒 Segurança
- Senhas hasheadas com BCrypt
- HTML sanitizado com `Ganss.Xss`
- Criptografia AES (`IEncryptionService`)
- Rotas protegidas com `[Authorize(Roles = "Admin")]`

## 🏗️ Arquitetura

O projeto segue os princípios de **Clean Architecture**, com 4 camadas:

```

Domain       → Entidades e interfaces (núcleo)
Application  → Serviços de aplicação (casos de uso)
Infrastructure → Persistência (EF Core), serviços externos
Web          → Razor Pages (apresentação)

```

## 🧰 Tecnologias

| Camada        | Tecnologia                        |
|---------------|-----------------------------------|
| Frontend      | Razor Pages, HTML5, CSS3          |
| Backend       | ASP.NET Core 8                    |
| ORM           | Entity Framework Core             |
| Banco         | SQLite (padrão) / PostgreSQL      |
| Autenticação  | ASP.NET Core Identity (Cookie)    |
| Testes        | xUnit + SQLite in‑memory          |

## 📁 Estrutura do Projeto

```

APalavra.Premium/
├── APalavra.Domain/            # Entidades e interfaces
│   ├── Entities/               # Categoria, Palavra, Usuario, Comentario, etc.
│   └── Interfaces/             # Repositórios e serviços
├── APalavra.Application/       # Casos de uso
│   └── Services/               # PalavraService, CategoriaService, AuthService...
├── APalavra.Infrastructure/    # Implementações concretas
│   ├── Data/                   # AppDbContext, DatabaseSeeder
│   ├── Repositories/           # Repositórios EF Core
│   └── Services/               # HtmlSanitizer, SmtpEmailSender...
├── APalavra.Web/               # Aplicação Razor Pages
│   ├── Pages/                  # Páginas Razor (públicas e admin)
│   │   ├── Shared/             # _Layout.cshtml
│   │   └── Admin/              # Dashboard, Palavras, Categorias...
│   ├── wwwroot/                # CSS, JS, imagens
│   └── Program.cs              # Configuração da aplicação
└── APalavra.Tests/             # Testes unitários e de integração

```

## 🚀 Como Executar

### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- (opcional) SQLite Browser para inspecionar o banco

### Clonar e Executar
```bash
git clone https://github.com/seu-usuario/apalavra-premium.git
cd apalavra-premium
dotnet restore
dotnet run --project APalavra.Web
```

Acesse http://localhost:5000 (ou a porta exibida no terminal).

⚙️ Configuração

O arquivo appsettings.json:

```json
{
  "DatabaseProvider": "SQLite",
  "ConnectionStrings": {
    "Default": "Data Source=apalavra-premium.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

Para PostgreSQL, altere o provider e a connection string.

🔑 Primeiro Acesso

Ao iniciar pela primeira vez, o banco é criado e populado automaticamente:

Campo Valor
URL /login
E‑mail admin@apalavra.com
Senha Admin@123!
Papel Admin

Categorias padrão: Reflexão, Esperança, Fé, Amor, Graça, Oração, Sabedoria.

🗄️ Banco de Dados

Tabelas principais:

```
Categorias          InscritosNewsletter
Palavras            Curtidas
Usuarios            Comentarios
```

O banco é recriado com EnsureCreated() e populado pelo DatabaseSeeder.

🌐 Rotas Principais

Rota Descrição Acesso
/ Início Público
/palavras Listagem por categoria Público
/livro Visão contínua (livro) Público
/comunidade Página da comunidade Público
/login Login Público
/cadastro Cadastro de usuário Público
/admin Dashboard Admin
/admin/palavras Gerenciar palavras Admin
/admin/categorias Gerenciar categorias Admin
/admin/usuarios Listar usuários Admin
/admin/usuarios/cadastrar Cadastrar novo usuário Admin

🚢 Deploy

O projeto inclui arquivos de configuração para:

· Render – render.yaml
· Fly.io – fly.toml
· Railway – railway.json
· MonsterASP – Dockerfile + .dockerignore

Docker (MonsterASP / qualquer host com Docker)

```bash
docker build -t apalavra .
docker run -p 8080:8080 apalavra
```

🤝 Contribuição

1. Faça um fork do projeto
2. Crie uma branch (git checkout -b feature/nova-funcionalidade)
3. Commit suas alterações (git commit -m 'Adiciona...')
4. Push para a branch (git push origin feature/nova-funcionalidade)
5. Abra um Pull Request

💡 "Lâmpada para os meus pés é a tua palavra, e luz para o meu caminho." — Salmo 119:105
