import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MaterialModuleModule } from '../../material-module/material-module-module';

@Component({
  selector: 'app-party-master',
  imports: [FormsModule,MaterialModuleModule],
  templateUrl: './party-master.html',
  styles: [`.example-container mat-form-field + mat-form-field {
                  margin-left: 8px;
          }`],
})
export class PartyMaster {
  protected readonly value = signal('');

  protected onInput(event: Event) {
    this.value.set((event.target as HTMLInputElement).value);
  }
}
