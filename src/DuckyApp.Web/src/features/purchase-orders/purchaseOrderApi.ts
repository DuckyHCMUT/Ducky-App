import { getJson } from '../../lib/apiClient';

// PurchaseItemResponseDto と同じ形
export type PurchaseItemResponse = {
  id: number;
  purchaseOrderId: number;
  productName: string;
  quantity: number;
  subtotal: number;
};

// PurchaseOrderResponseDto と同じ形
export type PurchaseOrderResponse = {
  id: number;
  shipmentId: number | null;
  shopName: string;
  orderDate: string; // DateOnly は「2026-04-23」の形の文字列で届く
  domesticShippingFee: number;
  serviceFee: number;
  items: PurchaseItemResponse[];
  total: number;
};

export function getPurchaseOrders(signal?: AbortSignal) {
  return getJson<PurchaseOrderResponse[]>('/api/purchase-orders', signal);
}
