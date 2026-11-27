import { Injectable, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { Cartao, Categoria, Conta } from '../models';
import { CartaoService } from './cartao.service';
import { CategoriaService } from './categoria.service';
import { ContaService } from './conta.service';

/**
 * Mapas de consulta rápida (id → entidade) compartilhados pelas telas,
 * derivados dos services como signals.
 */
@Injectable({ providedIn: 'root' })
export class ReferenciasService {
  readonly categorias = toSignal(inject(CategoriaService).listar(), { initialValue: [] as Categoria[] });
  readonly contas = toSignal(inject(ContaService).listar(), { initialValue: [] as Conta[] });
  readonly cartoes = toSignal(inject(CartaoService).listar(), { initialValue: [] as Cartao[] });

  readonly categoriaPorId = computed(() => new Map(this.categorias().map((c) => [c.id, c])));

  /** Nome de exibição de contas e cartões pelo id. */
  readonly nomeContaPorId = computed(
    () =>
      new Map<string, string>([
        ...this.contas().map((c) => [c.id, c.nome] as const),
        ...this.cartoes().map((c) => [c.id, `${c.nome} •••• ${c.ultimosDigitos}`] as const),
      ]),
  );
}
