using System;
using System.Collections.Generic;
using System.Text;

namespace AirportBaggageManagement
{
    internal interface IKontrolEdilebilir
    {
        bool GuvenlikKontrolu();
        void AgirlikKontrolu();

    }
}
