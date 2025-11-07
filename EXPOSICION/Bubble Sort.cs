using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXPOSICION
{
    internal class Bubble_Sort
    {
        public void AcomodarPorPrecision(List<Futbolista> futbolistas)
        {
            int n = futbolistas.Count; // Obtenemos el número de elementos en la lista
            for (int i = 0; i < n - 1; i++) // Bucle externo para cada pasada
            {
                for (int j = 0; j < n - i - 1; j++) // Bucle interno para comparar elementos adyacentes
                {
                    if (futbolistas[j].PrecisionTiros > futbolistas[j + 1].PrecisionTiros) 
                    {
                        Futbolista temp = futbolistas[j];
                        futbolistas[j] = futbolistas[j + 1];
                        futbolistas[j + 1] = temp;
                    }
                }
            }

            MessageBox.Show("Futbolistas ordenados por precisión de tiros utilizando Bubble Sort.");
        }
    }
}
