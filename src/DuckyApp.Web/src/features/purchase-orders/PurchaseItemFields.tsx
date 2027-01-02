import { FormField } from '../../components/FormField';
import { MoneyField } from '../../components/MoneyField';
import type { FieldErrors } from './purchaseOrderErrors';

// 入力中の値。数字も、入力欄では文字列として扱う
export type PurchaseItemValues = {
  key: string; // React の key に使うだけで、API には送らない
  productName: string;
  quantity: string;
  subtotal: string;
};

type PurchaseItemFieldsProps = {
  item: PurchaseItemValues;
  index: number;
  errors: FieldErrors;
  canRemove: boolean;
  onChange: (item: PurchaseItemValues) => void;
  onRemove: () => void;
};

export function PurchaseItemFields({ item, index, errors, canRemove, onChange, onRemove }: PurchaseItemFieldsProps) {
  const name = `items[${index}]`;

  return (
    <fieldset>
      <legend>商品{index + 1}</legend>
      <FormField
        label="商品名"
        type="text"
        maxLength={500}
        value={item.productName}
        error={errors[`${name}.productName`]}
        onChange={(productName) => onChange({ ...item, productName })}
      />
      <div className="field-row">
        <FormField
          label="個数"
          type="number"
          value={item.quantity}
          error={errors[`${name}.quantity`]}
          onChange={(quantity) => onChange({ ...item, quantity })}
        />
        <MoneyField
          label="小計(円)"
          value={item.subtotal}
          error={errors[`${name}.subtotal`]}
          onChange={(subtotal) => onChange({ ...item, subtotal })}
        />
      </div>
      {canRemove && (
        <button type="button" onClick={onRemove} aria-label={`商品${index + 1}を削除`}>
          削除
        </button>
      )}
    </fieldset>
  );
}
