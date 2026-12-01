using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;

string input = args[0];
string[] parts = input.Split('/');

if (parts.Length != 2 ||
    !IPAddress.TryParse(parts[0], out IPAddress? ipAddress) ||
    ipAddress.AddressFamily != AddressFamily.InterNetwork ||
    !int.TryParse(parts[1], out int prefix) ||
    prefix < 0 || prefix > 32)
{
    Console.WriteLine("Podaj poprawny adres IPv4 w formacie CIDR (np. 192.168.10.45/26)");
    return;
}

uint ip = BinaryPrimitives.ReadUInt32BigEndian(ipAddress.GetAddressBytes());
uint mask = prefix == 0 ? 0u : ~0u << (32 - prefix);
uint wildcard = ~mask;
uint network = ip & mask;
uint broadcast = network | wildcard;

ulong totalAddresses = 1UL << (32 - prefix);
ulong usableHosts;
string hostRange;

if (prefix == 32)
{
    usableHosts = 1;
    hostRange = ToIpString(network);
}
else if (prefix == 31)
{
    usableHosts = 2;
    hostRange = $"{ToIpString(network)} - {ToIpString(broadcast)} (RFC 3021)";
}
else
{
    usableHosts = totalAddresses - 2;
    hostRange = $"{ToIpString(network + 1)} - {ToIpString(broadcast - 1)}";
}

Console.WriteLine($"{"Wejście ",-24} {ipAddress}/{prefix}");
Console.WriteLine(new string('-', 55));
Console.WriteLine($"{"Adres sieci ",-24} {ToIpString(network)}");
Console.WriteLine($"{"Adres broadcast ",-24} {ToIpString(broadcast)}");
Console.WriteLine($"{"Maska podsieci ",-24} {ToIpString(mask)}");
Console.WriteLine($"{"Maska binarnie ",-24} {ToBinaryString(mask)}");
Console.WriteLine($"{"Wildcard mask ",-24} {ToIpString(wildcard)}");
Console.WriteLine($"{"Zakres hostów ",-24} {hostRange}");
Console.WriteLine($"{"Użyteczne hosty ",-24} {usableHosts:N0} (wszystkich {totalAddresses:N0})");

static string ToIpString(uint value)
{
    byte[] bytes = new byte[4];
    BinaryPrimitives.WriteUInt32BigEndian(bytes, value);
    return new IPAddress(bytes).ToString();
}

static string ToBinaryString(uint value)
{
    string bits = Convert.ToString(value, 2).PadLeft(32, '0');
    return $"{bits[..8]}.{bits[8..16]}.{bits[16..24]}.{bits[24..]}";
}