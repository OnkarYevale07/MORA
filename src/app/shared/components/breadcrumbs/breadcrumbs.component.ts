import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LucideAngularModule, ChevronRight } from 'lucide-angular';

export interface BreadcrumbItem {
  label: string;
  route?: string | string[];
}

@Component({
  selector: 'app-breadcrumbs',
  standalone: true,
  imports: [RouterLink, LucideAngularModule],
  templateUrl: './breadcrumbs.component.html',
})
export class BreadcrumbsComponent {
  readonly items = input.required<BreadcrumbItem[]>();
  readonly ChevronRight = ChevronRight;
}
