using Microsoft.EntityFrameworkCore;
using sprint4_c_.Data;
using sprint4_c_.Models;
using Npgsql;

namespace sprint4_c_.Migrations;

public static class DbInitializer
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        // Garante o schema do modelo
        await db.Database.EnsureCreatedAsync();

        try
        {
            if (!await db.Set<Instituicao>().AnyAsync())
            {
                var inst1 = new Instituicao { Nome = "Instituto Alpha", CNPJ = "00000000000100", Endereco = "Rua A, 100" };
                var inst2 = new Instituicao { Nome = "Escola Beta", CNPJ = "00000000000200", Endereco = "Av. B, 200" };
                db.Set<Instituicao>().AddRange(inst1, inst2);
                await db.SaveChangesAsync();

                db.Set<Cliente>().AddRange(
                    new Cliente { Nome = "Ana", Email = "ana@example.com", Telefone = "+55 11 9999-0000", InstituicaoId = inst1.Id },
                    new Cliente { Nome = "Bruno", Email = "bruno@example.com", Telefone = "+55 21 9888-1111", InstituicaoId = inst2.Id }
                );
                await db.SaveChangesAsync();
            }
        }
        catch (PostgresException ex) when (ex.SqlState == "42P01") // relation does not exist
        {
            // Cria as tabelas e tenta novamente
            await db.Database.EnsureCreatedAsync();

            if (!await db.Set<Instituicao>().AnyAsync())
            {
                var inst1 = new Instituicao { Nome = "Instituto Alpha", CNPJ = "00000000000100", Endereco = "Rua A, 100" };
                var inst2 = new Instituicao { Nome = "Escola Beta", CNPJ = "00000000000200", Endereco = "Av. B, 200" };
                db.Set<Instituicao>().AddRange(inst1, inst2);
                await db.SaveChangesAsync();

                db.Set<Cliente>().AddRange(
                    new Cliente { Nome = "Ana", Email = "ana@example.com", Telefone = "+55 11 9999-0000", InstituicaoId = inst1.Id },
                    new Cliente { Nome = "Bruno", Email = "bruno@example.com", Telefone = "+55 21 9888-1111", InstituicaoId = inst2.Id }
                );
                await db.SaveChangesAsync();
            }
        }
    }
}
