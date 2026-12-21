import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { PolicyPageComponent } from './policy-page.component';

describe('PolicyPageComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PolicyPageComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(PolicyPageComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
