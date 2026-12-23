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
  Smartphone,
  Coffee,
  Utensils,
  Headphones,
  ShoppingBag,
  Camera,
  Tv,
  Gamepad2,
  Heart,
  Tag,
} from 'lucide-angular';

const EXACT_ICON_MAP: Record<string, any> = {
  laptop: Laptop,
  shirt: Shirt,
  home: Home,
  sparkles: Sparkles,
  briefcase: Briefcase,
  dumbbell: Dumbbell,
  'book-open': BookOpen,
  watch: Watch,
  smartphone: Smartphone,
  mobile: Smartphone,
  phone: Smartphone,
  coffee: Coffee,
  utensils: Utensils,
  kitchen: Utensils,
  headphones: Headphones,
  audio: Headphones,
  'shopping-bag': ShoppingBag,
  bag: ShoppingBag,
  camera: Camera,
  tv: Tv,
  gamepad: Gamepad2,
  heart: Heart,
};

const KEYWORD_ICON_RULES: [RegExp, any][] = [
  [/mobile|phone|smartphone/, Smartphone],
  [/kitchen|dining|cook|culinary|coffee|mug/, Utensils],
  [/beauty|cosmetic|skin|makeup|groom|wellness|care/, Sparkles],
  [/audio|headphone|speaker|sound|music|earbud/, Headphones],
  [/electronic|laptop|computer|tech|gadget/, Laptop],
  [/apparel|cloth|fashion|shirt|wear|tote|carry/, ShoppingBag],
  [/desk|workspace|office|work|stationery/, Briefcase],
  [/home|living|decor|furniture|bed|bath/, Home],
  [/fitness|gym|sport|workout|yoga/, Dumbbell],
  [/book|read|journal|novel/, BookOpen],
  [/watch|accessor|jewel/, Watch],
  [/camera|photo|video/, Camera],
  [/tv|television|display|monitor/, Tv],
  [/game|gaming|console/, Gamepad2],
];

@Component({
  selector: 'app-category-icon',
  standalone: true,
  imports: [LucideAngularModule],
  templateUrl: './category-icon.component.html',
})
export class CategoryIconComponent {
  readonly name = input.required<string>();
  readonly fallbackText = input<string>('');
  readonly iconClass = input('h-4 w-4');

  readonly resolvedIcon = computed(() => {
    const rawIcon = (this.name() ?? '').trim().toLowerCase();
    if (rawIcon && rawIcon !== 'tag' && rawIcon !== 'default' && EXACT_ICON_MAP[rawIcon]) {
      return EXACT_ICON_MAP[rawIcon];
    }

    const searchText = `${rawIcon} ${this.fallbackText()}`.toLowerCase();
    for (const [pattern, icon] of KEYWORD_ICON_RULES) {
      if (pattern.test(searchText)) {
        return icon;
      }
    }

    return EXACT_ICON_MAP[rawIcon] ?? Tag;
  });
}
