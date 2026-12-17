import { MatPaginatorIntl } from '@angular/material/paginator';

/** Returns the texts of a paginator in the language of the user-interface. */
export function createPaginatorTexts(): MatPaginatorIntl {
  const result: MatPaginatorIntl = new MatPaginatorIntl();
  result.itemsPerPageLabel = $localize`:@@paginator.items-per-page:Entries per page`;
  result.firstPageLabel = $localize`:@@paginator.first-page:First page`;
  result.previousPageLabel = $localize`:@@paginator.previous-page:Previous page`;
  result.nextPageLabel = $localize`:@@paginator.next-page:Next page`;
  result.lastPageLabel = $localize`:@@paginator.last-page:Last page`;
  result.getRangeLabel = getRangeLabel;
  return result;
}

/** Returns which entries are shown, for example "26 – 50 / 120". It consists only of numbers, so there is nothing to translate. */
export function getRangeLabel(page: number, pageSize: number, length: number): string {
  if (length === 0) {
    return '0 / 0';
  }
  const first: number = page * pageSize + 1;
  return `${first} – ${Math.min(first + pageSize - 1, length)} / ${length}`;
}
