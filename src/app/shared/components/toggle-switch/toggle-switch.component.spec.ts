import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ToggleSwitchComponent } from './toggle-switch.component';

describe('ToggleSwitchComponent', () => {
  let component: ToggleSwitchComponent;
  let fixture: ComponentFixture<ToggleSwitchComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ToggleSwitchComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ToggleSwitchComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should toggle checked state on click', () => {
    expect(component.isChecked()).toBe(false);
    const btn: HTMLButtonElement = fixture.nativeElement.querySelector('button[role="switch"]');
    btn.click();
    fixture.detectChanges();
    expect(component.isChecked()).toBe(true);
    expect(btn.getAttribute('aria-checked')).toBe('true');
  });
});
