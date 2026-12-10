# Views.md — Inventaire et guide de refonte du design eCampus

Ce document recense **l'ensemble des vues (`.cshtml`)** du projet eCampus et explique la **méthodologie complète pour refaire tout le design** de l'application, fichier par fichier.

---

## 1. Inventaire des vues (`.cshtml`)

### Racine de `Views/`

| Fichier | Rôle |
|---------|------|
| `_ViewImports.cshtml` | Imports Razor partagés (namespaces, tag helpers) |
| `_ViewStart.cshtml` | Définition du layout par défaut (`_Layout`) |

### `Views/Shared/` (layout et composants partagés)

| Fichier | Rôle |
|---------|------|
| `_Layout.cshtml` | Layout principal : header, navigation, pied de page, zone de rendu `@RenderBody()`, bascule mode sombre |
| `_LoginPartial.cshtml` | Bloc utilisateur connecté / déconnexion affiché dans le header |
| `_ValidationScriptsPartial.cshtml` | Scripts de validation jQuery Validation Unobtrusive |
| `Error.cshtml` | Page d'erreur générique |

### `Views/Home/` (pages publiques et dashboards)

| Fichier | Rôle |
|---------|------|
| `Index.cshtml` | Page d'accueil publique (hero, grille des fonctionnalités, section info) |
| `Privacy.cshtml` | Page politique de confidentialité |
| `NoRole.cshtml` | Page affichée quand un compte n'a aucun rôle attribué |
| `AdminDashboard.cshtml` | Tableau de bord administrateur système |
| `ResponsableDashboard.cshtml` | Tableau de bord responsable pédagogique |
| `EnseignantDashboard.cshtml` | Tableau de bord enseignant |
| `EtudiantDashboard.cshtml` | Tableau de bord étudiant |

### `Views/Account/` (authentification)

| Fichier | Rôle |
|---------|------|
| `Login.cshtml` | Page de connexion (formulaire email/mot de passe) |
| `ChangePassword.cshtml` | Changement de mot de passe à la demande |
| `ChangePasswordObligatoire.cshtml` | Changement de mot de passe forcé (première connexion) |
| `AccessDenied.cshtml` | Page d'accès refusé |

### `Views/AdminUsers/` (gestion des comptes)

| Fichier | Rôle |
|---------|------|
| `Index.cshtml` | Liste de tous les comptes utilisateurs |
| `Create.cshtml` | Création d'un nouveau compte |

### `Views/Academie/` (e-Académie — référentiel pédagogique)

| Fichier | Rôle |
|---------|------|
| `Index.cshtml` | Accueil du module e-Académie |
| `Annees.cshtml` | Liste des années académiques |
| `CreateAnnee.cshtml` | Création d'une année académique |
| `Semestres.cshtml` | Liste des semestres |
| `CreateSemestre.cshtml` | Création d'un semestre |
| `Niveaux.cshtml` | Liste des niveaux |
| `CreateNiveau.cshtml` | Création d'un niveau |
| `Classes.cshtml` | Liste des classes |
| `CreateClasse.cshtml` | Création d'une classe |
| `Matieres.cshtml` | Liste des matières |
| `CreateMatiere.cshtml` | Création d'une matière |
| `Programmes.cshtml` | Liste des programmes |
| `ProgrammesHebdo.cshtml` | Programmes hebdomadaires |
| `Seances.cshtml` | Séances de cours |
| `Affectations.cshtml` | Affectations enseignants ↔ programmes |
| `Inscriptions.cshtml` | Inscriptions étudiants ↔ classes |

### `Views/CahierTexte/` (e-TextBook)

| Fichier | Rôle |
|---------|------|
| `MesSeances.cshtml` | Séances de l'enseignant |
| `Editer.cshtml` | Édition d'un cahier de texte |
| `ValidationIndex.cshtml` | File des cahiers à valider (responsable) |
| `Details.cshtml` | Détail d'un cahier |
| `Consultation.cshtml` | Consultation étudiant |

### `Views/Presences/` (e-Présence)

| Fichier | Rôle |
|---------|------|
| `MesSeances.cshtml` | Séances de l'enseignant pour l'appel |
| `Feuille.cshtml` | Feuille de présence à remplir |
| `MesPresences.cshtml` | Présences de l'étudiant |
| `Suivi.cshtml` | Suivi des absences (responsable) |
| `DetailsSeance.cshtml` | Détail d'une séance |

### `Views/Babillard/` (e-Babillard)

| Fichier | Rôle |
|---------|------|
| `Index.cshtml` | Liste des annonces publiées |
| `Create.cshtml` | Création d'une annonce |

## 2. Système de design actuel (charte 60/30/10)

### Palette de couleurs

| Pourcentage | Rôle | Couleur | Usage |
|-------------|------|---------|-------|
| **60%** | Dominant (espace & légèreté) | Blanc minéral `#F8FAFC` / blanc pur `#FFFFFF` | Fonds globaux, cartes de contenu |
| **30%** | Secondaire (structure Tech & Nature) | Bleu-vert abysse `#0A2528` | Navigation, pied de page, titres, sections de chiffres |
| **10%** | Accentuation (action & énergie) | Vert émeraude `#10B981` | Boutons principaux (CTA) |
| **10%** | Accent secondaire | Cyan tech `#0EA5E9` | Badges numériques, dégradé subtil uniquement |

### Typographie (Google Fonts)

| Élément | Police | Graisse |
|---------|--------|---------|
| Titres (H1-H3) | **Space Grotesk** | SemiBold / Bold |
| Corps de texte | **Inter** | 300-600 |
| Détails techniques / tags | **JetBrains Mono** | 400-500 |

### Composants de base

- **Cartes** : fond blanc, bordure fine `#D1E0E0`, coins 10px, pas d'ombre lourde
- **Boutons** : `.btn-primary` (émeraude), `.btn-secondary` (abysse), `.btn-ghost` (transparent bordure)
- **Badges** : police JetBrains Mono, coins arrondis (9999px)
- **Formulaires** : champs min-height 44px, bordure `#D1E0E0`, focus émeraude
- **Icônes** : bibliothèque Lucide, trait fin 1.75px, couleur abysse en zone claire / blanc en zone sombre
- **Mode sombre** : optionnel, basé sur `#0A2528`, basculable depuis le header

## 3. Fichiers concernés par le design (à maîtriser pour toute refonte)

### Fichiers CSS et statiques

| Chemin | Rôle |
|--------|------|
| `wwwroot/css/site.css` | **Fichier central du design system** : variables CSS, typographie, composants, utilitaires, mode sombre, compatibilité classes héritées |
| `wwwroot/images/logo.svg` | Logo de l'application (SVG, remplace l'ancienne image manquante) |
| `wwwroot/lib/` | Bibliothèques côté client (jQuery Validation, etc.) |

### Fichiers de layout et partials

| Chemin | Rôle |
|--------|------|
| `Views/Shared/_Layout.cshtml` | **Squelette de toutes les pages** : header, footer, navigation, import des polices, script Lucide, bascule sombre |
| `Views/Shared/_LoginPartial.cshtml` | Bloc utilisateur dans le header (avatar, déconnexion) |
| `Views/Shared/_ValidationScriptsPartial.cshtml` | Scripts de validation |
| `Views/Shared/_ViewImports.cshtml` | Namespaces et tag helpers globaux |
| `Views/Shared/_ViewStart.cshtml` | Layout par défaut |

### Fichiers de documentation

| Chemin | Rôle |
|--------|------|
| `DESIGN_SYSTEM.md` | Documentation détaillée du design system (palette, typographie, composants, règles 60/30/10) |
| `interface.md` | Règles strictes d'UI/UX et mise en œuvre |
| `Views.md` | Ce document : inventaire des vues + guide de refonte |

### Fichiers de configuration

| Chemin | Rôle |
|--------|------|
| `appsettings.json` | Chaîne de connexion SQLite (`App_Data/ecampus.db`) |
| `Program.cs` | Configuration de l'application, seed des données |
| `eCampus.web.csproj` | Dépendances du projet |

## 4. Comment refaire tout le design (méthodologie étape par étape)

### Étape 1 — Comprendre l'architecture CSS actuelle

Le projet utilise **Tailwind v4** via `@layer theme` et `@theme` dans `wwwroot/css/site.css`. Il n'y a pas de fichier `tailwind.config.js` ; toute la configuration est inline dans le CSS.

Le fichier `site.css` est organisé en sections :
1. **Reset Tailwind v4** (à ne pas modifier)
2. **Variables de design system** (`:root` avec `--ec-*`) — palette 60/30/10
3. **Sémantiques `@theme`** — correspondance Tailwind ↔ variables
4. **Base** (html, body, titres, liens)
5. **Utilitaires** (`.bg-white`, `.text-structure`, `.flex`, `.grid`, etc.)
6. **Composants** (`.btn`, `.card`, `.badge`, `.input`, `.table`, `.alert`, etc.)
7. **Composants de page** (`.page-title`, `.section-title`, `.logo-container`, `.hero-band`, `.dot-grid`)
8. **Mode sombre** (`@media (prefers-color-scheme: dark)` et classe `.dark`)
9. **Compatibilité classes héritées** (ancien Tailwind : `.bg-slate-900`, `.text-slate-600`, etc.)

### Étape 2 — Modifier les variables de couleur

Dans `wwwroot/css/site.css`, section `:root` :

```css
:root {
  /* 60% — Blanc minéral / blanc pur */
  --ec-bg: #F8FAFC;
  --ec-surface: #FFFFFF;
  --ec-white: #FFFFFF;
  
  /* 30% — Bleu-vert abysse */
  --ec-structure: #0A2528;
  --ec-structure-dark: #071A1C;
  --ec-structure-light: #0B3236;
  
  /* 10% — Accents */
  --ec-accent: #10B981;
  --ec-accent-hover: #059669;
  --ec-accent-cyan: #0EA5E9;
  --ec-accent-cyan-soft: rgba(14, 165, 233, 0.10);
  
  /* Bordures */
  --ec-border: #D1E0E0;
  --ec-border-hover: #B9CDCD;
  
  /* Typographie */
  --ec-font-titles: 'Space Grotesk', 'Inter', sans-serif;
  --ec-font-body: 'Inter', sans-serif;
  --ec-font-mono: 'JetBrains Mono', monospace;
  
  /* Formes */
  --ec-radius: 10px;
  --ec-transition: 150ms ease;
}
```

### Étape 3 — Ajouter/modifier un composant

1. Ajouter la classe CSS dans `wwwroot/css/site.css` (section appropriée)
2. Utiliser la classe dans les vues `.cshtml`
3. Documenter l'exemple dans `DESIGN_SYSTEM.md`

Exemple — carte d'action :

```html
<div class="card">
    <div class="flex items-center gap-3 mb-4">
        <div class="flex-shrink-0 h-12 w-12 rounded-lg bg-accent-cyan-soft flex items-center justify-center border border-accent-cyan-soft/50">
            <i data-lucide="graduation-cap" class="h-6 w-6 text-accent-cyan"></i>
        </div>
        <h3 class="section-title mb-0 text-lg">Nom du composant</h3>
    </div>
    <p class="text-secondary text-sm leading-relaxed">Description</p>
</div>
```

### Étape 4 — Appliquer le design à une vue existante

Pour chaque fichier `.cshtml` listé ci-dessus :

1. **Supprimer les classes Tailwind non définies** (anciennes : `bg-blue-50`, `text-slate-600`, `hover:shadow-md`, `shadow-sm`, etc. — elles sont mappées via le bloc de compatibilité mais doivent être remplacées à terme par les classes de la charte).
2. **Remplacer par les classes du design system** :
   - `.bg-structure` / `.text-structure` pour les zones de structure (30%)
   - `.bg-white` / `.bg-background` pour les fonds (60%)
   - `.btn-primary` pour les CTA (10% émeraude)
   - `.badge-accent` / `.badge-cyan` pour les étiquettes techniques
   - `.card` pour les cartes de contenu
   - `.input`, `.form-label`, `.form-group` pour les formulaires
   - `.alert`, `.alert-success`, `.alert-error`, etc. pour les messages
3. **Remplacer les icônes SVG inline par Lucide** : `<i data-lucide="nom-icone" class="h-5 w-5"></i>`
4. **Vérifier le contraste** WCAG AA et la taille de clic minimum 44px.

### Étape 5 — Gérer le mode sombre

Le mode sombre est déjà implémenté :
- Détection automatique via `prefers-color-scheme: dark`
- Bouton de bascule manuel dans le header (`#theme-toggle`)
- Variables surchargées dans `.dark` et `body.dark`

Pour ajouter un nouvel élément compatible sombre, déclarer ses couleurs dans le bloc `@media (prefers-color-scheme: dark)` et dans `.dark`.

### Étape 6 — Tester

1. `dotnet build` — doit afficher `0 Erreur(s)`
2. `dotnet run` — l'application doit démarrer (dossier `App_Data/` doit exister)
3. Vérifier visuellement :
   - Répartition 60/30/10
   - Cohérence des polices (Space Grotesk titres, Inter corps, JetBrains Mono tags)
   - Icônes Lucide chargées (trait 1.75px)
   - Bascule clair/sombre fonctionnelle
   - Accessibilité : contraste WCAG AA, zones clic ≥ 44px

## 5. Règles d'or pour toute modification de design

1. **Jamais de couleur en dur** dans les vues — utiliser les classes CSS du design system.
2. **Respecter la règle 60/30/10** : ~60% blanc, ~30% abysse, ~10% accents (émeraude/cyan).
3. **L'abysse (#0A2528) est réservé à la structure** (nav, pied, titres) — pas de gros blocs abysse en décoration.
4. **L'émeraude (#10B981) est réservé aux boutons d'action principale.**
5. **Le cyan (#0EA5E9) est réservé aux badges et dégradés subtils uniquement.**
6. **Bordures fines #D1E0E0**, coins 10px, pas d'ombres lourdes.
7. **Icônes Lucide uniquement**, trait fin 1.75px.
8. **Transitions légères** : `transition-colors duration-150` sur tous les éléments interactifs.
9. **Taille de clic minimum 44px** (accessibilité).
10. **Documenter tout nouveau composant** dans `DESIGN_SYSTEM.md`.

## 6. Fichiers à modifier prioritairement pour une refonte complète

| Priorité | Fichier | Action |
|----------|---------|--------|
| 1 | `wwwroot/css/site.css` | Ajuster variables, ajouter composants, mettre à jour compatibilité |
| 2 | `Views/Shared/_Layout.cshtml` | Vérifier header/footer, import polices, script Lucide, bascule sombre |
| 3 | `Views/Shared/_LoginPartial.cshtml` | Aligner couleurs bouton déconnexion et avatar |
| 4 | `Views/Home/Index.cshtml` | Modèle de page publique (hero, grille, badges) |
| 5 | `Views/Account/Login.cshtml` | Modèle de page standalone (carte, logo) |
| 6 | Toutes les vues de `Views/Home/*` | Dashboards par rôle |
| 7 | Toutes les vues de `Views/Academie/*` | Listes, formulaires, tableaux |
| 8 | Toutes les vues de `Views/CahierTexte/*` | Formulaires d'édition, validation |
| 9 | Toutes les vues de `Views/Presences/*` | Feuilles de présence, suivi |
| 10 | Toutes les vues de `Views/Babillard/*` | Annonces |
| 11 | Toutes les vues de `Views/AdminUsers/*` | Gestion comptes |
| 12 | Toutes les vues de `Views/Account/*` | Connexion, mot de passe, accès refusé |
| 13 | `DESIGN_SYSTEM.md` | Documenter les nouveaux composants |
| 14 | `interface.md` | Mettre à jour les règles d'UI |

---

*Document généré pour le projet eCampus-mvc — Design system 60/30/10 (Blanc minéral / Abysse / Émeraude-Cyan).*

﻿
