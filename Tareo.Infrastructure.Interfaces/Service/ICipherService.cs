using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Infrastructure.Interfaces.Service
{
    public interface ICipherService
    {
        string Encrypt(string text);
        string Decrypt(string text);
    }
}
