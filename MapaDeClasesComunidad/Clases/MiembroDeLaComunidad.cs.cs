using System;

namespace MapaDeClasesComunidad.Clases
{
    public class MiembroDeLaComunidad
    {
        public string Nombre { get; set; }

        public void MostrarRol()
        {
            Console.WriteLine("Soy un miembro de la comunidad.");
        }
    }
}
