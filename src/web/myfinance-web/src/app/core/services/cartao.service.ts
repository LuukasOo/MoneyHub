import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Cartao } from '../models';
import { CARTOES_MOCK } from './mock/dados-mock';
import { RepositorioMock } from './mock/repositorio-mock';

@Injectable({ providedIn: 'root' })
export class CartaoService {
  private readonly repositorio = new RepositorioMock<Cartao>(CARTOES_MOCK, 'cartao');

  listar(): Observable<Cartao[]> {
    return this.repositorio.listar();
  }

  obter(id: string): Observable<Cartao | undefined> {
    return this.repositorio.obter(id);
  }

  existe(id: string): boolean {
    return this.repositorio.snapshot.some((c) => c.id === id);
  }

  /** Efeito colateral de despesas no cartão. No back-end real a fatura viria calculada. */
  ajustarFatura(id: string, delta: number): void {
    this.repositorio.alterarLocalmente(id, (c) => ({
      ...c,
      faturaAtual: Math.max(0, Math.round((c.faturaAtual + delta) * 100) / 100),
    }));
  }
}
