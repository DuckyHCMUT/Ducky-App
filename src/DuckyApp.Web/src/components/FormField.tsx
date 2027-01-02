import { useId, type ChangeEvent, type ComponentProps } from 'react';

// label などのほかに、input の属性(type、maxLength など)もそのまま受け取る
type FormFieldProps = Omit<ComponentProps<'input'>, 'value' | 'onChange'> & {
  label: string;
  value: string;
  error?: string;
  onChange: (value: string, event: ChangeEvent<HTMLInputElement>) => void;
};

// ラベル、入力欄、エラーメッセージの1組
export function FormField({ label, error, onChange, ...inputProps }: FormFieldProps) {
  const id = useId();
  const errorId = `${id}-error`;

  return (
    <div className="field">
      <label htmlFor={id}>{label}</label>
      <input
        {...inputProps}
        id={id}
        onChange={(event) => onChange(event.target.value, event)}
        required
        aria-invalid={error !== undefined}
        aria-describedby={error ? errorId : undefined}
      />
      {error && <p id={errorId} className="error">{error}</p>}
    </div>
  );
}
