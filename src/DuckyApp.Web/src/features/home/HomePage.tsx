import { useEffect, useState } from 'react';
import { PurchaseOrderList } from '../purchase-orders/PurchaseOrderList';
import { getHome, type HomeResponse } from './homeApi';

export function HomePage() {
  const [home, setHome] = useState<HomeResponse | null>(null);
  const [failed, setFailed] = useState(false);

  useEffect(() => {
    // StrictMode mounts twice in development; aborting discards the first request.
    const controller = new AbortController();

    getHome(controller.signal)
      .then(setHome)
      .catch((error: unknown) => {
        if (controller.signal.aborted) {
          return;
        }
        console.error(error);
        setFailed(true);
      });

    return () => controller.abort();
  }, []);

  return (
    <main>
      <h1>Ducky-App</h1>
      {failed ? (
        <p role="alert">APIに接続できませんでした。APIが起動しているか確認してください。</p>
      ) : home ? (
        <>
          <p>{home.message}</p>
          <p className="muted">サーバー時刻: {new Date(home.serverTime).toLocaleString('ja-JP')}</p>
        </>
      ) : (
        <p>読み込み中...</p>
      )}
      <PurchaseOrderList />
    </main>
  );
}
