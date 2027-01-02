import type { KeyboardEvent } from 'react';
import { addCommas, formatMoney, isMoneyText } from '../lib/money-helper';
import { FormField } from './FormField';

type MoneyFieldProps = {
  label: string;
  value: string;
  error?: string;
  onChange: (value: string) => void;
};

// 金額の入力欄。type="number" はコンマを表示できないので、type="text" を使う
export function MoneyField({ label, value, error, onChange }: MoneyFieldProps) {
  function changeWithCommas(input: HTMLInputElement) {
    const { text, cursor } = addCommas(input.value, input.selectionStart ?? input.value.length);
    // React が入力欄を書き換えると、カーソルが最後に移ってしまう。
    // 先に同じ値を入れておくと、React は書き換えないので、カーソルの位置を自分で決められる
    input.value = text;
    input.setSelectionRange(cursor, cursor);
    onChange(text);
  }

  return (
    <FormField
      label={label}
      type="text"
      inputMode="numeric" // スマートフォンで数字のキーボードを出す
      value={value}
      error={error}
      onChange={(text, event) => {
        // 日本語入力の変換中に値を変えると、入力が乱れる。変換中はそのままにして、確定したあとで付ける
        if ((event.nativeEvent as InputEvent).isComposing) {
          onChange(text);
        } else {
          changeWithCommas(event.target);
        }
      }}
      onCompositionEnd={(event) => changeWithCommas(event.currentTarget)}
      onBeforeInput={(event) => {
        // 数字ではない文字は、入力される前に止める
        if (!isMoneyText(event.data)) {
          event.preventDefault();
        }
      }}
      onKeyDown={skipComma}
      onBlur={() => onChange(formatMoney(value))}
    />
  );
}

// コンマだけを消しても、すぐにまた付く。消すキーが押されたら、先にカーソルをコンマの向こうへ移し、隣の数字を消す
function skipComma(event: KeyboardEvent<HTMLInputElement>) {
  const input = event.currentTarget;
  const cursor = input.selectionStart;
  if (cursor === null || cursor !== input.selectionEnd) {
    return; // 範囲を選んでいるときは、その範囲が消えるだけでよい
  }

  if (event.key === 'Backspace' && input.value[cursor - 1] === ',') {
    input.setSelectionRange(cursor - 1, cursor - 1);
  } else if (event.key === 'Delete' && input.value[cursor] === ',') {
    input.setSelectionRange(cursor + 1, cursor + 1);
  }
}
