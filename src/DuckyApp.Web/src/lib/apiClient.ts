// 400 の errors。キーは項目の名前、値はメッセージの配列
export type ApiErrors = Record<string, string[]>;

// API が入力エラー(400)を返したときに投げる
export class ApiValidationError extends Error {
  readonly errors: ApiErrors;

  constructor(message: string, errors: ApiErrors) {
    super(message);
    this.errors = errors;
  }
}

export async function getJson<T>(path: string, signal?: AbortSignal): Promise<T> {
  const response = await fetch(path, { signal });
  if (!response.ok) {
    throw new Error(`GET ${path} failed: ${response.status}`);
  }
  return (await response.json()) as T;
}

export async function postJson<T>(path: string, body: unknown): Promise<T> {
  const response = await fetch(path, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  });
  if (!response.ok) {
    const message = `POST ${path} failed: ${response.status}`;
    if (response.status === 400) {
      const problem = (await response.json()) as { errors?: ApiErrors };
      throw new ApiValidationError(message, problem.errors ?? {});
    }
    throw new Error(message);
  }
  return (await response.json()) as T;
}
