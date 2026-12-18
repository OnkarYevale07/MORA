import { Component, input } from '@angular/core';

@Component({
  selector: 'app-loading-skeleton',
  standalone: true,
  templateUrl: './loading-skeleton.component.html',
})
export class LoadingSkeletonComponent {
  readonly variant = input<'cards' | 'table'>('cards');
  readonly items = [1, 2, 3, 4];
}
