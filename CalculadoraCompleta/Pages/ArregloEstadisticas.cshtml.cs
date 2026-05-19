using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CalculadoraCompleta.Pages
{
    public class ArregloEstadisticasModel : PageModel
    {
        public int[] Numeros { get; set; }
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public List<int> Moda { get; set; }
        public double Mediana { get; set; }
        public bool Generado { get; set; }

        public void OnGet()
        {
            Generado = false;
        }

        public void OnPost()
        {
            Random rand = new Random();
            Numeros = new int[20];
            for (int i = 0; i < 20; i++)
                Numeros[i] = rand.Next(0, 101);

            Suma = Numeros.Sum();
            Promedio = Math.Round(Numeros.Average(), 2);
            CalcularModa();
            CalcularMediana();
            Generado = true;
        }

        private void CalcularModa()
        {
            var grupos = Numeros.GroupBy(n => n)
                                .Select(g => new { Numero = g.Key, Frecuencia = g.Count() });
            int maxFrecuencia = grupos.Max(g => g.Frecuencia);
            Moda = grupos.Where(g => g.Frecuencia == maxFrecuencia && maxFrecuencia > 1)
                         .Select(g => g.Numero).ToList();
            if (Moda.Count == 0) Moda = new List<int>();
        }

        private void CalcularMediana()
        {
            var ordenados = Numeros.OrderBy(n => n).ToArray();
            int mitad = ordenados.Length / 2;
            if (ordenados.Length % 2 == 0)
                Mediana = (ordenados[mitad - 1] + ordenados[mitad]) / 2.0;
            else
                Mediana = ordenados[mitad];
        }
    }
}