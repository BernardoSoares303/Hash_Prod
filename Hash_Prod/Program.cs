using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Hash_Prod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite uma palavra: ");
            string input = Console.ReadLine();

            byte[] bytes = Encoding.UTF8.GetBytes(input);

            // MD5
            var md5 = MD5.Create();
            byte[] md5Hash = md5.ComputeHash(bytes);
            Console.WriteLine("MD5: " + BitConverter.ToString(md5Hash).Replace("-", "").ToLower());

            // SHA-1
            var sha1 = SHA1.Create();
            byte[] sha1Hash = sha1.ComputeHash(bytes);
            Console.WriteLine("SHA-1: " + BitConverter.ToString(sha1Hash).Replace("-", "").ToLower());

            // SHA-256
            var sha256 = SHA256.Create();
            byte[] sha256Hash = sha256.ComputeHash(bytes);
            Console.WriteLine("SHA-256: " + BitConverter.ToString(sha256Hash).Replace("-", "").ToLower());
        }
    }
}
