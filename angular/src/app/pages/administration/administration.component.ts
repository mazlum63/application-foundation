import { Component} from '@angular/core';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatTabsModule } from '@angular/material/tabs';

@Component({
    selector: 'app-administration',
    imports: [MatCheckboxModule, MatTabsModule],
    templateUrl: './administration.component.html',
    styleUrl: './administration.component.scss'
})
export class AdministrationComponent {}
