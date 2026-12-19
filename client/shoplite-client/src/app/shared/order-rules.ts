const LARGE_ORDER_LIMIT = 500;

export function isLargeOrder(total: number): boolean {
  return total > LARGE_ORDER_LIMIT;
}
