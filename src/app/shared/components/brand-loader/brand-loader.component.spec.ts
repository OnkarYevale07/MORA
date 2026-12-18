import { TestBed } from '@angular/core/testing';
import { BrandLoaderComponent } from './brand-loader.component';

describe('BrandLoaderComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BrandLoaderComponent],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(BrandLoaderComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
