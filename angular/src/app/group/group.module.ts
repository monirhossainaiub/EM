import { NgModule } from '@angular/core';

import { GroupRoutingModule } from './group-routing.module';
import { GroupComponent } from './group.component';
import { SharedModule } from '../shared/shared.module';


@NgModule({
  declarations: [
    GroupComponent
  ],
  imports: [
    SharedModule,
    GroupRoutingModule
  ]
})
export class GroupModule { }
