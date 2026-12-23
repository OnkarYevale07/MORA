import { Component, HostListener, inject } from '@angular/core';
import { LucideAngularModule, X } from 'lucide-angular';
import { PolicyModalService } from '../../../core/services/policy-modal.service';

@Component({
  selector: 'app-policy-modal',
  standalone: true,
  imports: [LucideAngularModule],
  templateUrl: './policy-modal.component.html',
})
export class PolicyModalComponent {
  readonly policyModal = inject(PolicyModalService);
  readonly X = X;

  @HostListener('document:keydown.escape')
  onEscape(): void {
    if (this.policyModal.activePolicy()) {
      this.policyModal.close();
    }
  }
}
