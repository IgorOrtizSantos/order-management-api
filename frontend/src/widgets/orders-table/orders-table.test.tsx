import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it, vi } from 'vitest';
import { OrdersTable } from './orders-table';
import type { Order } from '@/entities/order';

const pendingOrder: Order = {
  id: '08fdcab0-b489-4d19-86b9-9e37beaa1dd9',
  customerId: '2f59740e-b8f5-4b5a-9f60-064c31a8dc61',
  status: 'Pending',
  createdAt: '2026-06-06T18:03:06.5654236Z',
  totalAmount: 4740,
  items: [],
};

describe('OrdersTable', () => {
  it('exibe empty state quando não há pedidos', () => {
    render(<OrdersTable orders={[]} onCancel={vi.fn()} />);
    expect(screen.getByText('Nenhum pedido encontrado.')).toBeInTheDocument();
  });

  it('exibe pedido e dispara cancelamento apenas para status Pending', async () => {
    const onCancel = vi.fn();
    render(<MemoryRouter><OrdersTable orders={[pendingOrder]} onCancel={onCancel} /></MemoryRouter>);
    expect(screen.getByText('Pending')).toBeInTheDocument();
    await userEvent.click(screen.getByRole('button', { name: /cancelar/i }));
    expect(onCancel).toHaveBeenCalledWith(pendingOrder);
  });
});
