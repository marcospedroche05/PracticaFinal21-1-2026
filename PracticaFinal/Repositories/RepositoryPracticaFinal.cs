using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PracticaFinal.Helpers;
using PracticaFinal.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Metrics;
using System.Text;
using static System.ComponentModel.Design.ObjectSelectorEditor;

#region STORED PROCEDURES

//CREATE PROCEDURE SP_ALL_DEPARTAMENTOS_FINAL
//AS
//	SELECT * FROM DEPT
//GO


//CREATE PROCEDURE SP_ALL_EMPLEADOS_DEPT_FINAL
//(@nombreDept NVARCHAR(50), @idDept int OUT, @localidad NVARCHAR(50) OUT)
//AS
//	SELECT @idDept = DEPT_NO FROM DEPT WHERE DNOMBRE = @nombreDept;
//SELECT @localidad = LOC FROM DEPT WHERE DEPT_NO = @idDept;

//SELECT EMP_NO, APELLIDO, OFICIO, SALARIO FROM EMP WHERE DEPT_NO = @idDept;
//PRINT @idDept;
//PRINT @localidad;
//GO


//CREATE PROCEDURE SP_INSERT_DEPARTAMENTO_FINAL 
//(@idDept int, @nombreDept NVARCHAR(50), @localidad NVARCHAR(50))
//AS
//	INSERT INTO DEPT VALUES(@idDept, @nombreDept, @localidad);
//PRINT 'Departamento insertado'
//	SELECT * FROM DEPT WHERE DEPT_NO=@idDept;
//GO


//CREATE PROCEDURE SP_DATOS_EMPLEADO_DEPT
//(@idEmpleado int, @apellido NVARCHAR(50) OUT, @oficio NVARCHAR(50) OUT, @salario int OUT)
//AS
//	SELECT @apellido = APELLIDO FROM EMP WHERE EMP_NO = @idEmpleado;
//SELECT @oficio = OFICIO FROM EMP WHERE EMP_NO = @idEmpleado;
//SELECT @salario = SALARIO FROM EMP WHERE EMP_NO = @idEmpleado
//GO


//CREATE PROCEDURE SP_MODIFICAR_EMPLEADO
//(@idEmpleado int, @apellido NVARCHAR(50), @oficio NVARCHAR(50), @salario int)
//AS
//	UPDATE EMP SET APELLIDO = @apellido, OFICIO = @oficio, SALARIO = @salario 
//	WHERE EMP_NO = @idEmpleado;

//PRINT 'EMPLEADO MODIFICADO'
//GO

#endregion

namespace PracticaFinal.Repositories
{
    public class RepositoryPracticaFinal
    {
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public RepositoryPracticaFinal()
        {
            IConfigurationRoot configuration = HelperConfiguration.GetConfiguration();
            string connectionString = configuration.GetConnectionString("SqlLocalTajamar");
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public async Task<List<string>> GetDepartamentosAsync()
        {
            string sql = "SP_ALL_DEPARTAMENTOS_FINAL";
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            List<string> departamentos = new List<string>();
            this.reader = await this.com.ExecuteReaderAsync();
            while(await this.reader.ReadAsync())
            {
                string nombreDept = this.reader["DNOMBRE"].ToString();
                departamentos.Add(nombreDept);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return departamentos;
        }

        public async Task<DepartamentoModel> GetDatosDepartamentoAsync(string nombreDept)
        {
            string sql = "SP_ALL_EMPLEADOS_DEPT_FINAL";
            this.com.Parameters.AddWithValue("@nombreDept", nombreDept);

            SqlParameter pamIdDept = new SqlParameter();
            pamIdDept.ParameterName = "@idDept";
            pamIdDept.Direction = ParameterDirection.Output;
            pamIdDept.Value = 0;
            this.com.Parameters.Add(pamIdDept);

            SqlParameter pamLoc = new SqlParameter();
            pamLoc.ParameterName = "@localidad";
            pamLoc.Direction = ParameterDirection.Output;
            pamLoc.Value = "";
            pamLoc.SqlDbType = SqlDbType.NVarChar;
            pamLoc.Size = 50;
            this.com.Parameters.Add(pamLoc);

            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            List<EmpleadoModel> empleados = new List<EmpleadoModel>();
            this.reader = await this.com.ExecuteReaderAsync();
            while(await this.reader.ReadAsync())
            {
                int emp_no = int.Parse(this.reader["EMP_NO"].ToString());
                string apellido = this.reader["APELLIDO"].ToString();
                string oficio = this.reader["OFICIO"].ToString();
                int salario = int.Parse(this.reader["SALARIO"].ToString());
                EmpleadoModel emp = new EmpleadoModel(emp_no, apellido, oficio, salario);
                empleados.Add(emp);
            }
            await this.reader.CloseAsync();
            DepartamentoModel dept = new DepartamentoModel();
            dept.Numero = int.Parse(pamIdDept.Value.ToString());
            dept.NombreDept = nombreDept;
            dept.Localidad = pamLoc.Value.ToString();
            dept.Empleados = empleados;
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            
            return dept;
        }

        public async Task InsertDepartamentoAsync(int idDept, string nombreDept, string loc)
        {
            string sql = "SP_INSERT_DEPARTAMENTO_FINAL";
            this.com.Parameters.AddWithValue("@idDept", idDept);
            this.com.Parameters.AddWithValue("@nombreDept", nombreDept);
            this.com.Parameters.AddWithValue("@localidad", loc);

            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public async Task<EmpleadoModel> GetEmpleadoDeptAsync(int idEmpleado)
        {
            string sql = "SP_DATOS_EMPLEADO_DEPT";

            this.com.Parameters.AddWithValue("@idEmpleado", idEmpleado);

            SqlParameter pamApellido = new SqlParameter();
            pamApellido.ParameterName = "@apellido";
            pamApellido.Direction = ParameterDirection.Output;
            pamApellido.Value = "";
            pamApellido.SqlDbType = SqlDbType.NVarChar;
            pamApellido.Size = 50;
            this.com.Parameters.Add(pamApellido);


            SqlParameter pamOficio = new SqlParameter();
            pamOficio.ParameterName = "@oficio";
            pamOficio.Direction = ParameterDirection.Output;
            pamOficio.Value = "";
            pamOficio.SqlDbType = SqlDbType.NVarChar;
            pamOficio.Size = 50;
            this.com.Parameters.Add(pamOficio);

            SqlParameter pamSalario = new SqlParameter();
            pamSalario.ParameterName = "@salario";
            pamSalario.Direction = ParameterDirection.Output;
            pamSalario.Value = 0;
            this.com.Parameters.Add(pamSalario);

            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            string apellido = pamApellido.Value.ToString();
            string oficio = pamOficio.Value.ToString();
            int salario = int.Parse(pamSalario.Value.ToString());
            EmpleadoModel emp = new EmpleadoModel(idEmpleado, apellido, oficio, salario);
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();

            return emp;
        }

        public async Task UpdateEmpleadoAsync(int idEmpleado, string apellido, string oficio, int salario)
        {
            string sql = "SP_MODIFICAR_EMPLEADO";
            this.com.Parameters.AddWithValue("@idEmpleado", idEmpleado);
            this.com.Parameters.AddWithValue("@apellido", apellido);
            this.com.Parameters.AddWithValue("@oficio", oficio);
            this.com.Parameters.AddWithValue("@salario", salario);

            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
    }
}
