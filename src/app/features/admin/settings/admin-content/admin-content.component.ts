import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AdminConfigService } from '../../../../core/services/admin-config.service';
import { ToggleSwitchComponent } from '../../../../shared/components/toggle-switch/toggle-switch.component';

@Component({
  selector: 'app-admin-content',
  standalone: true,
  imports: [ReactiveFormsModule, ToggleSwitchComponent],
  templateUrl: './admin-content.component.html',
})
export class AdminContentComponent {
  private readonly adminConfig = inject(AdminConfigService);
  private readonly fb = inject(FormBuilder);

  readonly current = this.adminConfig.homepageContent();

  readonly form = this.fb.group({
    announcementEnabled: [this.current.announcementEnabled],
    announcementText: [this.current.announcementText, Validators.required],
    heroEyebrow: [this.current.heroEyebrow, Validators.required],
    heroTitle: [this.current.heroTitle, Validators.required],
    heroSubtitle: [this.current.heroSubtitle, Validators.required],
    heroCtaLabel: [this.current.heroCtaLabel, Validators.required],
    editorialTitle: [this.current.editorialTitle, Validators.required],
    editorialBody: [this.current.editorialBody, Validators.required],
  });

  save(): void {
    if (this.form.invalid) return;
    const v = this.form.value;
    this.adminConfig.updateHomepageContent({
      ...this.current,
      announcementEnabled: Boolean(v.announcementEnabled),
      announcementText: v.announcementText!,
      heroEyebrow: v.heroEyebrow!,
      heroTitle: v.heroTitle!,
      heroSubtitle: v.heroSubtitle!,
      heroCtaLabel: v.heroCtaLabel!,
      editorialTitle: v.editorialTitle!,
      editorialBody: v.editorialBody!,
    });
  }
}
