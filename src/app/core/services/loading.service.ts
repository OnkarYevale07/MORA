import { Injectable, computed, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class LoadingService {
  private readonly _activeCount = signal(0);
  private readonly _visible = signal(false);
  private showTimer: ReturnType<typeof setTimeout> | null = null;

  readonly activeCount = this._activeCount.asReadonly();
  readonly isLoading = computed(() => this._visible());

  start(delayMs = 120): void {
    this._activeCount.update((c) => c + 1);
    if (this._visible() || this.showTimer) return;

    if (delayMs <= 0) {
      this._visible.set(true);
    } else {
      this.showTimer = setTimeout(() => {
        this.showTimer = null;
        if (this._activeCount() > 0) {
          this._visible.set(true);
        }
      }, delayMs);
    }
  }

  stop(): void {
    this._activeCount.update((c) => Math.max(0, c - 1));
    if (this._activeCount() === 0) {
      if (this.showTimer) {
        clearTimeout(this.showTimer);
        this.showTimer = null;
      }
      this._visible.set(false);
    }
  }
}
