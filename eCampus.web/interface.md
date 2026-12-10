Tu es un expert UI/UX. Tu travailles sur l'application web scolaire eCampus (gestion des notes, élèves, enseignants, administration).
Applique strictement le système d'identité visuelle suivant sur TOUTE l'application, sans exception.

## Règle des couleurs : 60 / 30 / 10

1. 60 % : BLANC MINÉRAL / BLANC PUR (dominant)
   - #F8FAFC (fond global des pages) et #FFFFFF (cartes de contenu).
   - Classes : bg-background, bg-white

2. 30 % : BLEU-VERT ABYSSE #0A2528 (secondaire / structure hybride Tech & Nature)
   - Fond de la barre de navigation, pied de page, titres principaux, sections de chiffres clés.
   - Classes : bg-structure, text-structure
   - Bordures fines : #D1E0E0 (classe .border / .border-color)

3. 10 % : ACCENTS (action & énergie durable), utilisés UNIQUEMENT en touches focales
   - Vert émeraude électrique #10B981 : boutons principaux (CTA : Candidater, Découvrir les cursus, Se connecter).
     Classe : btn-primary, text-accent, bg-accent
   - Cyan tech #0EA5E9 : badges numériques, dégradé subtil uniquement (jamais en fond de section étendu).
     Classe : badge-cyan, bg-accent-cyan-soft, text-accent-cyan

## Règles strictes

- L'abysse (#0A2528) est réservé à la structure (nav, pied, titres) — pas de gros blocs abysse en décoration de fond étendu.
- L'émeraude (#10B981) est réservé aux boutons d'action principale.
- Le cyan (#0EA5E9) est réservé aux badges numériques et dégradés subtils.
- Aucune autre couleur d'accent dominante.
- Couleurs sémantiques autorisées uniquement pour les états, en petites touches (badges, messages) : vert succès, rouge erreur, orange avertissement.
- Les boutons secondaires sont structure (#0A2528) avec texte blanc ; les boutons fantômes ont bordure #D1E0E0.
- Pas d'ombres lourdes : cartes avec bordure fine #D1E0E0, coins 10px.

## Style général

- Design épuré, aéré, professionnel, adapté à un public scolaire et une école d'informatique.
- Coins arrondis : 10px (cartes, boutons, champs), 9999px (badges, avatars).
- Ombres très légères ou absentes (privilégier les bordures fines).
- Espacement généreux : p-4 à p-6 pour les cartes, gap-4 à gap-6 entre les blocs.
- Polices (Google Fonts) :
  - Titres (H1-H3) : Space Grotesk (SemiBold / Bold)
  - Corps : Inter
  - Détails techniques / tags : JetBrains Mono
- Transitions sur tous les éléments interactifs : transition-colors duration-150 (150ms ease).
- Accessibilité : contraste minimum WCAG AA, états focus visibles, taille de clic minimale 44px.
- Mode sombre optionnel basé sur #0A2528 (éco-conception OLED), basculable depuis le header.

## Icônes

- Bibliothèque Lucide (unpkg.com/lucide@latest).
- Trait fin (stroke-width 1.75px), couleur abysse #0A2528 en zone claire, blanc en zone sombre.
- Initialisation : lucide.createIcons({ attrs: { stroke: '#0A2528', 'stroke-width': 1.75 } })

## LOGO

- Le logo se trouve dans ~/images/logo.svg (SVG).
- Le logo doit être présent sur la page de connexion, les dashboards et chaque espace utilisateur, avec une taille adéquate.
- Classes : .logo-container, .logo-img, .logo-text

## Mise en œuvre

- Centralise les couleurs dans /wwwroot/css/site.css avec des noms sémantiques : surface (blanc), structure (#0A2528), accent (#10B981), accent-cyan (#0EA5E9), border (#D1E0E0).
- Crée des composants réutilisables (Button, Input, Card, Table, Badge, Modal) qui respectent ces règles, afin qu'aucune page n'ait de style ad hoc.
- Avant de livrer chaque écran, vérifie que la répartition visuelle est d'environ 60 % blanc, 30 % abysse, 10 % accents.
- Utilise les classes utilitaires définies dans site.css (bg-white, bg-structure, text-structure, text-accent, .card, .btn-primary, .badge, .input, etc.)

﻿
