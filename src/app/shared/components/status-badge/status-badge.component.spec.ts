import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { StatusBadgeComponent } from './status-badge.component';

describe('StatusBadgeComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StatusBadgeComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(StatusBadgeComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
