using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Globalization;

namespace CalculadoraCompleta.Pages
{
    public class IMCModel : PageModel
    {
        [BindProperty]
        public string? PesoStr { get; set; }

        [BindProperty]
        public string? AlturaStr { get; set; }

        public double IMC { get; set; }
        public string? Clasificacion { get; set; }
        public string? ImagenRecomendacion { get; set; }
        public bool Calculado { get; set; } = false;
        public string? ErrorMensaje { get; set; }

        public void OnGet() { }

        public void OnPost()
        {
            double peso = ParseDouble(PesoStr);
            double altura = ParseDouble(AlturaStr);

            if (peso <= 0 || altura <= 0)
            {
                ErrorMensaje = "Ingrese valores válidos (peso > 0 y altura > 0). Use punto o coma.";
                Calculado = false;
                return;
            }

            IMC = peso / (altura * altura);
            CalcularClasificacion(IMC);
            Calculado = true;
        }

        private double ParseDouble(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return 0;
            valor = valor.Replace(',', '.');
            if (double.TryParse(valor, NumberStyles.Any, CultureInfo.InvariantCulture, out double resultado))
                return resultado;
            return 0;
        }

        private void CalcularClasificacion(double imc)
        {
            if (imc < 18)
            {
                Clasificacion = "Peso Bajo";
                ImagenRecomendacion = "/images/bajo_peso.jpg";
            }
            else if (imc < 25)
            {
                Clasificacion = "Peso Normal";
                ImagenRecomendacion = "/images/peso_normal.jpg";
            }
            else if (imc < 27)
            {
                Clasificacion = "Sobrepeso";
                ImagenRecomendacion = "/images/sobrepeso.jpg";
            }
            else if (imc < 30)
            {
                Clasificacion = "Obesidad Grado I";
                ImagenRecomendacion = "/images/obesidad1.jpg";
            }
            else if (imc < 40)
            {
                Clasificacion = "Obesidad Grado II";
                ImagenRecomendacion = "/images/obesidad2.jpg";
            }
            else
            {
                Clasificacion = "Obesidad Grado III";
                ImagenRecomendacion = "/images/obesidad3.jpg";
            }
        }
    }
}