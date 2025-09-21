# 🏗️ Construx  
**App Web Blazor + Azure para Gestão de Obra Civil**

---

## 📌 Visão Geral
O **Construx** é uma aplicação web desenvolvida em **Blazor (.NET 8, C#)** com banco de dados em **Azure SQL**.  
Seu objetivo é oferecer uma plataforma moderna e intuitiva para **gestão de obras civis**, unificando planejamento, cronograma, custos, documentos e diários de obra em um único sistema.

---

## 🚀 Funcionalidades do MVP
- Cadastro de Obras/Projetos (nome, cliente, local, orçamento, status)  
- Tarefas & Cronograma simples (Kanban + % concluído)  
- Custos Orçado x Realizado (despesas, orçamento, comparações)  
- Diário de Obra (registros de texto + fotos)  
- Documentos/Plantas (upload, versionamento, pré-visualização)  
- Usuários & Perfis (Admin, Gerente, Campo, Financeiro)  
- Dashboard compacto (KPIs e alertas de prazo/custo)  

---

## 🛠️ Tecnologias
- **Blazor Web App (Server + Interactive)**  
- **.NET 8 + C#**  
- **Entity Framework Core + Azure SQL**  
- **ASP.NET Identity** (autenticação/roles)  
- **Azure Blob Storage** (fotos e documentos)  
- **Azure App Service** (deploy)  
- **Bootstrap 5** (UI responsiva)  

---

## 📂 Estrutura do Projeto
Construx/
├── Data/ # DbContext e configuração EF Core
├── Models/ # Entidades de domínio (Project, Task, Expense, etc.)
├── Pages/ # Páginas Blazor (Dashboard, Projects, Tasks, Costs, etc.)
├── Shared/ # Layouts e componentes reutilizáveis
├── wwwroot/ # Arquivos estáticos
├── Program.cs # Configuração principal
├── App.razor # Root do Blazor
└── Construx.csproj # Configuração do projeto


---

## ⚙️ Como Rodar Localmente
1. Clone o repositório:  
   ```bash
   git clone https://github.com/seu-usuario/construx.git
   cd construx
