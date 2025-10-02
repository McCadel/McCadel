using System.ComponentModel;

namespace ClassLibraryMcCadel
{
    public class Ristorante
    {
        public int Codice { get; set; }
        private string nome;
        private string indirizzo;
        private List<Dipendente> dipendenti;
        private List<Ordine> ordini;
        private List<Cliente> clienti;
        private Magazzino magazzino;

        public Ristorante()
        {
            magazzino = Magazzino.GetData();
        }

        public Ristorante(string nome, string indirizzo)
        {
            this.nome = nome;
            this.indirizzo = indirizzo;
            this.dipendenti = new List<Dipendente>();
            this.clienti = new List<Cliente>();

        }

        public string Nome { get => nome; set => nome = value; }
        public string Indirizzo { get => indirizzo; set => indirizzo = value; }
        public List<Dipendente> Dipendenti { get => dipendenti; set => dipendenti = value; }
        public List<Cliente> Clienti { get => clienti; set { clienti = value; } }
        public Magazzino Magazzino { get => magazzino; set => magazzino = value; }

        static public BindingList<Ristorante> GetData()
        {
            return new BindingList<Ristorante>()
                   {
                       new Ristorante("McCadel", "Via Roma")
                   };
        }

        public List<Ordine> OttieniOrdiniRistorante()
        {
            var ordini = new List<Ordine>();

            foreach (var cliente in Clienti)
            {
                ordini.AddRange(cliente.Ordini);
            }

            return ordini;
        }
    }
}