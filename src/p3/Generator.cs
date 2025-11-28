using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;

namespace P3;

public static class Generator
{
    public static string CharacterSet { get; private set; } = string.Empty;

    public static string Next(uint length = 24)
    {
        var sb = new StringBuilder((int)length);
        while(sb.ToString().Length < length - 1)
        {
            sb.Append(CharacterSet[RandomNumberGenerator.GetInt32(0, CharacterSet.Length)]);
        }
        return sb.ToString();
    }

    public static void BuildCharset(string charsetKey, uint length)
    {
        charsetKey ??= "ldub"; 
        var sb = new StringBuilder((int) length);
        foreach(var s in charsetKey)
        {
            switch(s)
            {
                case 'w':
                    sb.Append(Characters.Whitespace);
                    break;
                case 'd':
                    sb.Append(Characters.Digits);
                    break;
                case 'l':
                    sb.Append(Characters.Letters.Lowercase);
                    break;
                case 'u':
                    sb.Append(Characters.Letters.Uppercase);
                    break;
                case 'b':
                    sb.Append(Characters.Symbols.Basic);
                    break;
                case 'e':
                    sb.Append(Characters.Symbols.Extended);
                    break;
            }
        }
        CharacterSet = sb.ToString();
    } 
}