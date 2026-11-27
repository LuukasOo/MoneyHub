import { BehaviorSubject, Observable, map, timer } from 'rxjs';

/** Latência simulada das operações de escrita, em ms. */
export const LATENCIA_MOCK = 350;

export function gerarId(prefixo: string): string {
  const aleatorio =
    typeof crypto !== 'undefined' && 'randomUUID' in crypto
      ? crypto.randomUUID().slice(0, 8)
      : Math.random().toString(36).slice(2, 10);
  return `${prefixo}-${aleatorio}`;
}

/**
 * Repositório em memória com a mesma "forma" de uma API REST.
 * Para integrar com o back-end, basta trocar estas chamadas por HttpClient
 * mantendo as assinaturas que retornam Observable.
 */
export class RepositorioMock<T extends { id: string }> {
  private readonly estado: BehaviorSubject<T[]>;

  constructor(
    dadosIniciais: readonly T[],
    private readonly prefixoId: string,
  ) {
    this.estado = new BehaviorSubject<T[]>(structuredClone([...dadosIniciais]));
  }

  get snapshot(): readonly T[] {
    return this.estado.value;
  }

  listar(): Observable<T[]> {
    return this.estado.asObservable();
  }

  obter(id: string): Observable<T | undefined> {
    return this.estado.pipe(map((itens) => itens.find((i) => i.id === id)));
  }

  criar(dados: Omit<T, 'id'>): Observable<T> {
    return this.aposLatencia(() => {
      const novo = { ...dados, id: gerarId(this.prefixoId) } as T;
      this.estado.next([novo, ...this.estado.value]);
      return novo;
    });
  }

  atualizar(id: string, dados: Partial<Omit<T, 'id'>>): Observable<T> {
    return this.aposLatencia(() => {
      const atual = this.estado.value.find((i) => i.id === id);
      if (!atual) throw new Error('Registro não encontrado.');
      const atualizado = { ...atual, ...dados, id } as T;
      this.estado.next(this.estado.value.map((i) => (i.id === id ? atualizado : i)));
      return atualizado;
    });
  }

  excluir(id: string): Observable<T> {
    return this.aposLatencia(() => {
      const removido = this.estado.value.find((i) => i.id === id);
      if (!removido) throw new Error('Registro não encontrado.');
      this.estado.next(this.estado.value.filter((i) => i.id !== id));
      return removido;
    });
  }

  /**
   * Altera um registro imediatamente, sem latência. Usado para efeitos colaterais
   * que, com um back-end real, seriam calculados pelo servidor (ex.: saldo da conta).
   */
  alterarLocalmente(id: string, alteracao: (item: T) => T): void {
    this.estado.next(this.estado.value.map((i) => (i.id === id ? alteracao(i) : i)));
  }

  /** Simula o tempo de resposta do servidor antes de aplicar a mudança. */
  private aposLatencia<R>(operacao: () => R): Observable<R> {
    return timer(LATENCIA_MOCK).pipe(map(() => operacao()));
  }
}
