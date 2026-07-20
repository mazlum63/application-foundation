import { inject, Pipe, PipeTransform } from '@angular/core';
import { LocalizationService } from '@shared/state-management/localization/localization.service';

@Pipe({
  name: 'localization',
  standalone: true,
})
export class LocalizationPipe implements PipeTransform {
  private localizationService: LocalizationService =
    inject(LocalizationService);
  transform(value: string): string {
    var [resource, key] = this.GetResourceAndKey(value);

    var module = this.localizationService
      .localizationStrings()
      .find((l) => l.name == resource);

    if (module && module.texts[key]) return module.texts[key];

    return value;
  }

  private GetResourceAndKey(value: string): [string, string] {
    var valueParts = value.split('__');
    return [valueParts[0], valueParts[1]];
  }
}
