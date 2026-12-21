import { Component, input } from '@angular/core';

@Component({
  selector: 'app-brand-loader',
  standalone: true,
  imports: [],
  templateUrl: './brand-loader.component.html',
  styleUrl: './brand-loader.component.css',
})
export class BrandLoaderComponent {
  readonly label = input('Loading MORA...');
  readonly overlay = input(false);
  readonly size = input<'sm' | 'md' | 'lg'>('md');
}
