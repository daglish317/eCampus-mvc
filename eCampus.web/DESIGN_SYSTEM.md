# eCampus Design System

## Vue d'ensemble

Le système de design eCampus suit la règle **60 / 30 / 10** pour créer une interface claire, rigoureuse et durable :

- **60 % — Couleur dominante (espace & légèreté)** : Blanc minéral `#F8FAFC` et blanc pur `#FFFFFF`. Fond global des pages et cartes de contenu.
- **30 % — Couleur secondaire (structure hybride Tech & Nature)** : Bleu-vert abysse / Ardoise forêt `#0A2528`. Barre de navigation, pied de page, titres principaux, sections de chiffres clés.
- **10 % — Couleur d'accentuation (action & énergie durable)** : Vert émeraude électrique `#10B981` pour les boutons principaux (CTA), soutenu par une nuance secondaire Cyan tech `#0EA5E9` (badges numériques, dégradé subtil).

## Palette de couleurs

### 60 % — Blanc minéral / blanc pur (dominant)

```css
--ec-bg: #F8FAFC;     /* fond global */
--ec-surface: #FFFFFF; /* cartes de contenu */
--ec-white: #FFFFFF;
```

### 30 % — Bleu-vert abysse (structure)

```css
--ec-structure: #0A2528;   /* nav, pied, titres */
--ec-structure-dark: #071A1C;
--ec-structure-light: #0B3236;
--ec-border: #D1E0E0;      /* bordures fines gris-vert */
--ec-border-hover: #B9CDCD;
```

### 10 % — Accents (action & énergie)

```css
--ec-accent: #10B981;      /* vert émeraude — boutons CTA */
--ec-accent-hover: #059669;
--ec-accent-cyan: #0EA5E9; /* cyan tech — badges, dégradé */
--ec-accent-cyan-soft: rgba(14, 165, 233, 0.10);
```

### Typographie

- **Titres** : `Space Grotesk` (SemiBold / Bold) — géométrique, futuriste
- **Corps** : `Inter` — lisible, éco-conception
- **Détails techniques / tags** : `JetBrains Mono` — filières, dates, indicateurs chiffrés

### Formes & mouvement

- Coins modérément arrondis : `10px`
- Transitions CSS légères : `150ms ease`
- Mode sombre optionnel basé sur `#0A2528` (OLED)

## Classes CSS personnalisées

Toutes les classes personnalisées sont définies dans `/wwwroot/css/site.css`.

### Typographie

| Élément | Police | Graisse | Usage |
|---------|--------|---------|-------|
| Titres (H1-H3) | Space Grotesk | SemiBold / Bold | Titres de page, titres de section |
| Corps de texte | Inter | 300-600 | Texte courant, paragraphes |
| Détails techniques | JetBrains Mono | 400-500 | Étiquettes de filières, dates, indicateurs chiffrés, badges |

### Boutons

```css
.btn-primary   /* Bouton principal émeraude (#10B981) - CTA */
.btn-secondary /* Bouton secondaire structure (#0A2528) */
.btn-ghost     /* Bouton fantôme (fond transparent, bordure gris-vert) */
```

### Liens

```css
.link   /* Lien émeraude cliquable, souligné finement */
```

### Cartes et conteneurs

```css
.card         /* Carte blanche, bordure #D1E0E0, coins 10px */
.table-container /* Conteneur de tableau */
.dot-grid     /* Motif de points subtils (5% opacité) */
.hero-band    /* Bandeau héro dégradé structure */
```

### Formulaires

```css
.form-group   /* Groupe de champ de formulaire */
.form-label   /* Label de champ */
.input        /* Champ de texte */
.select       /* Menu déroulant */
.textarea     /* Zone de texte multi-lignes */
.checkbox, .radio /* Cases à cocher et boutons radio */
.form-error   /* Message d'erreur */
.form-help    /* Texte d'aide */
```

### Badges (étiquettes techniques, police JetBrains Mono)

```css
.badge-accent   /* Badge émeraude */
.badge-cyan     /* Badge cyan tech (fond léger) */
.badge-structure/* Badge structure (#0A2528) */
.badge-neutral  /* Badge gris-vert neutre */
```

### Alertes

```css
.alert        /* Conteneur d'alerte de base */
.alert-success /* Alerte de succès (fond émerald 10%) */
.alert-error   /* Alerte d'erreur */
.alert-warning /* Alerte d'avertissement */
.alert-info    /* Alerte d'information */
```

### Tableaux

```css
.table   /* Tableau avec styles de base */
```

### Typographie de page

```css
.page-title   /* Titre de page (h1) */
.section-title /* Titre de section (h2/h3) */
```

### Utilitaires

```css
.divider      /* Ligne de séparation */
.avatar       /* Avatar rond (structure) */
.logo-container   /* Conteneur de logo avec nom */
.logo-img         /* Image de logo */
.transition           /* Transition standard */
.transition-colors    /* Transition couleurs */
```

## Structure des vues

### Layout principal

- **Fichier** : `/Views/Shared/_Layout.cshtml`
- Header **structure (#0A2528)** avec logo et navigation
- Pied de page **structure (#0A2528)** avec logo et informations
- Messages flash (alertes) avec icônes Lucide
- Bouton de basculement mode sombre (éco-conception OLED)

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
- Cartes d'action avec icônes Lucide
- Statistiques visuelles (optionnel)
- Messages informatifs

## Logo

**Chemin** : `~/images/logo.svg` (SVG, remplace l'ancienne image manquante)

**Tailles utilisées** :
- Header : `logo-img` (h-10 = 40px)
- Connexion : h-20 (80px)
- Footer : h-8 (32px)
- Dashboards : h-24 (96px)

## Règles importantes

1. **60/30/10** : Vérifier visuellement la répartition des couleurs (60 % blanc minéral, 30 % abysse, 10 % émeraude/cyan)
2. **Couleur structure (#0A2528)** : réservée à la navigation, pied de page, titres principaux — jamais pour la décoration de fonds étendus
3. **Accent émeraude (#10B981)** : réservé aux boutons d'action principale (Candidater, Découvrir les cursus, Se connecter)
4. **Cyan tech (#0EA5E9)** : utilisé uniquement en dégradé subtil ou sur les badges numériques
5. **Bordures** : fines gris-vert très clair (#D1E0E0), coins modérément arrondis (10px), pas d'ombres lourdes
6. **Accessibilité** : contraste WCAG AA, taille de clic minimum 44px, états focus visibles
7. **Transitions** : toujours ajouter `transition-colors duration-150` aux éléments interactifs
8. **Icônes** : bibliothèque Lucide, trait fin 1.75px, couleur abysse en zone claire / blanc en zone sombre

## Exemples d'utilisation

### Créer une carte d'action

```html
<div class="card">
    <div class="flex items-center gap-3 mb-4">
        <div class="flex-shrink-0 h-12 w-12 rounded-lg bg-accent-cyan-soft flex items-center justify-center border border-accent-cyan-soft/50">
            <i data-lucide="graduation-cap" class="h-6 w-6 text-accent-cyan"></i>
        </div>
        <h3 class="section-title mb-0 text-lg">e-Académie</h3>
    </div>
    <p class="text-secondary text-sm leading-relaxed">
        Gestion complète des classes et programmes académiques.
    </p>
</div>
```

### Créer un formulaire avec validation

```html
<form method="post">
    <div class="form-group">
        <label asp-for="Email" class="form-label">Adresse e-mail</label>
        <input asp-for="Email" class="input" type="email" />
        <span asp-validation-for="Email" class="form-error"></span>
    </div>
    <button type="submit" class="btn-primary w-full">Envoyer</button>
</form>
```

### Créer une alerte de succès

```html
<div class="alert alert-success">
    <div class="flex items-start gap-3">
        <svg class="h-5 w-5 text-accent flex-shrink-0 mt-0.5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"></path>
        </svg>
        <span>Opération réussie !</span>
    </div>
</div>
```

## Tests d'accessibilité

- Vérifier le contraste avec un outil comme WebAIM Contrast Calculator
- Tester la navigation au clavier (Tab, Entrée, Espace)
- Vérifier que tous les états `:focus-visible` sont visibles
- S'assurer que les zones cliquables font au moins 44×44 px
- Tester le basculement mode clair / sombre (bouton dans le header)

## Maintenance

Pour ajouter de nouveaux composants :

1. Respecter la règle 60 / 30 / 10
2. Ajouter les variables et classes CSS dans `/wwwroot/css/site.css`
3. Utiliser les icônes Linéaires Lucide (trait 1.75px, couleur #0A2528 en zone claire)
4. Documenter dans ce fichier
5. Créer des exemples d'utilisation
6. Tester l'accessibilité et le mode sombre

﻿
