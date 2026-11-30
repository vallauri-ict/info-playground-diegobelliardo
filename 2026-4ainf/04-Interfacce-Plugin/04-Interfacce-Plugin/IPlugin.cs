using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_Interfacce_Plugin
{
    internal interface IPlugin
    {
        string Nome { get; }
        string Versione { get; }
        string Descrizione { get; }
        void Esegui();

    }
}
