using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace revisao._09.obj
{
        public abstract class Smartphone
    {
        public string modelo { get; set; }
        public string numero { get; set; }
        public string IMEI { get; set; }
        public int memoria { get; set; }

         public void Ligar()
    {
        Console.WriteLine("O smartphone está ligando para "+ numero);
    }

    public void ReceberLigacao()
    {
        Console.WriteLine("Recebendo uma ligação do " + numero );
    }

    public abstract void InstalarAplicativo(string nomeApp);
 }
    
}