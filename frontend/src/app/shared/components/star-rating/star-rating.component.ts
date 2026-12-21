import { Component, input } from '@angular/core';

@Component({
  selector: 'app-star-rating',
  standalone: true,
  imports: [],
  templateUrl: './star-rating.component.html',
})
export class StarRatingComponent {
  readonly rating = input.required<number>();
  readonly reviewCount = input<number | undefined>(undefined);
  readonly showValue = input(false);
  readonly size = input<'sm' | 'md'>('sm');

  readonly stars = [1, 2, 3, 4, 5];

  starFillPercent(star: number): number {
    const diff = this.rating() - (star - 1);
    if (diff >= 1) return 100;
    if (diff <= 0) return 0;
    return Math.round(diff * 100);
  }
}
