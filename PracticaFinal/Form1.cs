using PracticaFinal.Models;
using PracticaFinal.Repositories;
using System.Threading.Tasks;

namespace PracticaFinal
{
    public partial class Form1 : Form
    {
        RepositoryPracticaFinal repo;
        public Form1()
        {
            InitializeComponent();
            this.repo = new RepositoryPracticaFinal();
            this.LoadDepartamentos();
        }

        private async Task LoadDepartamentos()
        {
            List<string> departamentos = await this.repo.GetDepartamentosAsync();
            this.cmbDepartamentos.Items.Clear();
            foreach (string dept in departamentos)
            {
                this.cmbDepartamentos.Items.Add(dept);
            }
        }

        private async Task LoadEmpleadosDept(string nombreDept)
        {
            DepartamentoModel departamentoSelected = await this.repo.GetDatosDepartamentoAsync(nombreDept);
            this.txtId.Text = departamentoSelected.Numero.ToString();
            this.txtNombre.Text = departamentoSelected.NombreDept.ToString();
            this.txtLocalidad.Text = departamentoSelected.Localidad.ToString();
            this.lstEmpleados.Items.Clear();
            foreach (EmpleadoModel emp in departamentoSelected.Empleados)
            {
                string idEmp = emp.IdEmpleado.ToString();
                string apellido = emp.Apellido;
                string oficio = emp.Oficio;
                string salario = emp.Salario.ToString();
                this.lstEmpleados.Items.Add(idEmp + " - " + apellido + " - " + oficio + " - " + salario);
            }
        }


        private async void btnInsertarDept_Click(object sender, EventArgs e)
        {
            int idDept = int.Parse(this.txtId.Text.ToString());
            string nombreDept = this.txtNombre.Text;
            string loc = this.txtLocalidad.Text;
            await this.repo.InsertDepartamentoAsync(idDept, nombreDept, loc);
            await this.LoadDepartamentos();
        }

        private async void btnUpdateEmpleado_Click(object sender, EventArgs e)
        {
            string departamento = this.cmbDepartamentos.SelectedItem.ToString();
            string empleado = this.lstEmpleados.SelectedItem.ToString();
            int idEmpleado = int.Parse(empleado.Split("-")[0].Trim());
            string apellido = this.txtApellido.Text;
            string oficio = this.txtOficio.Text;
            int salario = int.Parse(this.txtSalario.Text);
            await this.repo.UpdateEmpleadoAsync(idEmpleado, apellido, oficio, salario);
            await this.LoadEmpleadosDept(departamento);
        }

        private async void cmbDepartamentos_SelectedIndexChanged(object sender, EventArgs e)
        {
            string departamento = this.cmbDepartamentos.SelectedItem.ToString();
            await this.LoadEmpleadosDept(departamento);
        }

        private async void lstEmpleados_SelectedIndexChanged(object sender, EventArgs e)
        {
            string empleado = this.lstEmpleados.SelectedItem.ToString();
            int idEmpleado = int.Parse(empleado.Split("-")[0].Trim());
            EmpleadoModel emp = await this.repo.GetEmpleadoDeptAsync(idEmpleado);
            this.txtApellido.Text = emp.Apellido;
            this.txtOficio.Text = emp.Oficio;
            this.txtSalario.Text = emp.Salario.ToString();
        }
    }
}
