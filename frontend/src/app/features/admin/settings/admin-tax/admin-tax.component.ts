import { Component, inject } from '@angular/core';
import { AdminConfigService } from '../../../../core/services/admin-config.service';
import { CsvImportExportService } from '../../../../core/services/csv-import-export.service';
import { ToastService } from '../../../../core/services/toast.service';
import { DataImportExportComponent } from '../../../../shared/components/data-import-export/data-import-export.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-admin-tax',
  standalone: true,
  imports: [DataImportExportComponent, StatusBadgeComponent],
  templateUrl: './admin-tax.component.html',
})
export class AdminTaxComponent {
  readonly adminConfig = inject(AdminConfigService);
  private readonly csv = inject(CsvImportExportService);
  private readonly toast = inject(ToastService);

  readonly templateHeaders = ['Name', 'Category', 'HsnCode', 'RatePercent', 'Inclusive', 'Active'];
  readonly templateSample = ['GST Electronics 18%', 'Electronics', '8518', '18', 'true', 'true'];

  exportCsv(): void {
    this.csv.exportExcel(
      'mora-tax-rules.xlsx',
      this.templateHeaders,
      this.adminConfig.taxRules().map((r) => [
        r.name,
        r.category,
        r.hsnCode,
        r.ratePercent,
        r.inclusive,
        r.active,
      ])
    );
  }

  importCsv(rows: Record<string, string>[]): void {
    let count = 0;
    for (const r of rows) {
      const name = (r['Name'] || r['name'] || '').trim();
      const hsnCode = (r['HsnCode'] || r['hsnCode'] || '').trim();
      if (!name || !hsnCode) continue;
      this.adminConfig.saveTaxRule({
        id: `tax-${Date.now()}-${count}`,
        name,
        category: (r['Category'] || r['category'] || 'General').trim(),
        hsnCode,
        ratePercent: Number(r['RatePercent'] || 18),
        inclusive: (r['Inclusive'] || 'true').toLowerCase() !== 'false',
        active: (r['Active'] || 'true').toLowerCase() !== 'false',
      });
      count++;
    }
    if (count > 0) {
      this.toast.success('Tax rules import started', `Importing ${count} rule(s).`);
    }
  }
}
