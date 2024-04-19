import { NgModule } from '@angular/core';

import { ClassRoutingModule } from './class-routing.module';
import { ClassComponent } from './class.component';
import { SharedModule } from '../shared/shared.module';
import { ClassGroupMapperComponent } from './class-group-mapper/class-group-mapper.component';


@NgModule({
  declarations: [
    ClassComponent,
    ClassGroupMapperComponent
  ],
  imports: [
    SharedModule,
    ClassRoutingModule
  ]
})
export class ClassModule { }
