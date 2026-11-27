import { ValidationErrors } from '@angular/forms';
import { formatarMoedaBrl } from '../../core/utils/moeda';

type Formatador = (erro: unknown) => string;

const MENSAGENS: Record<string, Formatador> = {
  required: () => 'Campo obrigatório.',
  email: () => 'Informe um e-mail válido.',
  min: (e) => `O valor mínimo é ${formatarNumero((e as { min: number }).min)}.`,
  max: (e) => `O valor máximo é ${formatarNumero((e as { max: number }).max)}.`,
  minlength: (e) => `Use pelo menos ${(e as { requiredLength: number }).requiredLength} caracteres.`,
  maxlength: (e) => `Use no máximo ${(e as { requiredLength: number }).requiredLength} caracteres.`,
  pattern: () => 'Formato inválido.',
  dataPassada: () => 'Escolha uma data futura.',
  valorAcimaDoAlvo: () => 'O valor atual não pode ser maior que o alvo.',
};

function formatarNumero(valor: number): string {
  return valor >= 1 ? formatarMoedaBrl(valor) : String(valor).replace('.', ',');
}

/** Converte o primeiro erro de validação em uma mensagem em português. */
export function mensagemDeErro(erros: ValidationErrors | null): string | null {
  if (!erros) return null;
  const [chave, detalhe] = Object.entries(erros)[0] ?? [];
  if (!chave) return null;
  if (typeof detalhe === 'string') return detalhe;
  return MENSAGENS[chave]?.(detalhe) ?? 'Valor inválido.';
}
