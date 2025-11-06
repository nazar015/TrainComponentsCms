import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DefinitionGrid } from './definition.grid';

describe('DefinitionGrid', () => {
  let component: DefinitionGrid;
  let fixture: ComponentFixture<DefinitionGrid>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DefinitionGrid]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DefinitionGrid);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
