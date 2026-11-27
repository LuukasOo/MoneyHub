import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import { deIso, hoje } from '../../core/utils/datas';

/** Exige data (ISO `yyyy-MM-dd`) posterior a hoje. */
export const dataFutura: ValidatorFn = (controle: AbstractControl<string>): ValidationErrors | null => {
  if (!controle.value) return null;
  return deIso(controle.value) > hoje() ? null : { dataPassada: true };
};
