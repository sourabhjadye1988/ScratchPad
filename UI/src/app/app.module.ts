import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { MaterialModuleModule } from './common-module/material-module-module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CommonModuleModule } from './common-module/common-modeles';


@NgModule({
  declarations: [
  ],
  imports: [
    BrowserModule,
    BrowserAnimationsModule,
    MaterialModuleModule,
    CommonModuleModule
  ],
  exports: [
    MaterialModuleModule
  ],
  providers: []
})
export class AppModule { }