using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoMetaCapital.Clases
{
	public static class UsuarioSesion
	{
		public static int IdUsuario { get; set; } = 0;
		public static string NombreUsuario { get; set; } = "";
		public static string Rol { get; set; } = "";
		public static bool HaSesionIniciada { get; set; } = false;

		public static void CerrarSesion()
		{
			IdUsuario = 0;
			NombreUsuario = "";
			Rol = "";
			HaSesionIniciada = false;
		}
	}
}
