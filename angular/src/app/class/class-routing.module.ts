import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ClassComponent } from './class.component';
import { ClassGroupMapperComponent } from './class-group-mapper/class-group-mapper.component';

const routes: Routes = [
  { path: '', component: ClassComponent },
  { path: 'class-group-mapper', component: ClassGroupMapperComponent },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ClassRoutingModule { }
