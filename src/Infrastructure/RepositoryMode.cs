namespace WMS.Infrastructure;

/// <summary>
/// Konfigurabilni izbor implementacije repozitorijuma (napredni zahtev: zamena
/// implementacije bez izmene poslovne logike, kroz DI/konfiguraciju, npr. appsettings.json: "RepositoryMode": "Sqlite" | "InMemory").
/// </summary>
public enum RepositoryMode { Sqlite, InMemory }
