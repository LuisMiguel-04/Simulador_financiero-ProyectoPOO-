using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace ProyectoMetaCapital.Clases
{
	// Clase estática: centraliza la cadena de conexión
	// Patrón: no instanciamos la clase, solo llamamos ObtenerConexion()
	public static class ConexionDB
	{
		// Cadena de conexión a LocalDB (la BD que creaste en VS)
		private const string _cadena = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\luism\Downloads\ProyectoMetaCapital_v5\ProyectoMetaCapital\MetaCapital.mdf";

		// Retorna una conexión lista para usar con 'using'
		public static SqlConnection ObtenerConexion() => new SqlConnection(_cadena);
	}
}
