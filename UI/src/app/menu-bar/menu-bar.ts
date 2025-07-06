import { Component } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIcon, MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MaterialModuleModule } from '../material-module/material-module-module';

@Component({
  selector: 'app-menu-bar',
  imports: [MaterialModuleModule],
  templateUrl: './menu-bar.html',
  styleUrl: './menu-bar.scss'
})
export class MenuBar {
  protected title = 'Lease and License Management System';
}
