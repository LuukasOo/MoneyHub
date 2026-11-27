namespace MoneyHub.IA.Domain.Ofertas
{
	/// <summary>Configuração do envio de ofertas (seção "Ofertas" do appsettings).</summary>
	public sealed class OfertasOptions
	{
		public const string Secao = "Ofertas";

		public EnvioOptions Envio { get; set; } = new();

		public MensagemOptions Mensagem { get; set; } = new();

		/// <summary>Dias que uma oferta enviada fica no banco antes do expurgo (contados pela data de envio).</summary>
		public int DiasRetencaoOfertasEnviadas { get; set; } = 7;
	}

	public sealed class MensagemOptions
	{
		/// <summary>Linha final da mensagem. Vazio = aviso padrão.</summary>
		public string Aviso { get; set; } = "⚠️ Promoção sujeita à alteração de preço e estoque do site";
	}

	public sealed class EnvioOptions
	{
		/// <summary>JID do grupo, ex.: 120363410919638948@g.us.</summary>
		public string GrupoId { get; set; } = string.Empty;
	}
}
