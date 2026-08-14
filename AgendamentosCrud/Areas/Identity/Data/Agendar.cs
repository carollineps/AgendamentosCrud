using System.ComponentModel.DataAnnotations;

namespace AgendamentosCrud.Areas.Identity.Data
{
    public class Agendar
    {
        [Key]
        public int IdAgendar { get; set; }
        public string Servico { get; set; }
        public string Data { get; set; }
  
      
    }
}
