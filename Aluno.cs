using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroAlunos
{
    public class Aluno
    {
        public Guid Matricula { get; set; }

        public string Nome { get; set; }

        public string CPF { get; set; }

        public DateTime DataNascimento { get; set; }

        public int Idade
        {
            get
            {
                int idade = DateTime.Now.Year - DataNascimento.Year;

                if (DateTime.Now.DayOfYear < DataNascimento.DayOfYear)
                    idade--;

                return idade;
            }
        }

        public Aluno()
        {
            Matricula = Guid.NewGuid();
        }
    }
}
