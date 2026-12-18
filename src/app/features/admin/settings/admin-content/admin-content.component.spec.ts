import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminContentComponent } from './admin-content.component';

describe('AdminContentComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminContentComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminContentComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
