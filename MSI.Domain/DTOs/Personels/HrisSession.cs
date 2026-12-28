using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MSI.Domain.DTOs.Personels
{
    public class HrisSession
    {
        public string Token { get; init; } = string.Empty;

        public CookieContainer CookieContainer { get; init; } = new();
    }
}
