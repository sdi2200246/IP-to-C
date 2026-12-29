using ExpressYourself.Application.Abstractions;
using ExpressYourself.Application.Dtos;
using ExpressYourself.Domain.Entities;
using ExpressYourself.Domain.Values;
using System.Collections.Concurrent;

namespace ExpressYourself.Application.Services;

public class IpBatchRefresher : IIpBatchRefresher
{
    private readonly IIpSource _ipSource;
    private readonly ICountryListReader _countryListReader;
    private readonly ICountryBatchWriter _countryWriter;
    private readonly IIpBatchWriter _ipBatchWriter;
    private HashSet<string>? _knownCodes;

    public IpBatchRefresher(
        IIpSource ipSource,
        ICountryListReader countryListReader,
        ICountryBatchWriter countryWriter,
        IIpBatchWriter ipBatchWriter)
    {
        _ipSource = ipSource;
        _countryListReader = countryListReader;
        _countryWriter = countryWriter;
        _ipBatchWriter = ipBatchWriter;
    }

    public async Task<int> RefreshAsync(IReadOnlyList<Ip> batch, CancellationToken ct)
    {
        _knownCodes ??= await LoadKnownCodesAsync(ct);

        var sourceInfos = await FetchBatchFromSourceAsync(batch, ct);

        var newCountries = ExtractNewCountries(sourceInfos.Values, _knownCodes);

        if (newCountries.Count > 0)
        {
            UpdateKnownCodes(_knownCodes, newCountries);
            await _countryWriter.AddRangeAsync(newCountries, ct);
        }

        var changed = ResolveChangedIps(batch, sourceInfos);
        if (changed.Count > 0)
            await _ipBatchWriter.UpdateRangeAsync(changed, ct);

        return changed.Count;
    }

    private async Task<HashSet<string>> LoadKnownCodesAsync(CancellationToken ct)
    {
        var countries = await _countryListReader.GetAllAsync(ct);
        return countries
            .Select(c => c.TwoLetterCode.ToString())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    private async Task<Dictionary<string, IpInfoDto>> FetchBatchFromSourceAsync(IReadOnlyList<Ip> batch, CancellationToken ct)
    {
        var infos = new ConcurrentDictionary<string, IpInfoDto>();
        await Parallel.ForEachAsync(batch,
            new ParallelOptions { MaxDegreeOfParallelism = 8, CancellationToken = ct },
            async (ip, token) =>
            {
                var info = await _ipSource.LookupAsync(ip.Address, token);
                if (info.TwoLetterCode is not null)
                    infos[ip.Address] = info;
            });

        return infos.ToDictionary();
    }

    public static List<Country> ExtractNewCountries(IEnumerable<IpInfoDto> infos, HashSet<string> knownCodes)
    {
        var newCountries = new List<Country>();
        foreach (var info in infos)
            if (!knownCodes.Contains(info.TwoLetterCode!))
                newCountries.Add(Country.Create(
                    info.TwoLetterCode!, info.ThreeLetterCode!, info.CountryName!));

        return newCountries
            .GroupBy(c => c.TwoLetterCode.ToString())
            .Select(g => g.First())
            .ToList();
    }

    public static void UpdateKnownCodes(HashSet<string> knownCodes, List<Country> newCountries)
    {
        foreach (var c in newCountries)
            knownCodes.Add(c.TwoLetterCode.ToString());
    }

    public static List<Ip> ResolveChangedIps(IReadOnlyList<Ip> batch, Dictionary<string, IpInfoDto> sourceInfos)
    {
        var changed = new List<Ip>(batch.Count);
        foreach (var ip in batch)
        {
            if (!sourceInfos.TryGetValue(ip.Address, out var info)) continue;

            var current = ip.CountryTwoLetterCode?.ToString();
            if (string.Equals(info.TwoLetterCode, current, StringComparison.OrdinalIgnoreCase))
                continue;

            ip.Update(CountryTwoLetterCode.Create(info.TwoLetterCode!));
            changed.Add(ip);
        }
        return changed;
    }
}