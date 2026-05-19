using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;

namespace CalculadoraCompleta.Pages
{
    public class ExpresionPotenciaModel : PageModel
    {
        [BindProperty] public double a { get; set; }
        [BindProperty] public double b { get; set; }
        [BindProperty] public double x { get; set; }
        [BindProperty] public double y { get; set; }
        [BindProperty] public int n { get; set; }

        public double Resultado { get; set; }
        public string Expresion { get; set; }
        public bool Calculado { get; set; }

        public void OnGet() { }

        public void OnPost()
        {
            double suma = a * x + b * y;
            Resultado = Math.Pow(suma, n);
            Expresion = $"({a}*{x} + {b}*{y})^{n} = {suma}^{n} = {Resultado}";
            Calculado = true;
        }
    }
}