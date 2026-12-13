using System;
using System.Security.Cryptography;
using System.Text;

namespace PocketCompany.Core
{
    public static class Integrity
    {
        private static readonly byte[] Left = { 0x5a, 0x13, 0xc7, 0x8e, 0x21, 0x9f, 0x44, 0xd0, 0x6b, 0x37, 0xe2, 0x18, 0xa9, 0x7c, 0x03, 0xbe };
        private static readonly byte[] Right = { 0x91, 0x2e, 0x6f, 0xd4, 0x58, 0x0b, 0xe7, 0x3a, 0xc2, 0x75, 0x1d, 0x89, 0x46, 0xf3, 0xb8, 0x62 };

        private static byte[] _key;

        public static string Sign(string text)
        {
            using var hmac = new HMACSHA256(Key());
            return Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(text)));
        }

        public static bool Verify(string text, string signature)
        {
            if (string.IsNullOrEmpty(signature))
            {
                return false;
            }

            var expected = Sign(text);

            if (expected.Length != signature.Length)
            {
                return false;
            }

            var difference = 0;

            for (var i = 0; i < expected.Length; i++)
            {
                difference |= expected[i] ^ signature[i];
            }

            return difference == 0;
        }

        private static byte[] Key()
        {
            if (_key != null)
            {
                return _key;
            }

            _key = new byte[Left.Length + Right.Length];

            for (var i = 0; i < Left.Length; i++)
            {
                _key[i] = (byte)(Left[i] ^ Right[Right.Length - 1 - i]);
                _key[Left.Length + i] = (byte)(Right[i] ^ Left[Left.Length - 1 - i] ^ (i * 31));
            }

            return _key;
        }
    }
}
