import { Component, computed, input } from '@angular/core';
import {
  LucideAngularModule,
  Laptop,
  Shirt,
  Home,
  Sparkles,
  Briefcase,
  Dumbbell,
  BookOpen,
  Watch,
  Tag,
} from 'lucide-angular';

@Component({
  selector: 'app-category-icon',
  standalone: true,
  imports: [LucideAngularModule],
  templateUrl: './category-icon.component.html',
})
export class CategoryIconComponent {
  readonly name = input.required<string>();
  readonly iconClass = input('h-4 w-4');

  readonly resolvedIcon = computed(() => {
    switch (this.name()) {
      case 'laptop':
        return Laptop;
      case 'shirt':
        return Shirt;
      case 'home':
        return Home;
      case 'sparkles':
        return Sparkles;
      case 'briefcase':
        return Briefcase;
      case 'dumbbell':
        return Dumbbell;
      case 'book-open':
        return BookOpen;
      case 'watch':
        return Watch;
      default:
        return Tag;
    }
  });
}
