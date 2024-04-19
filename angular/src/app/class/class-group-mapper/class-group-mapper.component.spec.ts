import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClassGroupMapperComponent } from './class-group-mapper.component';

describe('ClassGroupMapperComponent', () => {
  let component: ClassGroupMapperComponent;
  let fixture: ComponentFixture<ClassGroupMapperComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ClassGroupMapperComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ClassGroupMapperComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
