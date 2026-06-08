import { format } from 'date-fns';
export const formatDate = (iso: string) => format(new Date(iso), 'dd/MM/yyyy HH:mm');
