BigEcommerce – Desafio Técnico BMG
Sobre o desafio

Implementação do fluxo básico de um e-commerce em .NET, conforme solicitado no desafio técnico.
Trilha escolhida: Opção A – Login → Produto → Pedido → Pagamento.

Entrega obrigatória

Código funcional da opção escolhida

Commits START e END no repositório

README com instruções claras 

Tecnologias usadas

.NET 9 (SDK/Runtime)

ASP.NET Core Minimal APIs

Entity Framework Core InMemory (banco em memória)

MediatR 13 (padrão CQRS)

JWT (HMAC-SHA256) para autenticação

Swagger / OpenAPI para documentação interativa

xUnit para testes unitários

Docker + Docker Compose

desafio-bmg
│   BigEcommerce.sln
│   README.md
│   docker-compose.yml
│
├── src
│   ├── BigEcommerce.Api             # Projeto de API (endpoints + Program.cs)
│   ├── BigEcommerce.Application     # Commands, Queries e Handlers (CQRS)
│   ├── BigEcommerce.Domain          # Entidades e enums
│   └── BigEcommerce.Infrastructure  # DbContext (EF InMemory)
│
└── tests
    └── BigEcommerce.Tests           # Testes unitários (xUnit)

Como rodar o projeto
Pré-requisitos

.NET 9 SDK instalado

Opcional: Docker + Docker Compose

Rodando localmente

# Clonar o repositório
git clone git@github.com:seu-usuario/desafio-bmg-seunome.git
cd desafio-bmg-seunome

# Build e execução
dotnet build
dotnet run --project src/BigEcommerce.Api

A API estará disponível em:
http://localhost:5195/swagger

Rodando com Docker Compose

docker compose up --build

A API estará disponível em:
http://localhost:5000/swagger

Credenciais iniciais

Ao rodar a primeira vez, o banco em memória já cria:

Usuário	Email	Senha	Role
Admin	admin@bmg.com
	admin	Admin
Cliente	customer@bmg-customer.com
	customer	Customer


Endpoints principais
Auth

POST /auth/login
Exemplo de body:

{ "email": "admin@bmg.com", "password": "admin" }

Products

POST /products (somente Admin)
{ "name": "iPhone", "price": 4999.90, "stock": 100 }

GET /products
Retorna a lista de produtos.

Orders
POST /orders (somente Customer)
{
  "items": [
    { "productId": 1, "quantity": 2 }
  ]
}

POST /orders/{id}/pay (somente Customer)
Confirma o pagamento de um pedido.

# Login como Admin
ADMIN_TOKEN=$(curl -s -X POST http://localhost:5000/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@bmg.com","password":"admin"}' | jq -r .token)

# Criar produto
curl -X POST http://localhost:5000/products \
  -H "Authorization: Bearer $ADMIN_TOKEN" -H "Content-Type: application/json" \
  -d '{"name":"iPhone","price":5000,"stock":5}'

# Login como Cliente
CLIENT_TOKEN=$(curl -s -X POST http://localhost:5000/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"customer@bmg-customer.com","password":"customer"}' | jq -r .token)

# Listar produtos
curl -H "Authorization: Bearer $CLIENT_TOKEN" http://localhost:5000/products

# Criar pedido
ORDER_ID=$(curl -s -X POST http://localhost:5000/orders \
  -H "Authorization: Bearer $CLIENT_TOKEN" -H "Content-Type: application/json" \
  -d '{"items":[{"productId":1,"quantity":2}]}' | jq -r .id)

# Pagar pedido
curl -X POST http://localhost:5000/orders/$ORDER_ID/pay \
  -H "Authorization: Bearer $CLIENT_TOKEN"

Decisões técnicas

CQRS (MediatR): comandos e queries separados para simplificar handlers e manter clareza.

Banco em memória (EF Core InMemory): agilidade para demo sem dependências externas.

JWT: autenticação simples com roles (Admin / Customer).

Validações de domínio: regras como ReserveStock e MarkAsPaid.

Teste crítico: estoque não pode ser negativo, pedido não pode ser pago vazio.