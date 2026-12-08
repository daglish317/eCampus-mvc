# eCampus Design System

## Vue d'ensemble

Le système de design eCampus suit la règle **60/30/10** pour créer une interface claire et professionnelle :
- **60%** : Blanc (dominant)
- **30%** : Nuances de blanc (secondaire)  
- **10%** : Bleu (éléments cliquables UNIQUEMENT)

## Classes CSS personnalisées

Toutes les classes personnalisées sont définies dans `/wwwroot/css/site.css`.

### Boutons

```css
.btn-primary      /* Bouton principal bleu */
.btn-secondary    /* Bouton secondaire blanc avec bordure */
```

### Liens

```css
.link             /* Lien bleu cliquable */
```

### Cartes et conteneurs

```css
.card             /* Carte blanche avec ombre légère */
.table-container  /* Conteneur de tableau */
```

### Formulaires

```css
.input            /* Champ de texte */
.select           /* Menu déroulant */
.textarea         /* Zone de texte multi-lignes */
.checkbox, .radio /* Cases à cocher et boutons radio */

.form-group       /* Groupe de champ de formulaire */
.form-label       /* Label de champ */
.form-error       /* Message d'erreur */
.form-help        /* Texte d'aide */
```

### Badges

```css
.badge-success    /* Badge vert (succès) */
.badge-error      /* Badge rouge (erreur) */
.badge-warning    /* Badge orange (avertissement) */
.badge-primary    /* Badge bleu (info cliquable) */
.badge-neutral    /* Badge gris (neutre) */
```

### Alertes

```css
.alert            /* Conteneur d'alerte de base */
.alert-success    /* Alerte de succès */
.alert-error      /* Alerte d'erreur */
.alert-warning    /* Alerte d'avertissement */
.alert-info       /* Alerte d'information */
```

### Tableaux

```css
.table            /* Tableau avec styles de base */
```

### Typographie

```css
.page-title       /* Titre de page (h1) */
.section-title    /* Titre de section (h2) */
```

### Utilitaires

```css
.divider          /* Ligne de séparation */
.avatar           /* Avatar rond */
.logo-container   /* Conteneur de logo avec nom */
.logo-img         /* Image de logo */
.transition-base  /* Transition standard */
```

## Structure des vues

### Layout principal
- **Fichier** : `/Views/Shared/_Layout.cshtml`
- Header blanc avec logo et navigation
- Messages flash avec icônes
- Footer avec logo et informations

### Page de connexion
- **Fichier** : `/Views/Account/Login.cshtml`
- Layout standalone (sans header/footer)
- Centré verticalement avec logo proéminent
- Carte de connexion avec formulaire

### Dashboards
- **Étudiants** : `/Views/Home/EtudiantDashboard.cshtml`
- **Enseignants** : `/Views/Home/EnseignantDashboard.cshtml`
- **Responsables** : `/Views/Home/ResponsableDashboard.cshtml`
- **Administrateurs** : `/Views/Home/AdminDashboard.cshtml`

Chaque dashboard inclut :
- Header avec avatar coloré selon le rôle
- Cartes d'action avec icônes
- Statistiques visuelles (optionnel)
- Messages informatifs

## Logo

**Chemin** : `~/image/WhatsApp Image 2026-12-07 at 1.34.48 PM.jpeg`

**Tailles utilisées** :
- Header : `logo-img` (h-10 = 40px)
- Connexion : `h-20` (80px)
- Footer : `h-8` (32px)
- Dashboards : `h-24` (96px)

## Palette de couleurs

### Blanc (60%)
```
--color-white: #fff
```

### Nuances de blanc (30%)
```
--color-slate-50: oklch(98.4% .003 247.858)
--color-slate-100: oklch(96.8% .006 247.896)
--color-slate-200: oklch(92.9% .013 255.508)
--color-slate-300: oklch(86.9% .022 252.894)
--color-slate-500: oklch(55.4% .046 257.417)
--color-slate-600: oklch(44.6% .043 257.281)
--color-slate-700: oklch(37.2% .044 257.287)
--color-slate-900: oklch(20.8% .042 265.755)
```

### Bleu - Éléments cliquables (10%)
```
--color-blue-50: oklch(96.8% .027 254.604)
--color-blue-600: oklch(54.6% .245 262.881)
--color-blue-700: oklch(48.8% .243 264.376)
--color-blue-800: oklch(43.9% .223 266.278)
```

### Couleurs sémantiques (touches minimales)
```
/* Succès */
--color-emerald-50: oklch(97.8% .027 162.859)
--color-emerald-600: oklch(61.3% .177 165.606)

/* Erreur */
--color-red-50: oklch(97.1% .013 17.38)
--color-red-600: oklch(57.7% .245 27.325)

/* Avertissement */
--color-amber-50: oklch(97.5% .029 95.277)
--color-amber-500: oklch(78.1% .152 86.065)
```

### Variables sémantiques
```
--surface: var(--color-white)
--surface-muted: var(--color-slate-50)
--border: var(--color-slate-200)
--primary: var(--color-blue-600)
--primary-hover: var(--color-blue-700)
```

## Règles importantes

1. **Le bleu = cliquable** : Tout élément bleu DOIT être cliquable
2. **Pas de décoration bleue** : Pas de fonds de section bleus, pas de titres bleus non-cliquables
3. **60/30/10** : Vérifier visuellement la répartition des couleurs
4. **Accessibilité** : Taille de clic minimum 40px, contraste WCAG AA
5. **Transitions** : Toujours ajouter `transition-colors duration-150` aux éléments interactifs

## Exemples d'utilisation

### Créer une carte d'action cliquable

```html
<a class="card hover:shadow-md transition-all duration-150 hover:border-blue-200 group" 
   asp-controller="Controller" asp-action="Action">
    <div class="flex items-start justify-between mb-4">
        <div class="h-12 w-12 rounded-lg bg-blue-50 flex items-center justify-center group-hover:bg-blue-100 transition-colors duration-150">
            <!-- Icône SVG -->
        </div>
        <svg class="h-5 w-5 text-slate-400 group-hover:text-blue-600 transition-colors duration-150">
            <!-- Flèche SVG -->
        </svg>
    </div>
    <h2 class="text-lg font-semibold text-slate-900 mb-2">Titre</h2>
    <p class="text-sm text-slate-600">Description</p>
</a>
```

### Créer un formulaire avec validation

```html
<form method="post">
    <div class="form-group">
        <label asp-for="Email" class="form-label">Adresse e-mail</label>
        <input asp-for="Email" class="input" type="email" />
        <span asp-validation-for="Email" class="form-error"></span>
    </div>
    
    <button type="submit" class="btn-primary w-full">
        Envoyer
    </button>
</form>
```

### Créer une alerte de succès

```html
<div class="alert alert-success">
    <div class="flex items-start gap-3">
        <svg class="h-5 w-5 text-emerald-600 flex-shrink-0 mt-0.5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"></path>
        </svg>
        <span>Opération réussie !</span>
    </div>
</div>
```

## Tests d'accessibilité

- Vérifier le contraste avec un outil comme WebAIM Contrast Checker
- Tester la navigation au clavier (Tab, Enter, Espace)
- Vérifier que tous les états focus sont visibles
- S'assurer que les zones cliquables font au moins 40x40px

## Maintenance

Pour ajouter de nouveaux composants :
1. Suivre la règle 60/30/10
2. Ajouter les classes CSS dans `/wwwroot/css/site.css`
3. Documenter dans ce fichier
4. Créer des exemples d'utilisation
5. Tester l'accessibilité
