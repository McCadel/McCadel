using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryMcCadel
{
    public class Ordine
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        private int numeroTavolo;
        private List<Prodotto> prodotti;

        public Ordine()
        {
        }

        public Ordine(int numeroTavolo, List<Prodotto> prodotti)
        {
            this.numeroTavolo = numeroTavolo;
            this.prodotti = prodotti;
        }
        public int NumeroTavolo { get => numeroTavolo; set => numeroTavolo = value; }

        public List<Prodotto> Prodotti { get => prodotti; set => prodotti = value; }

        public double calcolaPrezzo()
        {
            double prezzo = 0;
            foreach (Prodotto p in prodotti)
            {
                prezzo += p.Prezzo;
            }
            return prezzo;
        }
    }
}