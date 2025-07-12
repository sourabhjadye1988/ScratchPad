import { NgModule } from "@angular/core";
import { FormsModule, ReactiveFormsModule } from "@angular/forms";

const commonModules = [
  FormsModule,
  ReactiveFormsModule
];
@NgModule({
  declarations: [],
  imports: [...commonModules],
  exports: [...commonModules]
})
export class CommonModuleModule { }
