import { Component, input, output } from '@angular/core';
import { ButtonComponent } from '../button/button.component';
import { ModalComponent } from '../modal/modal.component';

/** Confirmação para ações destrutivas (ex.: excluir). */
@Component({
  selector: 'app-dialogo-confirmacao',
  imports: [ModalComponent, ButtonComponent],
  template: `
    <app-modal [aberto]="aberto()" [titulo]="titulo()" tamanho="sm" (fechar)="cancelar.emit()">
      <p class="text-sm text-conteudo-suave">{{ mensagem() }}</p>
      <ng-container modal-rodape>
        <button type="button" appBotao variante="secundario" (click)="cancelar.emit()">Cancelar</button>
        <button type="button" appBotao variante="perigo" icone="trash" [carregando]="carregando()" (click)="confirmar.emit()">
          {{ rotuloConfirmar() }}
        </button>
      </ng-container>
    </app-modal>
  `,
})
export class DialogoConfirmacaoComponent {
  readonly aberto = input.required<boolean>();
  readonly titulo = input('Tem certeza?');
  readonly mensagem = input('Esta ação não pode ser desfeita.');
  readonly rotuloConfirmar = input('Excluir');
  readonly carregando = input(false);
  readonly confirmar = output<void>();
  readonly cancelar = output<void>();
}
