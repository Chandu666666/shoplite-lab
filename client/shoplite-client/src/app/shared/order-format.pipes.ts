import { Pipe, PipeTransform } from '@angular/core';

const STATUS_LABELS: Record<number, string> = {
  1: 'Open',
  2: 'Paid',
  3: 'Closed',
};

@Pipe({ name: 'statusLabel' })
export class StatusLabelPipe implements PipeTransform {
  transform(status: number): string {
    return STATUS_LABELS[status] ?? 'Unknown';
  }
}

@Pipe({ name: 'money' })
export class MoneyPipe implements PipeTransform {
  transform(value: number): string {
    return '$' + (Math.round(value * 100) / 100).toFixed(2);
  }
}
