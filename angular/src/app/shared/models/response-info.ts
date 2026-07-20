export interface ResponseInfo {
  code: string | null;
  message: string | null;
  details: string | null;
  data: Record<string, unknown> | null;
}
