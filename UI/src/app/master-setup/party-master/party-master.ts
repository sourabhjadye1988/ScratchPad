import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, FormsModule } from '@angular/forms';
import { MaterialModuleModule } from '../../common-module/material-module-module';
import { FloatLabelType } from '@angular/material/form-field';
import { toSignal } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';
import { CommonModuleModule } from '../../common-module/common-modeles';
import { NameDetails, Party, PartyType } from '../../Models/Party';

@Component({
  selector: 'app-party-master',
  imports: [MaterialModuleModule,CommonModuleModule],
  templateUrl: './party-master.html',
  styleUrls: ['./party-master.scss'],
})
export class PartyMaster {
 
  party!: Party;

  //TODO : this formGroup should be generate on basis of Party iterface
  partyForm1 = new FormControl<Party>(this.party,null,null);

  partyForm = inject(FormBuilder).group({
    id: new FormControl<number>(0),
    name: inject(FormBuilder).group({
      firstName:new FormControl<string>(''),
      lastName: new FormControl<string>('')
    }),
    address: inject(FormBuilder).group({
      City: new FormControl<string>(''),
      Country: new FormControl<string>(''),
      PostalCode: new FormControl<string>(''),
      State: new FormControl<string>(''),
      Street: new FormControl<string>('')
    }),
    contact: inject(FormBuilder).group({
      AlternateMobileNumber: new FormControl<string>(''),
      Email: new FormControl<string>(''),
      PrimaryMobileNumber: new FormControl<string>('')
    }),
    dateOfBirth: new FormControl<Date | null>(null),
    type: new FormControl<PartyType | null>(PartyType.Owner)
  });

  //inline fuctions
  onSave(){
    alert( JSON.stringify(this.partyForm1.value) )
  }
  onReset(){

  }
}
