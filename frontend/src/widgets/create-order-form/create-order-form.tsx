import { zodResolver } from '@hookform/resolvers/zod';
import { useFieldArray, useForm } from 'react-hook-form';
import { useNavigate } from 'react-router-dom';

import {
  createOrderSchema,
  type CreateOrderFormData,
  useCreateOrder,
} from '@/features/orders/create-order';
import { AppRoutes } from '@/shared/constants/app-routes';
import { formatCurrency } from '@/shared/formatters/format-currency';
import { parseApiError } from '@/shared/lib/parse-api-error';
import { Alert } from '@/shared/ui/alert';
import { Button } from '@/shared/ui/button';
import { Card } from '@/shared/ui/card';
import { FieldError } from '@/shared/ui/form';
import { Input } from '@/shared/ui/input';

const defaultValues: CreateOrderFormData = {
  customerId: '2f59740e-b8f5-4b5a-9f60-064c31a8dc61',
  items: [
    {
      productName: 'Notebook Dell',
      quantity: 1,
      unitPrice: 4500,
    },
  ],
};

export function CreateOrderForm() {
  const navigate = useNavigate();
  const createOrderMutation = useCreateOrder();

  const form = useForm<CreateOrderFormData>({
    resolver: zodResolver(createOrderSchema),
    defaultValues,
  });

  const { fields, append, remove } = useFieldArray({
    control: form.control,
    name: 'items',
  });

  const items = form.watch('items');

  const previewTotal = items.reduce((sum, item) => {
    return sum + (Number(item.quantity) || 0) * (Number(item.unitPrice) || 0);
  }, 0);

  const apiError = createOrderMutation.error
    ? parseApiError(createOrderMutation.error)
    : null;

  function handleAddItem() {
    append({
      productName: '',
      quantity: 1,
      unitPrice: 1,
    });
  }

  function handleSubmit(data: CreateOrderFormData) {
    createOrderMutation.mutate(data, {
      onSuccess: (order) => {
        navigate(AppRoutes.orderDetails(order.id));
      },
    });
  }

  return (
    <Card>
      <form className="space-y-6" onSubmit={form.handleSubmit(handleSubmit)}>
        <div>
          <label htmlFor="customerId" className="text-sm font-medium">
            CustomerId
          </label>

          <Input id="customerId" {...form.register('customerId')} />

          <FieldError message={form.formState.errors.customerId?.message} />
        </div>

        <div className="space-y-4">
          <div className="flex items-center justify-between gap-4">
            <h2 className="font-semibold">Itens</h2>

            <Button type="button" variant="outline" onClick={handleAddItem}>
              Adicionar item
            </Button>
          </div>

          {fields.map((field, index) => {
            const productNameId = `items-${index}-productName`;
            const quantityId = `items-${index}-quantity`;
            const unitPriceId = `items-${index}-unitPrice`;

            return (
              <div
                key={field.id}
                className="grid gap-3 rounded-lg border p-4 md:grid-cols-[1fr_120px_160px_auto]"
              >
                <div>
                  <label htmlFor={productNameId} className="text-sm font-medium">
                    Produto
                  </label>

                  <Input
                    id={productNameId}
                    {...form.register(`items.${index}.productName`)}
                  />

                  <FieldError
                    message={
                      form.formState.errors.items?.[index]?.productName?.message
                    }
                  />
                </div>

                <div>
                  <label htmlFor={quantityId} className="text-sm font-medium">
                    Qtd.
                  </label>

                  <Input
                    id={quantityId}
                    type="number"
                    step="1"
                    {...form.register(`items.${index}.quantity`)}
                  />

                  <FieldError
                    message={
                      form.formState.errors.items?.[index]?.quantity?.message
                    }
                  />
                </div>

                <div>
                  <label htmlFor={unitPriceId} className="text-sm font-medium">
                    Preço
                  </label>

                  <Input
                    id={unitPriceId}
                    type="number"
                    step="0.01"
                    {...form.register(`items.${index}.unitPrice`)}
                  />

                  <FieldError
                    message={
                      form.formState.errors.items?.[index]?.unitPrice?.message
                    }
                  />
                </div>

                <Button
                  type="button"
                  variant="destructive"
                  className="self-end"
                  onClick={() => remove(index)}
                  disabled={fields.length === 1}
                >
                  Remover
                </Button>
              </div>
            );
          })}

          <FieldError message={form.formState.errors.items?.message} />
        </div>

        <div className="text-right text-lg font-semibold">
          Preview: {formatCurrency(previewTotal)}
        </div>

        {apiError ? (
          <Alert>
            <p>{apiError.message}</p>

            {apiError.details.map((detail) => (
              <p key={detail}>{detail}</p>
            ))}
          </Alert>
        ) : null}

        <div className="flex justify-end gap-2">
          <Button
            type="button"
            variant="outline"
            onClick={() => navigate(AppRoutes.orders)}
          >
            Voltar
          </Button>

          <Button type="submit" disabled={createOrderMutation.isPending}>
            {createOrderMutation.isPending ? 'Criando...' : 'Criar pedido'}
          </Button>
        </div>
      </form>
    </Card>
  );
}