# DEBUG2 — Corrections interface responsable pédagogique

Ce document explique quels fichiers modifier et comment, pour les 4 remarques concernant l'interface responsable pédagogique. Aucune modification n'est appliquée ici ; c'est un guide d'implémentation.

---

## 1. Permettre la MODIFICATION d'année, semestre, niveau, classe, matière

### Problème
Actuellement, il n'existe que des actions `Create*` et des vues `Create*.cshtml`. Il n'y a aucun bouton "Modifier" dans les tableaux (Annees, Semestres, Niveaux, Classes, Matieres) ni d'action `Edit*` ni de vue `Edit*.cshtml`.

### Fichiers à modifier

#### 1.1 `Controllers/AcademieController.cs`

Ajouter, pour chaque entité, une action GET `Edit` (affiche le formulaire pré-rempli) et une action POST `Edit` (enregistre les modifications).

Exemple pour les années :
```csharp
[HttpGet]
public async Task<IActionResult> EditAnnee(int id)
{
    var annee = await _svc.GetAnneeByIdAsync(id);
    if (annee == null) return NotFound();
    return View(annee);
}

[HttpPost, ValidateAntiForgeryToken]
public async Task<IActionResult> EditAnnee(int id, AnneeAcademique m)
{
    if (id != m.Id) return NotFound();
    if (!ModelState.IsValid) return View(m);
    var r = await _svc.UpdateAnneeAsync(m);
    if (!r.Succeeded) { ModelState.AddModelError("", r.Error!); return View(m); }
    TempData["Success"] = "Année modifiée.";
    return RedirectToAction(nameof(Annees));
}
```

Répéter le même schéma pour :
- `EditSemestre(int id, Semestre m)` → vue `EditSemestre.cshtml`, service `UpdateSemestreAsync`
- `EditNiveau(int id, Niveau m)` → vue `EditNiveau.cshtml`, service `UpdateNiveauAsync`
- `EditClasse(int id, Classe m)` → vue `EditClasse.cshtml`, service `UpdateClasseAsync`

#### 1.2 Service `IAcademieService` / `AcademieService`

Ajouter les méthodes de lecture par ID et de mise à jour :
```csharp
Task<AnneeAcademique?> GetAnneeByIdAsync(int id);
Task<ServiceResult> UpdateAnneeAsync(AnneeAcademique m);
// idem pour Semestre, Niveau, Classe, Matiere
```

#### 1.3 Vues Index (tableaux)

Dans chaque vue Index (`Annees.cshtml`, `Semestres.cshtml`, `Niveaux.cshtml`, `Classes.cshtml`, `Matieres.cshtml`), ajouter une colonne "Actions" avec un bouton Modifier :
```html
<td class="cell-actions">
    <a class="btn-table btn-table-accent" asp-action="EditAnnee" asp-route-id="@a.Id">
        <i data-lucide="pencil" aria-hidden="true"></i> Modifier
    </a>
</td>
```

#### 1.4 Vues Edit (à créer)

Créer `Views/Academie/EditAnnee.cshtml`, `EditSemestre.cshtml`, `EditNiveau.cshtml`, `EditClasse.cshtml`, `EditMatiere.cshtml` — même structure que les `Create*.cshtml` mais avec `asp-action="EditAnnee"` (ou équivalent), `asp-route-id="@Model.Id"`, et les champs pré-remplis par `@Model`.

---

## 2. Problème de saisie des dates (partout où il y a des dates)

### Problème
L'utilisateur indique que la saisie des dates est difficile : "ça s'efface". Cela concerne `CreateAnnee.cshtml` (DateDebut, DateFin), `CreateSeance` dans `Seances.cshtml` (dateSeance, heureDebut, heureFin), et potentiellement d'autres formulaires avec `<input type="date">` ou `<input type="time">`.

### Fichiers à modifier

#### 2.1 `Views/Academie/CreateAnnee.cshtml`

Les champs date utilisent `asp-for="DateDebut"` et `asp-for="DateFin"` avec `type="date"`. Le modèle `AnneeAcademique` utilise probablement `DateOnly`. Le problème peut venir de la liaison (model binding) de `DateOnly` avec ASP.NET Core, qui n'est pas toujours bien supporté par défaut.

**Vérification** : confirmer que le type de `DateDebut`/`DateFin` dans le modèle `AnneeAcademique` est bien compatible avec le binding HTML5 `type="date"`.

Si c'est `DateOnly`, ajouter la valeur au format `yyyy-MM-dd` dans la vue :
```html
<input asp-for="DateDebut" type="date" class="input"
       value="@Model.DateDebut.ToString("yyyy-MM-dd")" />
```

#### 2.2 `Views/Academie/Seances.cshtml`

Les champs de création de séance utilisent :
```html
<input type="date" name="dateSeance" id="create-date" class="input" required />
<input type="time" name="heureDebut" id="create-heure-debut" class="input" required />
<input type="time" name="heureFin" id="create-heure-fin" class="input" required />
```

Le contrôleur reçoit `DateOnly dateSeance, TimeOnly heureDebut, TimeOnly heureFin`. Même problème potentiel de binding avec `DateOnly`/`TimeOnly`.

**Solution** : s'assurer que le formulaire envoie des valeurs au format `yyyy-MM-dd` pour les dates et `HH:mm` pour les heures, et que le contrôleur accepte ces types ou utilise des `string` avec parse manuel.

#### 2.3 JavaScript (dates qui s'effacent)

Dans `CreateAnnee.cshtml`, le script met `fin.min = debut.value` lors du changement. Si l'utilisateur modifie la date de début après avoir choisi une date de fin antérieure, la date de fin peut devenir invalide et être effacée par le navigateur.

**Correction suggérée** : ajouter une vérification qui réinitialise ou avertit si `fin.value < debut.value` après changement de `debut`.

---

## 3. Créer une séance et affecter un enseignant — rien ne se passe

### Problème
Lorsque le responsable crée une séance et choisit un enseignant dans le dropdown, la séance n'est pas créée et l'enseignant n'est pas affecté.

### Fichiers à modifier

#### 3.1 `Controllers/AcademieController.cs`

L'action existante :
```csharp
[HttpPost, ValidateAntiForgeryToken]
public async Task<IActionResult> CreateSeance(int programmeHebdoId, DateOnly dateSeance, TimeOnly heureDebut, TimeOnly heureFin, string salle, int enseignantId)
{
    var r = await _svc.CreateSeanceAsync(programmeHebdoId, dateSeance, heureDebut, heureFin, salle, enseignantId);
    TempData[r.Succeeded?"Success":"Error"] = r.Succeeded ? "Séance créée." : r.Error;
    return RedirectToAction(nameof(Seances), new { programmeHebdoId });
}
```

**Vérifications à faire** :
- Le service `CreateSeanceAsync` vérifie-t-il que l'enseignant est affecté au programme à la date de la séance ? (La vue affiche l'avertissement "Règle : l'enseignant doit être affecté au programme à la date de la séance.")
- Si cette règle bloque, `CreateSeanceAsync` retourne une erreur qui est affichée via TempData, mais l'utilisateur dit que "rien ne se passe" — peut-être que l'erreur n'est pas affichée ou que la redirection perd le message.
- Vérifier que `TempData["Error"]` est bien rendu dans le layout `_Layout.cshtml` (il y a un bloc `@if (TempData["Error"] is string error)` à la ligne 128).

#### 3.2 `Views/Academie/Seances.cshtml`

Le formulaire de création utilise des `name=` qui correspondent aux paramètres de l'action `CreateSeance` :
- `programmeHebdoId`, `dateSeance`, `heureDebut`, `heureFin`, `salle`, `enseignantId`

Vérifier que les `name` des `<select>` et `<input>` correspondent exactement aux noms des paramètres de l'action. Si un `name` diffère, le paramètre arrive à `null`/valeur par défaut et la création échoue silencieusement ou avec une erreur de validation.

#### 3.3 Service `IAcademieService` / `AcademieService`

Vérifier la méthode `CreateSeanceAsync` :
- Elle doit créer la séance ET lier l'enseignant (ou vérifier que l'affectation existe déjà via la table `Affectation`).
- Si l'enseignant n'est pas affecté au programme à cette date, la méthode doit retourner une erreur claire.

---

## 4. Classe sélectionnée → n'afficher que les étudiants de cette classe dans le dropdown

### Problème
Dans `Inscriptions.cshtml`, le dropdown "Étudiant" affiche TOUS les étudiants, quelle que soit la classe choisie. L'utilisateur veut que seuls les étudiants de la classe sélectionnée apparaissent.

### Fichiers à modifier

#### 4.1 `Views/Academie/Inscriptions.cshtml`

Actuellement (lignes 81-98 environ) :
```html
<select name="etudiantId" id="create-etudiant" class="select" required>
    <option value="">— Choisir un étudiant —</option>
    @foreach (var e in etudiants)
    {
        <option value="@e.Id">@e.User?.Nom @e.User?.Prenom (@e.Matricule)</option>
    }
</select>
```

**Solution** : ajouter du JavaScript qui filtre les options du dropdown étudiant en fonction de la classe sélectionnée.

**Approche A (tout charger + filtrer en JS)** :
1. Rendre chaque `<option>` avec un attribut `data-classe-id="@e.ClasseId"` (nécessite que l'objet `Etudiant` expose son `ClasseId` actuel, ou qu'on ajoute cette info dans le ViewBag).
2. À la sélection d'une classe, masquer/afficher les options dont `data-classe-id` correspond.

Exemple :
```html
<select name="classeId" id="create-classe" class="select" required onchange="filterEtudiants()">
    ...
</select>

<select name="etudiantId" id="create-etudiant" class="select" required>
    <option value="">— Choisir un étudiant —</option>
    @foreach (var e in etudiants)
    {
        <option value="@e.Id" data-classe-id="@e.ClasseId">@e.User?.Nom @e.User?.Prenom (@e.Matricule)</option>
    }
</select>

<script>
function filterEtudiants() {
    var classeId = document.getElementById('create-classe').value;
    var etudiantSelect = document.getElementById('create-etudiant');
    var options = etudiantSelect.options;
    for (var i = 0; i < options.length; i++) {
        var opt = options[i];
        if (opt.value === "") continue; // garde l'option par défaut
        opt.style.display = (opt.dataset.classeId === classeId) ? "" : "none";
    }
    etudiantSelect.value = ""; // réinitialiser la sélection
}
</script>
```

**Approche B (rechargement Ajax)** :
- Ajouter une action contrôleur `GetEtudiantsParClasse(int classeId)` qui retourne JSON.
- Quand la classe change, appeler cette action et reconstruire le dropdown étudiant dynamiquement.

**Nécessité côté modèle/service** : l'entité `Etudiant` doit exposer l'ID de la classe à laquelle il est inscrit (ou le service doit pouvoir fournir cette association). Vérifier `Services/AcademieService.cs` et les modèles `Etudiant`, `Inscription`.

---

## Récapitulatif des fichiers concernés

| Fichier | Ce qu'il faut faire |
|---------|---------------------|
| `Controllers/AcademieController.cs` | Ajouter actions `Edit*` (GET + POST) pour année, semestre, niveau, classe, matière ; vérifier `CreateSeance` |
| `Services/IAcademieService.cs` | Ajouter signatures `Get*ByIdAsync` et `Update*Async` |
| `Services/AcademieService.cs` | Implémenter les méthodes de lecture par ID et de mise à jour |
| `Views/Academie/Annees.cshtml` | Ajouter colonne "Actions" avec bouton Modifier vers `EditAnnee` |
| `Views/Academie/Semestres.cshtml` | Idem vers `EditSemestre` |
| `Views/Academie/Niveaux.cshtml` | Idem vers `EditNiveau` |
| `Views/Academie/Classes.cshtml` | Idem vers `EditClasse` |
| `Views/Academie/Matieres.cshtml` | Idem vers `EditMatiere` |
| `Views/Academie/EditAnnee.cshtml` | **Créer** : formulaire de modification d'année |
| `Views/Academie/EditSemestre.cshtml` | **Créer** : formulaire de modification de semestre |
| `Views/Academie/EditNiveau.cshtml` | **Créer** : formulaire de modification de niveau |
| `Views/Academie/EditClasse.cshtml` | **Créer** : formulaire de modification de classe |
| `Views/Academie/EditMatiere.cshtml` | **Créer** : formulaire de modification de matière |
| `Views/Academie/CreateAnnee.cshtml` | Corriger la saisie des dates (`value` au format `yyyy-MM-dd`, gestion JS) |
| `Views/Academie/Seances.cshtml` | Vérifier les `name` des champs, vérifier l'affichage des erreurs TempData |
| `Views/Academie/Inscriptions.cshtml` | Ajouter `data-classe-id` sur les options étudiant + JS de filtrage par classe |

---

## Ordre suggéré d'implémentation

1. **Dates** : corriger `CreateAnnee.cshtml` et `Seances.cshtml` (format des valeurs, binding `DateOnly`/`TimeOnly`).
2. **Modification** : ajouter les actions `Edit*` dans le contrôleur, les méthodes dans le service, les vues `Edit*.cshtml`, et les boutons Modifier dans les Index.
3. **Séance / Enseignant** : déboguer `CreateSeanceAsync` et vérifier que les `name` du formulaire correspondent aux paramètres du contrôleur.
4. **Inscription par classe** : ajouter `data-classe-id` et le JavaScript de filtrage dans `Inscriptions.cshtml`.

Après chaque étape, tester avec `dotnet build eCampus.web/eCampus.web.csproj`.
- `EditMatiere(int id, Matiere m)` → vue `EditMatiere.cshtml`, service `UpdateMatiereAsync`