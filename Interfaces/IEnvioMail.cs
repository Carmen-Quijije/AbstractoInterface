using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractoInterface.Interfaces
{
    public interface IEnvioMail
    {
        public void enviarMail();
        public void enviarMailConCopia();
        public void enviarMailConCopiaOculta();
        public void enviarMailConAdjunto();
    }
}
