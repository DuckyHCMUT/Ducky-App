import type { ApiErrors } from '../../lib/apiClient';

// キーは「shopName」や「items[0].quantity」の形、値は画面に出すメッセージ
export type FieldErrors = Record<string, string>;

const feeMessage = '0円から10,000,000円までの金額を入力してください。';

// API のメッセージは英語なので、項目ごとに日本語のメッセージを用意する。
// 範囲や文字数は CreatePurchaseOrderRequestDto と CreatePurchaseItemRequestDto に合わせる
const messages: Record<string, string> = {
  'shopName': 'ショップ名を50文字以内で入力してください。',
  'orderDate': '注文日を正しく入力してください。',
  'domesticShippingFee': feeMessage,
  'serviceFee': feeMessage,
  'items': '商品は1件から100件まで登録できます。',
  'items[].productName': '商品名を500文字以内で入力してください。',
  'items[].quantity': '1以上の個数を入力してください。大きすぎる数は登録できません。',
  'items[].subtotal': feeMessage,
};

export function toFieldErrors(apiErrors: ApiErrors): FieldErrors {
  const fieldErrors: FieldErrors = {};

  for (const key of Object.keys(apiErrors)) {
    const name = toFieldName(key);
    const message = messages[name.replace(/\[\d+\]/, '[]')];
    if (message) {
      fieldErrors[name] = message;
    }
  }

  return fieldErrors;
}

// 「Items[0].Quantity」(値の範囲などのエラー)と「$.items[0].quantity」(JSON を読めないエラー)を、
// どちらも「items[0].quantity」にそろえる
function toFieldName(key: string) {
  return key
    .replace(/^\$\./, '')
    .split('.')
    .map((part) => part.charAt(0).toLowerCase() + part.slice(1))
    .join('.');
}
