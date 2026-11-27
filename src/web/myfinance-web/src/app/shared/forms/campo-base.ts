import { AfterContentInit, DestroyRef, Directive, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ControlValueAccessor, NgControl, Validators } from '@angular/forms';
import { mensagemDeErro } from './mensagens-erro';

let sequencia = 0;

/**
 * Base para campos de formulário reutilizáveis integrados a Reactive Forms.
 * Exibe rótulo, dica e a mensagem de erro do controle quando ele foi tocado.
 */
@Directive()
export abstract class CampoBase<T> implements ControlValueAccessor, AfterContentInit {
  readonly rotulo = input<string>();
  readonly dica = input<string>();
  readonly campoId = input<string>(`campo-${++sequencia}`);

  protected readonly valor = signal<T | null>(null);
  protected readonly desabilitado = signal(false);
  protected readonly erro = signal<string | null>(null);
  protected readonly obrigatorio = signal(false);

  protected readonly ngControl = inject(NgControl, { self: true, optional: true });
  private readonly destroyRef = inject(DestroyRef);

  private aoAlterar: (valor: T | null) => void = () => undefined;
  private aoTocar: () => void = () => undefined;

  constructor() {
    if (this.ngControl) this.ngControl.valueAccessor = this;
  }

  ngAfterContentInit(): void {
    const controle = this.ngControl?.control;
    if (!controle) return;
    this.obrigatorio.set(controle.hasValidator(Validators.required));
    this.atualizarErro();
    controle.events.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => this.atualizarErro());
  }

  /** ids para aria-describedby */
  protected descricaoId(): string | null {
    if (this.erro()) return `${this.campoId()}-erro`;
    if (this.dica()) return `${this.campoId()}-dica`;
    return null;
  }

  protected emitir(valor: T | null): void {
    this.valor.set(valor);
    this.aoAlterar(valor);
  }

  protected tocar(): void {
    this.aoTocar();
  }

  writeValue(valor: T | null): void {
    this.valor.set(valor ?? null);
  }

  registerOnChange(fn: (valor: T | null) => void): void {
    this.aoAlterar = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.aoTocar = fn;
  }

  setDisabledState(desabilitado: boolean): void {
    this.desabilitado.set(desabilitado);
  }

  private atualizarErro(): void {
    const controle = this.ngControl?.control;
    if (!controle) return;
    this.erro.set(controle.invalid && controle.touched ? mensagemDeErro(controle.errors) : null);
  }
}

export const CLASSES_CONTROLE =
  'w-full rounded-controle border bg-superficie-alta text-sm text-conteudo ' +
  'placeholder:text-conteudo-suave/60 transition-[border-color,box-shadow] duration-150 ' +
  'hover:border-[#3a3a41] focus:outline-none focus:border-destaque focus:ring-2 focus:ring-destaque/25 ' +
  'disabled:cursor-not-allowed disabled:opacity-50';
