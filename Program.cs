
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Collections.Generic;

class Program
{

    static void PrintBanner()
    {
        var banner =
@"     _____ _____  _____    _____  ______   _____ _   _ ______ ____  
      / ____|  __ \|  __ \  |  __ \|  ____| |_   _| \ | |  ____/ __ \ 
     | |  __| |__) | |  | | | |  | | |__      | | |  \| | |__ | |  | |
     | | |_ |  _  /| |  | | | |  | |  __|     | | | . ` |  __|| |  | |
     | |__| | | \ \| |__| | | |__| | |____   _| |_| |\  | |   | |__| |
      \_____|_|  \_\_____/  |_____/|______| |_____|_| \_|_|    \____/ 
                                                                       ";

        Console.WriteLine(banner);
    }

    static async Task Main()
    {
        PrintBanner();
        using var client = new HttpClient();
        try
        {
            var url = "https://jsonplaceholder.typicode.com/users";
            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            var users = JsonSerializer.Deserialize<List<user>>(content);
            string[] emails = "@gmail.com,@yahoo.com,@hotmail.com,@outlook.com,@live.com,@tutamail.com,@protonmail.com".Split(',');
            foreach (var user in users)
            {
                Random rnd = new Random();
                int final_email = rnd.Next(0, 7);
                long numero11Digitos = (long)(rnd.NextDouble() * 9_000_000_000_00L) + 1_000_000_000_00L;
                string s = numero11Digitos.ToString("D11");
                string cpf = $"{s.Substring(0, 3)}.{s.Substring(3, 3)}.{s.Substring(6, 3)}-{s.Substring(9, 2)}";

                string[] partes = user.email.Split("@");
                Console.WriteLine($"ID: {user.id}, Name: {user.name}, Username: {user.username}, Email Fake: {partes[0]}{emails[final_email]}, CPF Fake: {cpf}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ocorreu um erro: {ex.Message}");
        }
    }
}

