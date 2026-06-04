using System;

namespace ProyectoMetaCapital.Clases
{
	public static class UsuarioSesion
	{
		public static int IdUsuario { get; set; } = 0;
		public static int IdCliente { get; set; } = 0;   // FIX: necesario para filtros por cliente
		public static string NombreUsuario { get; set; } = "";
		public static string Rol { get; set; } = "";
		public static string Email { get; set; } = "";
		public static bool HaSesionIniciada { get; set; } = false;

		public static bool EsAdmin()
		{
			string r = Rol?.ToUpper() ?? "";
			return r == "ADMIN" || r == "ADMINISTRADOR";
		}

		public static void CerrarSesion()
		{
			IdUsuario = 0;
			IdCliente = 0;
			NombreUsuario = "";
			Rol = "";
			Email = "";
			HaSesionIniciada = false;
		}
	}
}
