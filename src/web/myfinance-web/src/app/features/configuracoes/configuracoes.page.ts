import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { map } from 'rxjs';
import { Idioma, Moeda, Usuario } from '../../core/models';
import { ToastService } from '../../core/services/toast.service';
import { UsuarioService } from '../../core/services/usuario.service';
import { AvatarComponent } from '../../layout/avatar/avatar.component';
import { ButtonComponent } from '../../shared/components/button/button.component';
import { CardComponent } from '../../shared/components/card/card.component';
import { InputComponent } from '../../shared/components/input/input.component';
import { OpcaoSelect, SelectComponent } from '../../shared/components/select/select.component';
import { ToggleComponent } from '../../shared/components/toggle/toggle.component';

@Component({
  selector: 'app-configuracoes-page',
  imports: [ReactiveFormsModule, CardComponent, InputComponent, SelectComponent, ToggleComponent, ButtonComponent, AvatarComponent],
  template: `
    <form [formGroup]="form" (ngSubmit)="salvar()" class="mx-auto flex max-w-4xl flex-col gap-6 pb-20" novalidate>
      <app-card titulo="Perfil" subtitulo="Seus dados pessoais">
        <div class="flex flex-col gap-6 sm:flex-row">
          <div class="flex flex-col items-center gap-3 sm:w-40">
            <app-avatar [nome]="nome() || '?'" tamanho="lg" />
            <button type="button" appBotao variante="fantasma" tamanho="sm" (click)="alterarFoto()">Alterar foto</button>
          </div>
          <div formGroupName="perfil" class="grid flex-1 gap-4 sm:grid-cols-2">
            <app-input class="sm:col-span-2" formControlName="nome" rotulo="Nome completo" icone="user" autocomplete="name" />
            <app-input formControlName="email" rotulo="E-mail" tipo="email" icone="mail" autocomplete="email" />
            <app-input
              formControlName="telefone"
              rotulo="Telefone"
              tipo="tel"
              icone="phone"
              placeholder="(00) 00000-0000"
              autocomplete="tel"
            />
          </div>
        </div>
      </app-card>

      <app-card titulo="Preferências" subtitulo="Como os valores são exibidos">
        <div formGroupName="preferencias" class="grid gap-4 sm:grid-cols-2">
          <app-select formControlName="moeda" rotulo="Moeda" icone="coins" [opcoes]="moedas" />
          <app-select formControlName="idioma" rotulo="Idioma" icone="globe" [opcoes]="idiomas" />
        </div>
      </app-card>

      <app-card titulo="Notificações" subtitulo="Escolha o que você quer receber">
        <div formGroupName="notificacoes" class="flex flex-col divide-y divide-borda">
          <app-toggle class="pb-4" formControlName="contasAVencer" rotulo="Contas a vencer" dica="Aviso 3 dias antes do vencimento." />
          <app-toggle class="py-4" formControlName="limiteCategoria" rotulo="Limite de categoria" dica="Quando um orçamento passar de 85%." />
          <app-toggle class="py-4" formControlName="metasAtingidas" rotulo="Metas atingidas" dica="Ao concluir uma meta financeira." />
          <app-toggle class="pt-4" formControlName="resumoSemanal" rotulo="Resumo semanal" dica="E-mail com o balanço da semana, toda segunda-feira." />
        </div>
      </app-card>

      @if (alterado()) {
        <div
          class="surgir fixed inset-x-4 bottom-20 z-30 mx-auto flex max-w-4xl items-center justify-between gap-3 rounded-card border border-borda bg-superficie-alta px-5 py-3 shadow-elevada lg:bottom-6 lg:left-[calc(18rem+2rem)] lg:right-8"
          role="region"
          aria-label="Alterações não salvas"
        >
          <p class="text-sm text-conteudo-suave">Você tem alterações não salvas.</p>
          <div class="flex gap-2">
            <button type="button" appBotao variante="fantasma" tamanho="sm" (click)="descartar()">Descartar</button>
            <button type="submit" appBotao tamanho="sm" icone="save" [carregando]="salvando()">Salvar</button>
          </div>
        </div>
      }
    </form>
  `,
})
export class ConfiguracoesPage {
  private readonly service = inject(UsuarioService);
  private readonly toast = inject(ToastService);
  private readonly fb = inject(NonNullableFormBuilder);
  private usuarioAtual: Usuario | null = null;

  protected readonly salvando = signal(false);
  protected readonly moedas: OpcaoSelect[] = [
    { valor: 'BRL', rotulo: 'Real brasileiro (R$)' },
    { valor: 'USD', rotulo: 'Dólar americano (US$)' },
    { valor: 'EUR', rotulo: 'Euro (€)' },
  ];
  protected readonly idiomas: OpcaoSelect[] = [
    { valor: 'pt-BR', rotulo: 'Português (Brasil)' },
    { valor: 'en-US', rotulo: 'English (US)' },
    { valor: 'es-ES', rotulo: 'Español' },
  ];

  protected readonly form = this.fb.group({
    perfil: this.fb.group({
      nome: this.fb.control('', [Validators.required, Validators.minLength(3)]),
      email: this.fb.control('', [Validators.required, Validators.email]),
      telefone: this.fb.control('', Validators.pattern(/^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$/)),
    }),
    preferencias: this.fb.group({
      moeda: this.fb.control<Moeda>('BRL'),
      idioma: this.fb.control<Idioma>('pt-BR'),
    }),
    notificacoes: this.fb.group({
      contasAVencer: true,
      limiteCategoria: true,
      metasAtingidas: true,
      resumoSemanal: false,
    }),
  });

  protected readonly nome = toSignal(this.form.controls.perfil.controls.nome.valueChanges, { initialValue: '' });
  protected readonly alterado = toSignal(this.form.events.pipe(map(() => this.form.dirty)), { initialValue: false });

  constructor() {
    this.service
      .obterAtual()
      .pipe(takeUntilDestroyed(inject(DestroyRef)))
      .subscribe((usuario) => {
        this.usuarioAtual = usuario;
        this.preencher(usuario);
      });
  }

  protected salvar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.toast.erro('Revise os campos destacados.');
      return;
    }
    const { perfil, preferencias, notificacoes } = this.form.getRawValue();
    this.salvando.set(true);
    this.service.atualizar({ ...perfil, ...preferencias, notificacoes }).subscribe({
      next: () => {
        this.salvando.set(false);
        this.toast.sucesso('Configurações salvas.');
      },
      error: () => {
        this.salvando.set(false);
        this.toast.erro('Não foi possível salvar.');
      },
    });
  }

  protected descartar(): void {
    if (this.usuarioAtual) this.preencher(this.usuarioAtual);
  }

  protected alterarFoto(): void {
    this.toast.info('Upload de foto disponível em breve.');
  }

  private preencher(u: Usuario): void {
    this.form.reset({
      perfil: { nome: u.nome, email: u.email, telefone: u.telefone },
      preferencias: { moeda: u.moeda, idioma: u.idioma },
      notificacoes: { ...u.notificacoes },
    });
  }
}
