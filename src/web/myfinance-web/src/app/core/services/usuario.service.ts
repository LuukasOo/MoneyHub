import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, map, timer } from 'rxjs';
import { Usuario } from '../models';
import { USUARIO_MOCK } from './mock/dados-mock';
import { LATENCIA_MOCK } from './mock/repositorio-mock';

@Injectable({ providedIn: 'root' })
export class UsuarioService {
  private readonly usuario$ = new BehaviorSubject<Usuario>(structuredClone(USUARIO_MOCK));

  obterAtual(): Observable<Usuario> {
    return this.usuario$.asObservable();
  }

  atualizar(dados: Partial<Omit<Usuario, 'id'>>): Observable<Usuario> {
    return timer(LATENCIA_MOCK).pipe(
      map(() => {
        const atualizado: Usuario = { ...this.usuario$.value, ...dados };
        this.usuario$.next(atualizado);
        return atualizado;
      }),
    );
  }
}
