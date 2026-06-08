const TOKEN_KEY = 'order-management.access-token';
export const authTokenStorage = {
  get(): string | null { return window.localStorage.getItem(TOKEN_KEY); },
  set(token: string): void { window.localStorage.setItem(TOKEN_KEY, token); },
  remove(): void { window.localStorage.removeItem(TOKEN_KEY); },
  has(): boolean { return Boolean(window.localStorage.getItem(TOKEN_KEY)); }
};
