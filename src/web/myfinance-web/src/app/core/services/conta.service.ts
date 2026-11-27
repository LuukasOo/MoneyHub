import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Conta } from '../models';
import { CONTAS_MOCK } from './mock/dados-mock';
import { RepositorioMock } from './mock/repositorio-mock';

@Injectable({ providedIn: 'root' })
export class ContaService {
  private readonly repositorio = new RepositorioMock<Conta>(CONTAS_MOCK, 'conta');

  listar(): Observable<Conta[]> {
    return this.repositorio.listar();
  }

  obter(id: string): Observable<Conta | undefined> {
    return this.repositorio.obter(id);
  }

  existe(id: string): boolean {
    return this.repositorio.snapshot.some((c) => c.id === id);
  }

  /** Efeito colateral de transações. No back-end real o saldo viria calculado. */
  ajustarSaldo(id: string, delta: number): void {
    this.repositorio.alterarLocalmente(id, (c) => ({ ...c, saldo: Math.round((c.saldo + delta) * 100) / 100 }));
  }
}
