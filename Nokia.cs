using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace revisao._09.obj
{
    public class Nokia:Smartphone
    {
            public override void InstalarAplicativo(string nomeApp)
    {
        Console.WriteLine($"Instalando {nomeApp} pela PlayStore");
    }
    }
}