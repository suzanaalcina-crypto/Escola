using System;
using System.Collections.Generic;
using System.Text;

namespace Escola.Models
{
    public class Alunos
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }

        public override string ToString()
        {
            return $"{Id} - {Nome} ({Idade})";
        }
    }
}
