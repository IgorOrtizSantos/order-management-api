import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { CreateOrderForm } from './create-order-form';

const mutate = vi.fn();
vi.mock('@/features/orders/create-order', async () => {
  const z = await import('zod');
  return {
    createOrderSchema: z.object({
      customerId: z.string().uuid('Informe um Guid válido'),
      items: z.array(z.object({
        productName: z.string().min(1, 'Informe o produto'),
        quantity: z.coerce.number().positive('Quantidade deve ser maior que zero'),
        unitPrice: z.coerce.number().positive('Preço deve ser maior que zero'),
      })).min(1, 'Adicione ao menos um item'),
    }),
    useCreateOrder: () => ({ mutate, isPending: false, error: null }),
  };
});

describe('CreateOrderForm', () => {
  beforeEach(() => mutate.mockClear());

  it('exibe preview calculado e permite adicionar item', async () => {
    render(<MemoryRouter><CreateOrderForm /></MemoryRouter>);
    expect(screen.getByText(/Preview:/)).toHaveTextContent('R$');
    await userEvent.click(screen.getByRole('button', { name: /adicionar item/i }));
    expect(screen.getAllByLabelText(/produto/i)).toHaveLength(2);
  });
});
