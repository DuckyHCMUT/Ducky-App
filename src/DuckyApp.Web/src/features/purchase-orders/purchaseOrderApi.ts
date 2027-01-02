import { getJson, postJson } from '../../lib/apiClient';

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

// CreatePurchaseItemRequestDto と同じ形
export type CreatePurchaseItemRequest = {
  productName: string;
  quantity: number;
  subtotal: number;
};

// CreatePurchaseOrderRequestDto と同じ形
export type CreatePurchaseOrderRequest = {
  shopName: string;
  orderDate: string;
  domesticShippingFee: number;
  serviceFee: number;
  items: CreatePurchaseItemRequest[];
};

export function getPurchaseOrders(signal?: AbortSignal) {
  return getJson<PurchaseOrderResponse[]>('/api/purchase-orders', signal);
}

export function createPurchaseOrder(request: CreatePurchaseOrderRequest) {
  return postJson<PurchaseOrderResponse>('/api/purchase-orders', request);
}
