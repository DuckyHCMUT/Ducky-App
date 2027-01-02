import { useEffect, useState } from 'react';
import { getPurchaseOrders, type PurchaseOrderResponse } from './purchaseOrderApi';
import { PurchaseOrderRow } from './PurchaseOrderRow';

type PurchaseOrderListProps = {
  createdCount: number;
};

export function PurchaseOrderList({ createdCount }: PurchaseOrderListProps) {
  // null は「まだ読み込んでいない」、空の配列は「注文が1件もない」
  const [orders, setOrders] = useState<PurchaseOrderResponse[] | null>(null);
  const [failed, setFailed] = useState(false);

  useEffect(() => {
    const controller = new AbortController();

    getPurchaseOrders(controller.signal)
      .then((loaded) => {
        setOrders(loaded);
        setFailed(false); // 前に失敗していても、読み込めたら一覧を出す
      })
      .catch((error: unknown) => {
        // 画面が閉じられて中止したときは、エラーとして扱わない
        if (controller.signal.aborted) {
          return;
        }
        console.error(error);
        setFailed(true);
      });

    return () => controller.abort();
  }, [createdCount]); // 最初の表示と、createdCount が変わったときに読み込む

  return (
    <section>
      <h2>注文の一覧</h2>
      {failed ? (
        <p role="alert">注文を読み込めませんでした。</p>
      ) : orders === null ? (
        <p>読み込み中...</p>
      ) : orders.length === 0 ? (
        <p>注文はまだありません。</p>
      ) : (
        <>
          <p className="muted">合計には、送料と手数料が含まれます。</p>
          <div className="table-scroll">
            <table>
              <thead>
                <tr>
                  <th scope="col">注文日</th>
                  <th scope="col">ショップ</th>
                  <th scope="col">商品</th>
                  <th scope="col" className="amount">合計</th>
                  <th scope="col">配送</th>
                </tr>
              </thead>
              <tbody>
                {orders.map((order) => (
                  <PurchaseOrderRow key={order.id} order={order} />
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}
    </section>
  );
}
