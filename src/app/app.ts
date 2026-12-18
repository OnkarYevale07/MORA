import { AfterViewInit, Component, ElementRef, OnInit, ViewChild, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  NavigationCancel,
  NavigationEnd,
  NavigationError,
  NavigationStart,
  Router,
  RouterOutlet,
} from '@angular/router';
import { LoadingService } from './core/services/loading.service';
import { BrandLoaderComponent } from './shared/components/brand-loader/brand-loader.component';
import { ToastContainerComponent } from './shared/components/toast-container/toast-container.component';

const INTRO_SEEN_KEY = 'mora_intro_seen';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, ToastContainerComponent, BrandLoaderComponent],
  templateUrl: './app.html',
})
export class App implements OnInit, AfterViewInit {
  readonly loadingService = inject(LoadingService);
  private readonly router = inject(Router);

  @ViewChild('introVideo') introVideoRef?: ElementRef<HTMLVideoElement>;

  readonly showLandingIntro = signal(!this.hasSeenIntro());
  readonly fadingOut = signal(false);

  constructor() {
    this.router.events.pipe(takeUntilDestroyed()).subscribe((ev) => {
      if (ev instanceof NavigationStart) {
        this.loadingService.start(150);
      } else if (
        ev instanceof NavigationEnd ||
        ev instanceof NavigationCancel ||
        ev instanceof NavigationError
      ) {
        this.loadingService.stop();
      }
    });
  }

  ngOnInit(): void {
    if (this.showLandingIntro()) {
      setTimeout(() => this.dismissIntro(), 8000);
    }
  }

  ngAfterViewInit(): void {
    const video = this.introVideoRef?.nativeElement;
    if (video && this.showLandingIntro()) {
      video.muted = true;
      video.play().catch(() => {
        this.dismissIntro();
      });
    }
  }

  dismissIntro(): void {
    if (this.fadingOut() || !this.showLandingIntro()) return;
    try {
      sessionStorage.setItem(INTRO_SEEN_KEY, '1');
    } catch {
      // Ignore storage errors
    }
    this.fadingOut.set(true);
    setTimeout(() => this.showLandingIntro.set(false), 500);
  }

  private hasSeenIntro(): boolean {
    try {
      return sessionStorage.getItem(INTRO_SEEN_KEY) === '1';
    } catch {
      return false;
    }
  }
}
