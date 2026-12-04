using System.Security.Cryptography;

namespace NewsFlow.Services; 
public static class TokenGenerator
{
    public static string Generate()
    {
        return Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    }
}