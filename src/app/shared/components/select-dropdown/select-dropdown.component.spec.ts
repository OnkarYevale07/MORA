import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { SelectDropdownComponent } from './select-dropdown.component';

describe('SelectDropdownComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SelectDropdownComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(SelectDropdownComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
