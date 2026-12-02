using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_Interfacce_Plugin
{
    internal class GestorePlugin
    {
        private Dictionary<string, IPlugin> pluginCaricati;

        public GestorePlugin()
        {
            pluginCaricati = new Dictionary<string, IPlugin>();
        }

        public void CaricaPlugin(IPlugin plugin)
        {
            string chiave = plugin.Nome.ToLower();

            if (!pluginCaricati.ContainsKey(chiave))
            {
                pluginCaricati[chiave] = plugin;
                Console.WriteLine($"***   Plugin caricato: {plugin.Nome} v{plugin.Versione}   ***");
            }
            else
            {
                Console.WriteLine($"Plugin già caricato: {plugin.Nome}");
            }
        }

        public void EseguiPlugin(string nome)
        {
            string chiave = nome.ToLower();

            if (!pluginCaricati.ContainsKey(chiave))
            {
                IPlugin plugin = pluginCaricati[chiave];

                try
                {
                    plugin.Esegui();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nERRORE durante l'esecuzione del plugin: {ex.Message}");

                }
            }
            else Console.WriteLine($"Plugin non trovato: {nome}");
        }

        internal void ElencoPlugin()
        {

        }

        internal void RimuoviPlugin(string daRimuovere)
        {

        }
    }
}
