using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaFinal.Models
{
    public class EmpleadoModel
    {
        public int IdEmpleado { get; set; }
        public string Apellido { get; set; }
        public string Oficio { get; set; }
        public int Salario { get; set; }

        public EmpleadoModel(int idemp, string ape, string of, int salario)
        {
            this.IdEmpleado = idemp;
            this.Apellido = ape;
            this.Oficio = of;
            this.Salario = salario;
        }
    }
}
