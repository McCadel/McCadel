/*
DataManager per gestire il salvataggio specifico delle classi McCadel
Utilizza JsonService per le operazioni di I/O

UTILIZZO:
var dataManager = new DataManager(); -> Costruttore
await dataManager.SalvaRistorantiAsync(listaRistoranti); -> Scrvi su file
var ristoranti = await dataManager.CaricaRistorantiAsync(); -> Leggi da file
*/

using ClassLibraryMcCadel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;


namespace JsonManager
{
    public class DataManager
    {
        private readonly JsonService _jsonService;

        // Vari json
        private const string RISTORANTI_FILE = "ristorante.json";
        private const string CLIENTI_FILE = "clienti.json";
        private const string ORDINI_FILE = "ordini.json";
        private const string DIPENDENTI_FILE = "dipendenti.json";
        private const string PRODOTTI_FILE = "prodotti.json";
        private const string INGREDIENTI_FILE = "ingredienti.json";

        public DataManager()
        {
            string basePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
            _jsonService = new JsonService(basePath);
        }

        #region Ristoranti
        public async Task SalvaRistorantiAsync(List<Ristorante> ristoranti)
        {
            try
            {
                await _jsonService.SaveDataAsync(ristoranti, RISTORANTI_FILE);
            }
            catch (Exception ex)
            {
                throw new Exception($"Errore nel salvataggio dei ristoranti: {ex.Message}");
            }
        }

        public async Task<List<Ristorante>> CaricaRistorantiAsync()
        {
            try
            {
                return await _jsonService.LoadDataAsync<Ristorante>(RISTORANTI_FILE);
            }
            catch (Exception ex)
            {
                throw new Exception($"Errore nel caricamento dei ristoranti: {ex.Message}");
            }
        }

        public async Task SalvaRistoranteAsync(Ristorante ristorante)
        {
            try
            {
                var ristoranti = await CaricaRistorantiAsync();
                var esistente = ristoranti.FirstOrDefault(r => r.Codice == ristorante.Codice);

                if (esistente != null)
                {
                    esistente.Nome = ristorante.Nome;
                    esistente.Indirizzo = ristorante.Indirizzo;

                    // Aggiorna clienti come prima
                    foreach (var cliente in ristorante.Clienti)
                    {
                        var clienteEsistente = esistente.Clienti.FirstOrDefault(c => c.Codice == cliente.Codice);

                        if (clienteEsistente == null)
                        {
                            esistente.Clienti.Add(cliente);
                        }
                        else
                        {
                            clienteEsistente.Nome = cliente.Nome;
                            clienteEsistente.Cognome = cliente.Cognome;

                            foreach (var ordine in cliente.Ordini)
                            {
                                if (!clienteEsistente.Ordini.Any(o => o.Id == ordine.Id))
                                {
                                    clienteEsistente.Ordini.Add(ordine);
                                }
                            }
                        }
                    }
                }
                else
                {
                    ristoranti.Add(ristorante); // Nuovo ristorante
                }

                await SalvaRistorantiAsync(ristoranti);
            }
            catch (Exception ex)
            {
                throw new Exception($"Errore nel salvataggio del ristorante: {ex.Message}");
            }
        }



        public async Task EliminaRistoranteAsync(Ristorante ristorante)
        {
            try
            {
                var ristoranti = await CaricaRistorantiAsync();
                ristoranti.RemoveAll(r => r.Nome == ristorante.Nome && r.Indirizzo == ristorante.Indirizzo);
                await SalvaRistorantiAsync(ristoranti);
            }
            catch (Exception ex)
            {
                throw new Exception($"Errore nell'eliminazione del ristorante: {ex.Message}");
            }
        }

        public async Task<int> GetNextCodiceRistoranteAsync()
        {
            var ristoranti = await CaricaRistorantiAsync();
            if (ristoranti.Count == 0) return 1;
            return ristoranti.Max(r => r.Codice) + 1;
        }



        #endregion

        #region Clienti
        public async Task SalvaClientiAsync(List<Cliente> clienti)
        {
            try
            {
                await _jsonService.SaveDataAsync(clienti, CLIENTI_FILE);
            }
            catch (Exception ex)
            {
                throw new Exception($"Errore nel salvataggio dei clienti: {ex.Message}");
            }
        }

        public async Task<List<Cliente>> CaricaClientiAsync()
        {
            try
            {
                return await _jsonService.LoadDataAsync<Cliente>(CLIENTI_FILE);
            }
            catch (Exception ex)
            {
                throw new Exception($"Errore nel caricamento dei clienti: {ex.Message}");
            }
        }

        public async Task SalvaClienteAsync(Cliente cliente)
        {
            var clienti = await CaricaClientiAsync();
            var esistente = clienti.FirstOrDefault(c => c.Codice == cliente.Codice);

            if (esistente != null)
            {
                esistente.Nome = cliente.Nome;
                esistente.Cognome = cliente.Cognome;

                // Unisci gli ordini senza duplicati
                foreach (var ordine in cliente.Ordini)
                {
                    if (!esistente.Ordini.Any(o => o.Id == ordine.Id))
                    {
                        esistente.Ordini.Add(ordine);
                    }
                }
            }
            else
            {
                if (cliente.Codice == 0)
                {
                    int nuovoCodice = clienti.Any() ? clienti.Max(c => c.Codice) + 1 : 1;
                    cliente.Codice = nuovoCodice;
                }

                clienti.Add(cliente);
            }

            await SalvaClientiAsync(clienti);

            // Aggiorna anche il cliente all’interno del ristorante
            await AggiornaClienteNelRistoranteAsync(cliente);
        }

        private async Task AggiornaClienteNelRistoranteAsync(Cliente cliente)
        {
            var ristoranti = await CaricaRistorantiAsync();

            foreach (var ristorante in ristoranti)
            {
                var clienteEsistente = ristorante.Clienti.FirstOrDefault(c => c.Codice == cliente.Codice);

                if (clienteEsistente != null)
                {
                    clienteEsistente.Nome = cliente.Nome;
                    clienteEsistente.Cognome = cliente.Cognome;

                    // Unisci ordini evitando duplicati
                    foreach (var ordine in cliente.Ordini)
                    {
                        if (!clienteEsistente.Ordini.Any(o => o.Id == ordine.Id))
                        {
                            clienteEsistente.Ordini.Add(ordine);
                        }
                    }
                }
            }

            await SalvaRistorantiAsync(ristoranti);
        }


        public async Task EliminaClienteAsync(Cliente cliente)
        {
            try
            {
                // 1. Rimuovi da clienti.json
                var clienti = await CaricaClientiAsync();
                clienti.RemoveAll(c => c.Codice == cliente.Codice);
                await SalvaClientiAsync(clienti);

                // 2. Rimuovi da ogni ristorante in ristorante.json
                var ristoranti = await CaricaRistorantiAsync();
                foreach (var ristorante in ristoranti)
                {
                    ristorante.Clienti.RemoveAll(c => c.Codice == cliente.Codice);
                }
                await SalvaRistorantiAsync(ristoranti);
            }
            catch (Exception ex)
            {
                throw new Exception($"Errore nell'eliminazione del cliente: {ex.Message}");
            }
        }

        #endregion

        //#region Ordini
        //public async Task SalvaOrdiniAsync(List<Ordine> ordini)
        //{
        //    try
        //    {
        //        await _jsonService.SaveDataAsync(ordini, ORDINI_FILE);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Errore nel salvataggio degli ordini: {ex.Message}");
        //    }
        //}

        //public async Task<List<Ordine>> CaricaOrdiniAsync()
        //{
        //    try
        //    {
        //        return await _jsonService.LoadDataAsync<Ordine>(ORDINI_FILE);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Errore nel caricamento degli ordini: {ex.Message}");
        //    }
        //}

        //public async Task SalvaOrdineAsync(Ordine ordine)
        //{
        //    try
        //    {
        //        var ordini = await CaricaOrdiniAsync();
        //        ordini.Add(ordine);
        //        await SalvaOrdiniAsync(ordini);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Errore nel salvataggio dell'ordine: {ex.Message}");
        //    }
        //}
        //#endregion

        //#region Prodotti
        //public async Task SalvaProdottiAsync(List<Prodotto> prodotti)
        //{
        //    try
        //    {
        //        await _jsonService.SaveDataAsync(prodotti, PRODOTTI_FILE);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Errore nel salvataggio dei prodotti: {ex.Message}");
        //    }
        //}

        //public async Task<List<Prodotto>> CaricaProdottiAsync()
        //{
        //    try
        //    {
        //        return await _jsonService.LoadDataAsync<Prodotto>(PRODOTTI_FILE);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Errore nel caricamento dei prodotti: {ex.Message}");
        //    }
        //}
        //#endregion

        //#region Ingredienti
        //public async Task SalvaIngredientiAsync(List<Ingrediente> ingredienti)
        //{
        //    try
        //    {
        //        await _jsonService.SaveDataAsync(ingredienti, INGREDIENTI_FILE);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Errore nel salvataggio degli ingredienti: {ex.Message}");
        //    }
        //}

        //public async Task<List<Ingrediente>> CaricaIngredientiAsync()
        //{
        //    try
        //    {
        //        return await _jsonService.LoadDataAsync<Ingrediente>(INGREDIENTI_FILE);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Errore nel caricamento degli ingredienti: {ex.Message}");
        //    }
        //}
        //#endregion

        #region Utility Methods
        public async Task<bool> EsisteDatoAsync(string fileName)
        {
            return _jsonService.FileExists(fileName);
        }

        public async Task EliminaTuttiDatiAsync()
        {
            try
            {
                await _jsonService.DeleteFileAsync(RISTORANTI_FILE);
                await _jsonService.DeleteFileAsync(CLIENTI_FILE);
                await _jsonService.DeleteFileAsync(ORDINI_FILE);
                await _jsonService.DeleteFileAsync(DIPENDENTI_FILE);
                await _jsonService.DeleteFileAsync(PRODOTTI_FILE);
                await _jsonService.DeleteFileAsync(INGREDIENTI_FILE);
            }
            catch (Exception ex)
            {
                throw new Exception($"Errore nell'eliminazione dei dati: {ex.Message}");
            }
        }

        // Metodo per inizializzare i dati se non esistono
        public async Task InizializzaDatiAsync()
        {
            try
            {
                if (!await EsisteDatoAsync(RISTORANTI_FILE))
                {
                    await SalvaRistorantiAsync(new List<Ristorante>());
                }
                
                if (!await EsisteDatoAsync(CLIENTI_FILE))
                {
                    await SalvaClientiAsync(new List<Cliente>());
                }
                
                //if (!await EsisteDatoAsync(ORDINI_FILE))
                //{
                //    await SalvaOrdiniAsync(new List<Ordine>());
                //}
                
                //if (!await EsisteDatoAsync(PRODOTTI_FILE))
                //{
                //    await SalvaProdottiAsync(new List<Prodotto>());
                //}
                
                //if (!await EsisteDatoAsync(INGREDIENTI_FILE))
                //{
                //    await SalvaIngredientiAsync(new List<Ingrediente>());
                //}
            }
            catch (Exception ex)
            {
                throw new Exception($"Errore nell'inizializzazione dei dati: {ex.Message}");
            }
        }
        #endregion
    }
}