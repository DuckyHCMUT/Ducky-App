import { useState, type SubmitEvent } from 'react';
import { FormField } from '../../components/FormField';
import { MoneyField } from '../../components/MoneyField';
import { ApiValidationError } from '../../lib/apiClient';
import { parseMoney } from '../../lib/money-helper';
import { createPurchaseOrder } from './purchaseOrderApi';
import { toFieldErrors, type FieldErrors } from './purchaseOrderErrors';
import { PurchaseItemFields, type PurchaseItemValues } from './PurchaseItemFields';

type PurchaseOrderValues = {
  shopName: string;
  orderDate: string;
  domesticShippingFee: string;
  serviceFee: string;
  items: PurchaseItemValues[];
};

function createEmptyItem(): PurchaseItemValues {
  return { key: crypto.randomUUID(), productName: '', quantity: '1', subtotal: '' };
}

function createEmptyOrder(): PurchaseOrderValues {
  return { shopName: '', orderDate: '', domesticShippingFee: '0', serviceFee: '0', items: [createEmptyItem()] };
}

type PurchaseOrderFormProps = {
  onCreated: () => void;
};

export function PurchaseOrderForm({ onCreated }: PurchaseOrderFormProps) {
  const [values, setValues] = useState(createEmptyOrder);
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({});
  const [failure, setFailure] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  function changeItem(changed: PurchaseItemValues) {
    setValues({
      ...values,
      items: values.items.map((item) => (item.key === changed.key ? changed : item)),
    });
  }

  function addItem() {
    setValues({ ...values, items: [...values.items, createEmptyItem()] });
  }

  function removeItem(key: string) {
    setValues({ ...values, items: values.items.filter((item) => item.key !== key) });
    // エラーは商品の順番と結び付いているので、順番が変わったら消す
    setFieldErrors({});
  }

  async function handleSubmit(event: SubmitEvent) {
    event.preventDefault(); // ブラウザーがページを読み込み直すのを止める
    setFieldErrors({});
    setFailure(null);
    setSuccess(null);
    setSubmitting(true);

    try {
      const order = await createPurchaseOrder({
        shopName: values.shopName,
        orderDate: values.orderDate,
        domesticShippingFee: parseMoney(values.domesticShippingFee),
        serviceFee: parseMoney(values.serviceFee),
        items: values.items.map((item) => ({
          productName: item.productName,
          quantity: Number(item.quantity),
          subtotal: parseMoney(item.subtotal),
        })),
      });
      setValues(createEmptyOrder());
      setSuccess(`「${order.shopName}」の注文を登録しました。`);
      onCreated();
    } catch (error) {
      if (error instanceof ApiValidationError) {
        setFieldErrors(toFieldErrors(error.errors));
        setFailure('登録できませんでした。入力内容を確認してください。');
      } else {
        console.error(error);
        setFailure('登録できませんでした。APIが起動しているか確認してください。');
      }
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <section>
      <h2>注文の登録</h2>
      <form onSubmit={handleSubmit}>
        {/* 送信中は全体を無効にして、二重の登録を防ぐ */}
        <fieldset className="plain" disabled={submitting}>
          <div className="field-row">
            <FormField
              label="ショップ"
              type="text"
              maxLength={50}
              value={values.shopName}
              error={fieldErrors.shopName}
              onChange={(shopName) => setValues({ ...values, shopName })}
            />
            <FormField
              label="注文日"
              type="date"
              max="9999-12-31" // 年を4桁までにする
              value={values.orderDate}
              error={fieldErrors.orderDate}
              onChange={(orderDate) => setValues({ ...values, orderDate })}
            />
          </div>
          <div className="field-row">
            <MoneyField
              label="国内送料(円)"
              value={values.domesticShippingFee}
              error={fieldErrors.domesticShippingFee}
              onChange={(domesticShippingFee) => setValues({ ...values, domesticShippingFee })}
            />
            <MoneyField
              label="手数料(円)"
              value={values.serviceFee}
              error={fieldErrors.serviceFee}
              onChange={(serviceFee) => setValues({ ...values, serviceFee })}
            />
          </div>

          {values.items.map((item, index) => (
            <PurchaseItemFields
              key={item.key}
              item={item}
              index={index}
              errors={fieldErrors}
              canRemove={values.items.length > 1}
              onChange={changeItem}
              onRemove={() => removeItem(item.key)}
            />
          ))}
          {fieldErrors.items && <p className="error">{fieldErrors.items}</p>}

          <div className="actions">
            <button type="button" onClick={addItem}>商品を追加</button>
            <button type="submit">{submitting ? '登録中...' : '登録'}</button>
          </div>
        </fieldset>
      </form>
      {failure && <p role="alert" className="error">{failure}</p>}
      {success && <p role="status">{success}</p>}
    </section>
  );
}
