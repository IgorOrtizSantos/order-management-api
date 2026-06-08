import axios from 'axios';
import { env } from '@/shared/config/env';
import { authTokenStorage } from '@/shared/lib/auth-token-storage';
import { AppRoutes } from '@/shared/constants/app-routes';
export const httpClient = axios.create({ baseURL: env.apiBaseUrl, headers: { 'Content-Type': 'application/json' } });
httpClient.interceptors.request.use((config) => { const token = authTokenStorage.get(); if (token) config.headers.Authorization = `Bearer ${token}`; return config; });
httpClient.interceptors.response.use((r) => r, (error) => { if (error.response?.status === 401) { authTokenStorage.remove(); if (window.location.pathname !== AppRoutes.login) window.location.assign(AppRoutes.login); } return Promise.reject(error); });
