import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Categoria, NovaCategoria } from '../models';
import { CATEGORIAS_MOCK } from './mock/dados-mock';
import { RepositorioMock } from './mock/repositorio-mock';

@Injectable({ providedIn: 'root' })
export class CategoriaService {
  private readonly repositorio = new RepositorioMock<Categoria>(CATEGORIAS_MOCK, 'cat');

  listar(): Observable<Categoria[]> {
    return this.repositorio.listar();
  }

  obter(id: string): Observable<Categoria | undefined> {
    return this.repositorio.obter(id);
  }

  criar(dados: NovaCategoria): Observable<Categoria> {
    return this.repositorio.criar(dados);
  }

  atualizar(id: string, dados: NovaCategoria): Observable<Categoria> {
    return this.repositorio.atualizar(id, dados);
  }
}
