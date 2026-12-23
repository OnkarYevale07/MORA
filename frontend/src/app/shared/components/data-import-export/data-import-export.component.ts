import { Component, ElementRef, inject, input, output, viewChild } from '@angular/core';
import { LucideAngularModule, Download, Upload, FileSpreadsheet } from 'lucide-angular';
import { CsvImportExportService } from '../../../core/services/csv-import-export.service';
import { ToastService } from '../../../core/services/toast.service';

@Component({
  selector: 'app-data-import-export',
  standalone: true,
  imports: [LucideAngularModule],
  template: `
    <div class="inline-flex flex-wrap items-center gap-2">
      <button
        type="button"
        (click)="exportClick.emit()"
        class="inline-flex items-center gap-1.5 rounded-md border border-zinc-300 bg-white px-3 py-1.5 text-xs font-medium text-zinc-700 hover:bg-zinc-50 transition-colors"
      >
        <lucide-icon [img]="Download" class="h-3.5 w-3.5 text-teal-700" />
        Export Excel
      </button>

      @if (allowImport()) {
        <input
          #fileInput
          type="file"
          accept=".xlsx,.xls,application/vnd.openxmlformats-officedocument.spreadsheetml.sheet,application/vnd.ms-excel"
          class="hidden"
          (change)="onFileSelected($event)"
        />
        <button
          type="button"
          (click)="fileInputRef()?.nativeElement?.click()"
          class="inline-flex items-center gap-1.5 rounded-md border border-zinc-300 bg-white px-3 py-1.5 text-xs font-medium text-zinc-700 hover:bg-zinc-50 transition-colors"
        >
          <lucide-icon [img]="Upload" class="h-3.5 w-3.5 text-teal-700" />
          Import Excel
        </button>

        @if (templateHeaders().length > 0) {
          <button
            type="button"
            (click)="downloadSample()"
            title="Download sample Excel template (.xlsx)"
            class="inline-flex items-center gap-1 rounded-md border border-zinc-200 bg-zinc-50 px-2.5 py-1.5 text-xs font-medium text-zinc-600 hover:bg-zinc-100 transition-colors"
          >
            <lucide-icon [img]="FileSpreadsheet" class="h-3.5 w-3.5" />
            Template
          </button>
        }
      }
    </div>
  `,
})
export class DataImportExportComponent {
  private readonly excel = inject(CsvImportExportService);
  private readonly toast = inject(ToastService);

  readonly allowImport = input(false);
  readonly entityName = input('data');
  readonly templateHeaders = input<string[]>([]);
  readonly templateSampleRow = input<(string | number | boolean)[]>([]);

  readonly exportClick = output<void>();
  readonly importRows = output<Record<string, string>[]>();

  readonly fileInputRef = viewChild<ElementRef<HTMLInputElement>>('fileInput');

  readonly Download = Download;
  readonly Upload = Upload;
  readonly FileSpreadsheet = FileSpreadsheet;

  downloadSample(): void {
    this.excel.downloadTemplate(
      `mora-${this.entityName()}-template.xlsx`,
      this.templateHeaders(),
      this.templateSampleRow()
    );
  }

  onFileSelected(event: Event): void {
    const inputEl = event.target as HTMLInputElement;
    const file = inputEl.files?.[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onload = () => {
      try {
        const buffer = reader.result as ArrayBuffer;
        const rows = this.excel.parseExcel(buffer);
        if (rows.length === 0) {
          this.toast.error('Empty or invalid Excel file', 'Please check the sheet headers and rows.');
        } else {
          this.importRows.emit(rows);
        }
      } catch {
        this.toast.error('Failed to read Excel file', 'Please upload a valid .xlsx or .xls workbook.');
      } finally {
        inputEl.value = '';
      }
    };
    reader.readAsArrayBuffer(file);
  }
}
