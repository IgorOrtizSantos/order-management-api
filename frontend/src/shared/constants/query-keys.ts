export const QueryKeys = { orders: ['orders'] as const, order: (id: string) => ['order', id] as const } as const;
