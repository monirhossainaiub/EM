import { NgModule } from '@angular/core';

import { StudentRoutingModule } from './student-routing.module';
import { StudentComponent } from './student.component';
import { SharedModule } from '../shared/shared.module';
import { NgbDatepickerModule } from '@ng-bootstrap/ng-bootstrap'; 


@NgModule({
  declarations: [
    StudentComponent
  ],
  imports: [
    StudentRoutingModule,
    SharedModule,
    NgbDatepickerModule
  ]
})
export class StudentModule { }
