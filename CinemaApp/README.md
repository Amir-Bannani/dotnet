# CinemaApp — ASP.NET Core MVC & Entity Framework Core (SQLite)

Application développée dans le cadre des Travaux Pratiques **TP1** (ASP.NET Core MVC & Routage) et **TP2** (Entity Framework Core & CRUD).

## 🚀 Caractéristiques & Adaptations
- **Base de données relationnelle :** **SQLite** (`cinema.db` et `rental.db`) via `Microsoft.EntityFrameworkCore.Sqlite`.
  - Remplace SQL Server LocalDB et SSMS : aucun serveur lourd à installer, base fichier légère et portable.
- **Approche Code First :** Entités `Movie`, `Genre`, `Customer`, `Rental`.
- **Données initiales (Seed) :** Genres pré-alimentés (`Action`, `Drame`, `Comédie`) dans `OnModelCreating`.
- **CRUD complet :** Index, Details, Create, Edit, Delete avec validation du modèle (`ModelState.IsValid`).
- **Sécurité :** Protection contre les attaques CSRF (`[ValidateAntiForgeryToken]`), protection contre le sur-postage (`[Bind]`), encodage HTML Razor contre les failles XSS.
- **Routage :**
  - Routage conventionnel : `{controller=Movie}/{action=Index}/{id?}`
  - Routage par attributs avec contraintes de type : `Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}`
- **Fonctionnalités avancées :**
  - Tri dynamique des films par titre et par genre.
  - Pagination dynamique avec contrôle du nombre d'éléments par page (`pageSize`).
  - ViewModels (`MovieCustomerViewModel`) pour agréger plusieurs modèles sur une vue Razor.
  - Multi-contexte : `ApplicationDbContext` (catalogue) et `RentalDbContext` (locations).

## 🛠️ Commandes d'exécution

### 1. Prérequis .NET SDK
Pour installer le SDK .NET sur Windows (si ce n'est pas déjà fait) :
```powershell
winget install --id Microsoft.DotNet.SDK.8 -e
# ou pour .NET 10 :
winget install --id Microsoft.DotNet.SDK.10 -e
```

### 2. Restauration et Compilation
```powershell
cd d:\Bureau\dotNet\CinemaApp
dotnet restore
dotnet build
```

### 3. Exécution
```powershell
dotnet run
```
L'application crée automatiquement la base de données SQLite locale `cinema.db` et injecte les données de base (Seed Genres).
Accédez ensuite à l'application dans votre navigateur : `https://localhost:5001` ou `http://localhost:5000`.

### 4. Commandes EF Core Migrations (Optionnel)
Si vous souhaitez générer explicitement les fichiers de migration :
```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
```
