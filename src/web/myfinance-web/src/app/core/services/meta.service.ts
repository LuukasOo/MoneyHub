import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Meta, NovaMeta } from '../models';
import { METAS_MOCK } from './mock/dados-mock';
import { RepositorioMock } from './mock/repositorio-mock';

@Injectable({ providedIn: 'root' })
export class MetaService {
  private readonly repositorio = new RepositorioMock<Meta>(METAS_MOCK, 'meta');

  listar(): Observable<Meta[]> {
    return this.repositorio.listar();
  }

  criar(dados: NovaMeta): Observable<Meta> {
    return this.repositorio.criar(dados);
  }

  atualizar(id: string, dados: Partial<NovaMeta>): Observable<Meta> {
    return this.repositorio.atualizar(id, dados);
  }

  adicionarValor(id: string, valor: number): Observable<Meta> {
    const meta = this.repositorio.snapshot.find((m) => m.id === id);
    const valorAtual = Math.round(((meta?.valorAtual ?? 0) + valor) * 100) / 100;
    return this.repositorio.atualizar(id, { valorAtual });
  }

  excluir(id: string): Observable<Meta> {
    return this.repositorio.excluir(id);
  }
}
