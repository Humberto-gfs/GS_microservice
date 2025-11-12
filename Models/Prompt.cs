namespace PromptApi.Models
{


    public class Prompt
    {
        public int Id { get; set; }


        public string Nome { get; set; } = string.Empty;


        public string Versao { get; set; } = string.Empty;


        public string ModeloIa { get; set; } = string.Empty;


        public string Conteudo { get; set; } = string.Empty;


        public string Contexto { get; set; } = string.Empty;


        public string CriadoPor { get; set; } = string.Empty;


        public DateTime CriadoEm { get; set; }
    }
}
