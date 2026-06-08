import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { LoginForm } from './login-form';

const mutate = vi.fn();
vi.mock('../model/use-login', () => ({ useLogin: () => ({ mutate, isPending: false, error: null }) }));

describe('LoginForm', () => {
  beforeEach(() => mutate.mockClear());

  it('renderiza credenciais de teste e envia login', async () => {
    render(<MemoryRouter><LoginForm /></MemoryRouter>);
    expect(screen.getByText(/dev@martech.com \/ Senha@123/i)).toBeInTheDocument();
    await userEvent.click(screen.getByRole('button', { name: /entrar/i }));
    expect(mutate).toHaveBeenCalled();
  });
});
