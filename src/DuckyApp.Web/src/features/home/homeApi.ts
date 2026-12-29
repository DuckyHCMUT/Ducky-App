import { getJson } from '../../lib/apiClient';

// Mirrors HomeResponse in DuckyApp.RestServices.
export type HomeResponse = {
  message: string;
  serverTime: string;
};

export function getHome(signal?: AbortSignal) {
  return getJson<HomeResponse>('/api/home', signal);
}
