import type { PurchaseOrderResponse } from './purchaseOrderApi';

const yen = new Intl.NumberFormat('ja-JP', { style: 'currency', currency: 'JPY' });

type PurchaseOrderRowProps = {
  order: PurchaseOrderResponse;
};

export function PurchaseOrderRow({ order }: PurchaseOrderRowProps) {
  return (
    <tr>
      <td className="nowrap">{order.orderDate.replace(/-/g, '/')}</td>
      <td>{order.shopName}</td>
      <td>
        <ul>
          {order.items.map((item) => (
            <li key={item.id}>
              {item.productName} × {item.quantity}
            </li>
          ))}
        </ul>
      </td>
      <td className="amount nowrap">{yen.format(order.total)}</td>
      <td className="nowrap">{order.shipmentId === null ? '未登録' : '登録済み'}</td>
    </tr>
  );
}
