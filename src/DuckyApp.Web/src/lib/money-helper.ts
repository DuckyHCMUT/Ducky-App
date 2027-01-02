// 全角の数字を半角に直し、コンマ、空白、円の記号を取る
function normalize(text: string) {
  return text.normalize('NFKC').replace(/[,、\s¥円]/g, '');
}

// 金額の入力欄に入れてよい文字だけなら true
export function isMoneyText(text: string) {
  return /^\d*$/.test(normalize(text));
}

// 入力中の文字にコンマを付ける。カーソルは、左にある数字の個数が変わらない位置に移す
export function addCommas(text: string, cursor: number) {
  // 「0」のあとに「5」を入力したときは、「05」ではなく「5」にする
  const before = normalize(text.slice(0, cursor)).replace(/^0+(?=\d)/, '');
  const digits = before + normalize(text.slice(cursor));
  if (!/^\d*$/.test(digits)) {
    return { text, cursor };
  }

  // うしろにある数字の個数が3の倍数になる場所に、コンマを入れる
  const formatted = digits.replace(/\B(?=(\d{3})+$)/g, ',');

  let newCursor = 0;
  for (let digitCount = 0; digitCount < before.length; newCursor++) {
    if (formatted[newCursor] !== ',') {
      digitCount++;
    }
  }

  return { text: formatted, cursor: newCursor };
}

// 入力が終わった文字を整える(「007」は「7」になる)。数字として読めないときは、そのまま返す
export function formatMoney(text: string) {
  const digits = normalize(text);
  return /^\d+$/.test(digits) ? BigInt(digits).toLocaleString('ja-JP') : text;
}

// 「10,000」を 10000 にする。読めないときは NaN にする(JSON では null になり、API が400を返す)
export function parseMoney(text: string) {
  const digits = normalize(text);
  return /^\d+$/.test(digits) ? Number(digits) : NaN;
}
