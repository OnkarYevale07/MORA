import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminSettingsComponent } from './admin-settings.component';

describe('AdminSettingsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminSettingsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminSettingsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
