import { useId } from 'react';

type FormFieldProps = {
  label: string;
  type: 'text' | 'number' | 'date';
  value: string;
  error?: string;
  onChange: (value: string) => void;
};

// ラベル、入力欄、エラーメッセージの1組
export function FormField({ label, type, value, error, onChange }: FormFieldProps) {
  const id = useId();
  const errorId = `${id}-error`;

  return (
    <div className="field">
      <label htmlFor={id}>{label}</label>
      <input
        id={id}
        type={type}
        value={value}
        onChange={(event) => onChange(event.target.value)}
        required
        aria-invalid={error !== undefined}
        aria-describedby={error ? errorId : undefined}
      />
      {error && <p id={errorId} className="error">{error}</p>}
    </div>
  );
}
