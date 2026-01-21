using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaFinal.Models
{
    public class DepartamentoModel
    {
        public List<EmpleadoModel> Empleados { get; set; }
        public int Numero { get; set; }
        public string NombreDept { get; set; }
        public string Localidad { get; set; }

        public DepartamentoModel()
        {
            this.Empleados = new List<EmpleadoModel>();
        }
    }
}
