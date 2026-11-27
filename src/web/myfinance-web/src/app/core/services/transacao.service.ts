import { Injectable, inject } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { NovaTransacao, Transacao } from '../models';
import { valorComSinal } from '../utils/financeiro';
import { CartaoService } from './cartao.service';
import { ContaService } from './conta.service';
import { TRANSACOES_MOCK } from './mock/dados-mock';
import { RepositorioMock } from './mock/repositorio-mock';

@Injectable({ providedIn: 'root' })
export class TransacaoService {
  private readonly contas = inject(ContaService);
  private readonly cartoes = inject(CartaoService);
  private readonly repositorio = new RepositorioMock<Transacao>(TRANSACOES_MOCK, 'tx');

  /** Lista ordenada da mais recente para a mais antiga. */
  listar(): Observable<Transacao[]> {
    return this.repositorio.listar();
  }

  obter(id: string): Observable<Transacao | undefined> {
    return this.repositorio.obter(id);
  }

  criar(dados: NovaTransacao): Observable<Transacao> {
    return this.repositorio.criar(dados).pipe(tap((t) => this.aplicarEfeito(t, 1)));
  }

  atualizar(id: string, dados: NovaTransacao): Observable<Transacao> {
    const anterior = this.repositorio.snapshot.find((t) => t.id === id);
    return this.repositorio.atualizar(id, dados).pipe(
      tap((atualizada) => {
        if (anterior) this.aplicarEfeito(anterior, -1);
        this.aplicarEfeito(atualizada, 1);
      }),
    );
  }

  excluir(id: string): Observable<Transacao> {
    return this.repositorio.excluir(id).pipe(tap((removida) => this.aplicarEfeito(removida, -1)));
  }

  /**
   * Reflete a transação no saldo da conta ou na fatura do cartão.
   * `direcao` = 1 aplica, -1 desfaz.
   */
  private aplicarEfeito(t: Transacao, direcao: 1 | -1): void {
    if (t.status !== 'efetivada') return;
    if (this.contas.existe(t.contaId)) {
      this.contas.ajustarSaldo(t.contaId, valorComSinal(t) * direcao);
    } else if (this.cartoes.existe(t.contaId)) {
      this.cartoes.ajustarFatura(t.contaId, -valorComSinal(t) * direcao);
    }
  }
}
