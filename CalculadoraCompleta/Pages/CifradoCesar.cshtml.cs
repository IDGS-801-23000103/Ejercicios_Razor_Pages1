using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;

namespace CalculadoraCompleta.Pages
{
    public class CifradoCesarModel : PageModel
    {
        [BindProperty]
        public string Mensaje { get; set; }

        [BindProperty]
        public int Desplazamiento { get; set; } = 3;

        [BindProperty]
        public string Accion { get; set; }

        public string Resultado { get; set; }
        public string MensajeOriginal { get; set; }

        public void OnGet() { }

        public void OnPost()
        {
            if (string.IsNullOrWhiteSpace(Mensaje) || Desplazamiento <= 0)
            {
                Resultado = "Error: Debe ingresar un mensaje y un desplazamiento positivo.";
                return;
            }

            MensajeOriginal = Mensaje;

            if (Accion == "cifrar")
                Resultado = Cifrar(Mensaje, Desplazamiento);
            else if (Accion == "descifrar")
                Resultado = Descifrar(Mensaje, Desplazamiento);
            else
                Resultado = "Acción no válida.";
        }

        private string Cifrar(string texto, int n)
        {
            StringBuilder sb = new StringBuilder();
            string textoUpper = texto.ToUpper();
            int desplazamiento = n % 26;

            foreach (char c in textoUpper)
            {
                if (c >= 'A' && c <= 'Z')
                {
                    char nuevo = (char)('A' + (c - 'A' + desplazamiento) % 26);
                    sb.Append(nuevo);
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private string Descifrar(string texto, int n)
        {
            int desplazamientoInverso = (26 - (n % 26)) % 26;
            return Cifrar(texto, desplazamientoInverso);
        }
    }
}