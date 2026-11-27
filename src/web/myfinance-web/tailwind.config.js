/**
 * Tailwind estende os tokens definidos como variáveis CSS em src/styles.css.
 * Assim a paleta tem uma única fonte de verdade e pode ser trocada em runtime.
 *
 * @type {import('tailwindcss').Config}
 */
module.exports = {
  content: ['./src/**/*.{html,ts}'],
  theme: {
    extend: {
      colors: {
        fundo: 'var(--fin-fundo)',
        superficie: {
          DEFAULT: 'var(--fin-superficie)',
          alta: 'var(--fin-superficie-alta)',
        },
        borda: 'var(--fin-borda)',
        destaque: {
          DEFAULT: 'var(--fin-destaque)',
          escuro: 'var(--fin-destaque-escuro)',
          suave: 'var(--fin-destaque-suave)',
        },
        conteudo: {
          DEFAULT: 'var(--fin-conteudo)',
          suave: 'var(--fin-conteudo-suave)',
        },
        receita: 'var(--fin-receita)',
        despesa: 'var(--fin-despesa)',
      },
      fontFamily: {
        sans: ['"Inter Variable"', 'Inter', 'system-ui', 'sans-serif'],
      },
      borderRadius: {
        card: 'var(--fin-raio-card)',
        controle: 'var(--fin-raio-controle)',
      },
      boxShadow: {
        suave: 'var(--fin-sombra)',
        elevada: 'var(--fin-sombra-elevada)',
      },
      transitionDuration: {
        rapida: '150ms',
        media: '200ms',
      },
    },
  },
};
