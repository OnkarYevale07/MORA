import { Injectable, inject } from '@angular/core';
import * as XLSX from 'xlsx';
import { ToastService } from './toast.service';

@Injectable({ providedIn: 'root' })
export class CsvImportExportService {
  private readonly toast = inject(ToastService);

  exportCsv(
    filename: string,
    headers: string[],
    rows: (string | number | boolean | null | undefined)[][]
  ): void {
    this.exportExcel(filename, headers, rows);
  }

  exportExcel(
    filename: string,
    headers: string[],
    rows: (string | number | boolean | null | undefined)[][]
  ): void {
    const xlsxFilename = filename.replace(/\.(csv|xls)$/i, '.xlsx');
    const normalizedRows = rows.map((row) =>
      row.map((cell) => (cell === null || cell === undefined ? '' : cell))
    );
    const worksheet = XLSX.utils.aoa_to_sheet([headers, ...normalizedRows]);
    const workbook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(workbook, worksheet, 'Data');
    XLSX.writeFile(workbook, xlsxFilename);
    this.toast.success('Exported Excel', xlsxFilename);
  }

  downloadTemplate(
    filename: string,
    headers: string[],
    sampleRow: (string | number | boolean)[]
  ): void {
    this.exportExcel(filename, headers, [sampleRow]);
  }

  parseExcel(buffer: ArrayBuffer): Record<string, string>[] {
    const workbook = XLSX.read(buffer, { type: 'array' });
    const firstSheetName = workbook.SheetNames[0];
    if (!firstSheetName) return [];

    const worksheet = workbook.Sheets[firstSheetName];
    const rawRows = XLSX.utils.sheet_to_json<Record<string, unknown>>(worksheet, {
      defval: '',
    });

    return rawRows.map((row) => {
      const normalized: Record<string, string> = {};
      for (const [key, val] of Object.entries(row)) {
        const cleanKey = key.trim();
        if (cleanKey) {
          normalized[cleanKey] = String(val ?? '').trim();
        }
      }
      return normalized;
    });
  }
}
