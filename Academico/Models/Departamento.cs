using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Departamento
    {
        public int Id { get; set; }

        [DisplayName("Descricao")]
        public string nome { get; set; }
        public Instituicao? Institucao { get; set; }
        public long InstituicaoId { get; set; }

    }
}
