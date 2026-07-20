import { Component } from '@angular/core';
import { LocalizationPipe } from "@shared/pipes/localization/localization.pipe";

@Component({
    selector: 'app-not-found',
    imports: [LocalizationPipe],
    templateUrl: './not-found.component.html',
    styleUrl: './not-found.component.scss'
})
export class NotFoundComponent {

}
