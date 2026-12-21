import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { ToastContainerComponent } from './toast-container.component';

describe('ToastContainerComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ToastContainerComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(ToastContainerComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
