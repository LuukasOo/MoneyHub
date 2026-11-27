import { Injectable, signal } from '@angular/core';
import { TipoTransacao, Transacao } from '../models';

/** Controla o modal único de criação/edição de transação, acessível de qualquer página. */
@Injectable({ providedIn: 'root' })
export class TransacaoModalService {
  readonly aberto = signal(false);
  readonly emEdicao = signal<Transacao | null>(null);
  readonly tipoInicial = signal<TipoTransacao>('despesa');

  abrirNova(tipo: TipoTransacao = 'despesa'): void {
    this.emEdicao.set(null);
    this.tipoInicial.set(tipo);
    this.aberto.set(true);
  }

  abrirEdicao(transacao: Transacao): void {
    this.emEdicao.set(transacao);
    this.aberto.set(true);
  }

  fechar(): void {
    this.aberto.set(false);
    this.emEdicao.set(null);
  }
}
