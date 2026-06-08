import type { Config } from 'tailwindcss';
export default { darkMode: ['class'], content: ['./index.html','./src/**/*.{ts,tsx}'], theme: { extend: { borderRadius: { lg: '0.75rem' } } }, plugins: [] } satisfies Config;
