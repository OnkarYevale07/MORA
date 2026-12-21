import { Component, computed, input, output, signal } from '@angular/core';
import { LucideAngularModule, ChevronDown, Check } from 'lucide-angular';

export interface SelectOption {
  value: string;
  label: string;
  icon?: any;
}

@Component({
  selector: 'app-select-dropdown',
  standalone: true,
  imports: [LucideAngularModule],
  templateUrl: './select-dropdown.component.html',
})
export class SelectDropdownComponent {
  readonly options = input.required<SelectOption[]>();
  readonly value = input.required<string>();
  readonly placeholder = input('Select...');
  readonly prefixLabel = input<string | undefined>(undefined);
  readonly prefixIcon = input<any>(undefined);
  readonly ariaLabel = input('Select option');
  readonly buttonClass = input('py-2');

  readonly valueChange = output<string>();
  readonly open = signal(false);

  readonly selectedOption = computed(() =>
    this.options().find((o) => o.value === this.value())
  );

  readonly ChevronDown = ChevronDown;
  readonly Check = Check;

  select(val: string): void {
    this.valueChange.emit(val);
    this.open.set(false);
  }
}
