import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  LucideAngularModule,
  ArrowRight,
  Award,
  Layers,
  RotateCcw,
  ShieldCheck,
  Sparkles,
  Truck,
} from 'lucide-angular';

@Component({
  selector: 'app-about',
  standalone: true,
  imports: [RouterLink, LucideAngularModule],
  templateUrl: './about.component.html',
})
export class AboutComponent {
  readonly ArrowRight = ArrowRight;
  readonly Award = Award;
  readonly Layers = Layers;
  readonly RotateCcw = RotateCcw;
  readonly ShieldCheck = ShieldCheck;
  readonly Sparkles = Sparkles;
  readonly Truck = Truck;
}
