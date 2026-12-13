using System;
using System.Collections.Generic;
using System.Text;

namespace AirportBaggageManagement
{
    internal interface ITakipEdilebilir
    {
        void KonumGuncelle(string yeniKonum);
        void TakipBilgisiGoster();
    }
}
