export const AppRoutes = { login: '/login', orders: '/orders', newOrder: '/orders/new', orderDetails: (id: string) => `/orders/${id}` } as const;
