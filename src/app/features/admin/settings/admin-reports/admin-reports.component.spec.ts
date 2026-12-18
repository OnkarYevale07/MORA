import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminReportsComponent } from './admin-reports.component';

describe('AdminReportsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminReportsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminReportsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
