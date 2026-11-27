import { Component, computed, input } from '@angular/core';
import { Categoria, Transacao } from '../../../core/models';
import { valorComSinal } from '../../../core/utils/financeiro';
import { DataBrPipe } from '../../pipes/data-br.pipe';
import { MoedaBrlPipe } from '../../pipes/moeda-brl.pipe';
import { IconeCategoriaComponent } from '../icone-categoria/icone-categoria.component';

/** Linha compacta de transação para listas (dashboard, resumos). */
@Component({
  selector: 'app-item-transacao',
  imports: [IconeCategoriaComponent, MoedaBrlPipe, DataBrPipe],
  host: { class: 'flex min-w-0 items-center gap-3 py-3' },
  template: `
    <app-icone-categoria [icone]="categoria()?.icone ?? 'receipt'" [cor]="categoria()?.cor ?? '#A1A1AA'" />
    <div class="min-w-0 flex-1">
      <p class="truncate text-sm font-medium text-conteudo">{{ transacao().descricao }}</p>
      <p class="truncate text-xs text-conteudo-suave">
        {{ categoria()?.nome ?? 'Sem categoria' }} · {{ transacao().data | dataBr }}
      </p>
    </div>
    <div class="max-w-[45%] shrink-0 text-right">
      <p class="tabular whitespace-nowrap text-sm font-semibold" [class]="transacao().tipo === 'receita' ? 'text-receita' : 'text-despesa'">
        {{ valor() | moedaBrl: 'sinal' }}
      </p>
      @if (nomeConta()) {
        <p class="truncate text-xs text-conteudo-suave">{{ nomeConta() }}</p>
      }
    </div>
  `,
})
export class ItemTransacaoComponent {
  readonly transacao = input.required<Transacao>();
  readonly categoria = input<Categoria>();
  readonly nomeConta = input<string>();

  protected readonly valor = computed(() => valorComSinal(this.transacao()));
}
