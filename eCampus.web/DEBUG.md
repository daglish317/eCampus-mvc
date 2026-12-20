# DEBUG — Comment corriger les remarques sur l'interface admin

Ce document explique, étape par étape, comment appliquer les 4 corrections demandées sur l'interface admin (gestion des comptes utilisateurs).

## Fichiers concernés

- `Controllers/AdminUsersController.cs`
- `Views/AdminUsers/Index.cshtml`
- `Views/AdminUsers/ChooseRole.cshtml` (à créer)
- `Services/AccountService.cs`
- `wwwroot/css/site.css`

---

## Remarque 1 : « Rôle invalide » quand on clique sur « Créer un compte »

### Problème
Le bouton « Créer un compte » appelle `Create` sans paramètre de rôle, ce qui renvoie `BadRequest("Rôle invalide.")`.

### Solution : ajouter une page de sélection de rôle

**1. Contrôleur** — ajouter l'action `ChooseRole` et sécuriser `Create` :

```csharp
[HttpGet]
public IActionResult ChooseRole() => View();

[HttpGet]
public IActionResult Create(string? role)
{
    if (!AppRoles.All.Contains(role))
    {
        TempData["Error"] = "Veuillez sélectionner un rôle pour créer un compte.";
        return RedirectToAction(nameof(Index));
    }
    ViewData["Role"] = role;
    return View(new CreateUserVm());
}
```

**2. Créer `Views/AdminUsers/ChooseRole.cshtml`** avec 4 boutons (Enseignant, Responsable pédagogique, Étudiant, Admin) qui pointent vers `Create?role=@AppRoles.X`.

**3. Dans `Index.cshtml`**, remplacer `asp-action="Create"` par `asp-action="ChooseRole"` sur le bouton « Créer un compte ».

---

## Remarque 2 : Les 4 boutons doivent filtrer le tableau

### Problème
Les 4 boutons servent à créer, pas à filtrer.

### Solution : les transformer en liens de filtre

**1. Contrôleur** — modifier `Index` pour accepter `role` et `search` :

```csharp
using System.Linq;

[HttpGet]
public async Task<IActionResult> Index(string? role, string? search)
{
    var users = await _accounts.GetAllUsersAsync();

    if (!string.IsNullOrWhiteSpace(role) && AppRoles.All.Contains(role))
    {
        users = users.Where(u => u.Roles.Contains(role)).ToList();
        ViewData["CurrentRole"] = role;
    }
    else
    {
        ViewData["CurrentRole"] = null;
    }

    // suite : voir remarque 3

    return View(users);
}
```

**2. Vue `Index.cshtml`** — remplacer les 4 boutons de création par des liens vers `Index?role=X`. Ajouter un helper `RoleButtonCss` pour surligner le bouton actif :

```csharp
var currentRole = (string?)ViewData["CurrentRole"] ?? "";
string RoleButtonCss(string r) => currentRole == r ? "btn btn-primary btn-sm" : "btn btn-ghost btn-sm";
```

---

## Remarque 3 : Barre de recherche par nom ou email

### Solution : ajouter un champ de recherche dans le filtre

**1. Contrôleur** — compléter `Index` avec le filtrage texte :

```csharp
if (!string.IsNullOrWhiteSpace(search))
{
    var term = search.Trim().ToLowerInvariant();
    users = users.Where(u =>
        u.Nom.ToLowerInvariant().Contains(term) ||
        u.Prenom.ToLowerInvariant().Contains(term) ||
        u.Email.ToLowerInvariant().Contains(term) ||
        ($"{u.Prenom} {u.Nom}").ToLowerInvariant().Contains(term)
    ).ToList();
    ViewData["CurrentSearch"] = search;
}
else
{
    ViewData["CurrentSearch"] = null;
}
```

**2. Vue `Index.cshtml`** — ajouter dans le formulaire de filtre :

```html
<input type="search" name="search" class="input filter-input"
       placeholder="Nom, prénom ou email…" value="@currentSearch" />
```

**3. CSS `site.css`** — ajouter les styles `.filter-group`, `.filter-search`, `.filter-input`, `.filter-reset`.

---

## Remarque 4 : Supprimer le message SMTP après création

### Problème
S'affiche : `Compte créé, mais non envoyée: SMTP non configuré...`

### Solution : ne plus remonter l'erreur à l'utilisateur

Dans `Services/AccountService.cs`, remplacer :

```csharp
if (!notif.Sent)
    return new ServiceResult(true, null, $"Compte créé, mais notification non envoyée : {notif.Message}");
```

par :

```csharp
if (!notif.Sent)
{
    _logger.LogWarning("Compte créé mais notification non envoyée pour {UserIdMasked} (rôle {Role}): {Message}",
        MaskId(user.Id), role, notif.Message);
}
return new ServiceResult(true);
```

---

## Ordre suggéré

1. `Controllers/AdminUsersController.cs`
2. `Views/AdminUsers/ChooseRole.cshtml` (création)
3. `Views/AdminUsers/Index.cshtml`
4. `Services/AccountService.cs`
5. `wwwroot/css/site.css`

Tester après chaque étape avec `dotnet build eCampus.web/eCampus.web.csproj`.