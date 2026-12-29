using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressYourself.Infrastructure.Ip2c
{
    public enum Ip2cStatus : byte { Invalid = 0, Found = 1, Unknown = 2 }
    public readonly record struct Ip2cResult(Ip2cStatus Status, string? Code2, string? Code3, string? Name);

    public static class Ip2cResponseParser
    {
        public static Ip2cResult Parse(string body)
        {
            var p = body.Split(';');
            var status = p.Length > 0 && byte.TryParse(p[0], out var s) ? (Ip2cStatus)s : Ip2cStatus.Invalid;
            return status switch
            {
                Ip2cStatus.Found when p.Length >= 4 => new(status, p[1], p[2], p[3]),
                Ip2cStatus.Found => new(Ip2cStatus.Invalid, null, null, null),
                Ip2cStatus.Unknown => new(status, null, null, null),
                _ => new(Ip2cStatus.Invalid, null, null, null),
            };
            
        }
    }
}
