import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminRolesComponent } from './admin-roles.component';

describe('AdminRolesComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminRolesComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminRolesComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
