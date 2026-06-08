# Frontend Order Management

Aplicação React + TypeScript para consumir API REST de gerenciamento de pedidos em `http://localhost:8080`.

## Stack
React, TypeScript, Vite, React Router, TanStack Query, Axios, React Hook Form, Zod, Tailwind CSS, shadcn/ui-inspired components, Lucide React, date-fns, Vitest e Docker.

## Rodando localmente
```bash
cp .env.example .env
npm install
npm run dev
```
Acesse [Frontend local](http://localhost:5173).

## Docker
```bash
docker compose up --build
```

## Autenticação
Credenciais de teste: `dev@martech.com / Senha@123`. O token JWT é salvo via `authTokenStorage`, nunca acessado diretamente por componentes. O Axios adiciona `Authorization: Bearer {token}` e trata `401` removendo o token.

## Arquitetura
Estrutura em camadas: `app`, `pages`, `widgets`, `features`, `entities`, `shared`, seguindo Feature-Sliced Design e separação de responsabilidades.

## Testes
```bash
npm run test:run
```

## Checklist final
- [x] Login funcionando
- [x] JWT armazenado corretamente
- [x] Rotas protegidas funcionando
- [x] Logout funcionando
- [x] Listagem de pedidos funcionando
- [x] Paginação funcionando
- [x] Criação de pedidos funcionando
- [x] Detalhes do pedido funcionando
- [x] Cancelamento funcionando
- [x] Erro de cancelamento duplicado tratado
- [x] Validações client-side implementadas
- [x] Erros da API exibidos corretamente
- [x] Loading states implementados
- [x] Empty states implementados
- [x] TanStack Query implementado
- [x] Axios interceptor implementado
- [x] Docker configurado
- [x] Testes implementados para LoginForm, CreateOrderForm, OrdersTable, ProtectedRoute, parser de erro e token storage
- [x] README completo
