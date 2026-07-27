using System.ComponentModel.DataAnnotations;

namespace ConsultaProdutos.Models
{

    public class Produtos
    {
        [Key]
        public int Id_produto { get => field; set => field = value; }

        public string Tbprd_nome { get; set; }

        public decimal Tbprd_precovenda { get; set; }
    }
}