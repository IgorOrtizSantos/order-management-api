import { render, screen } from '@testing-library/react';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { beforeEach, describe, expect, it } from 'vitest';
import { ProtectedRoute } from './protected-route';
import { authTokenStorage } from '@/shared/lib/auth-token-storage';

function TestRoutes() {
  return (
    <MemoryRouter initialEntries={['/orders']}>
      <Routes>
        <Route path="/login" element={<span>Login page</span>} />
        <Route element={<ProtectedRoute />}>
          <Route path="/orders" element={<span>Orders page</span>} />
        </Route>
      </Routes>
    </MemoryRouter>
  );
}

describe('ProtectedRoute', () => {
  beforeEach(() => localStorage.clear());

  it('redireciona para login quando não há token', () => {
    render(<TestRoutes />);
    expect(screen.getByText('Login page')).toBeInTheDocument();
  });

  it('permite acesso quando há token', () => {
    authTokenStorage.set('jwt-token');
    render(<TestRoutes />);
    expect(screen.getByText('Orders page')).toBeInTheDocument();
  });
});
