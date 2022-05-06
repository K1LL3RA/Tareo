using Microsoft.AspNetCore.DataProtection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Infrastructure.Interfaces.Service;

namespace Tareo.Infrastructure.Service
{
    public class CipherService : ICipherService
    {
        private readonly IDataProtectionProvider dataProtectionProvider;
        private const string Key = "OcaGlobalTareos20210902.";
        public CipherService(IDataProtectionProvider dataProtectionProvider)
        {
            this.dataProtectionProvider = dataProtectionProvider;
        }
        public string Decrypt(string text)
        {
            var protector = dataProtectionProvider.CreateProtector(Key);
            return protector.Unprotect(text);
        }

        public string Encrypt(string text)
        {
            var protector = dataProtectionProvider.CreateProtector(Key);
            return protector.Protect(text);
        }
    }
}
