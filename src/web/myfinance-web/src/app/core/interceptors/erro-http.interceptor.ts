import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { ToastService } from '../services/toast.service';

/** Exibe uma mensagem amigável para falhas de comunicação com a API. */
export const erroHttpInterceptor: HttpInterceptorFn = (req, next) => {
  const toast = inject(ToastService);
  return next(req).pipe(
    catchError((erro: unknown) => {
      if (erro instanceof HttpErrorResponse) {
        const mensagem =
          erro.status === 0
            ? 'Não foi possível conectar ao servidor.'
            : erro.status >= 500
              ? 'O servidor encontrou um problema. Tente novamente.'
              : 'Não foi possível concluir a operação.';
        toast.erro(mensagem);
      }
      return throwError(() => erro);
    }),
  );
};
