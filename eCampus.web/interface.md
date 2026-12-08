Tu es un expert UI/UX et Tailwind CSS. Tu travailles sur une application web
scolaire de gestion des notes (élèves, enseignants, administration).
Applique strictement le système d'identité visuelle suivant sur TOUTE
l'application, sans exception.

## Règle des couleurs : 60 / 30 / 10

1. 60 % : BLANC (dominant)
   - Fond principal des pages, cartes, tableaux, modales, formulaires, en-têtes.
   - Classes : bg-white

2. 30 % : NUANCE DE BLANC (secondaire)
   - Fond de l'application derrière les cartes, sidebar, zones de regroupement,
     en-têtes de tableau, lignes alternées, champs désactivés, séparateurs, bordures.
   - Classes : bg-slate-50, bg-slate-100, border-slate-200
   - Texte secondaire : text-slate-500 / text-slate-600
   - Texte principal : text-slate-900 (jamais de noir pur)

3. 10 % : BLEU (réservé UNIQUEMENT aux éléments cliquables / interactifs)
   - Boutons principaux, liens, onglets actifs, éléments de menu actifs,
     cases à cocher, boutons radio, toggles, pagination active, focus des champs.
   - Normal : bg-blue-600 / text-blue-600
   - Hover : hover:bg-blue-700 / hover:text-blue-700
   - Actif : active:bg-blue-800
   - Focus : focus:ring-2 focus:ring-blue-500 focus:ring-offset-2
   - Fond léger (élément de menu actif, badge cliquable) : bg-blue-50 text-blue-700

## Règles strictes

- Le bleu n'est JAMAIS utilisé pour la décoration (pas de gros blocs bleus,
  pas de fonds de section bleus, pas de titres bleus non cliquables).
  Si c'est bleu, c'est cliquable.
- Aucun dégradé, aucune autre couleur d'accent dominante.
- Couleurs sémantiques autorisées uniquement pour les états, en petites touches
  (badges, messages, notes) : vert (succès / note réussie : emerald-600),
  rouge (erreur / note échouée : red-600), orange (avertissement : amber-500).
  Elles ne doivent jamais dépasser le bleu en proportion.
- Les boutons secondaires sont blancs avec bordure : bg-white border border-slate-300
  text-slate-700 hover:bg-slate-50.

## Style général

- Design épuré, aéré, professionnel, adapté à un public scolaire.
- Coins arrondis : rounded-lg (cartes, boutons, champs), rounded-full (badges, avatars).
- Ombres très légères : shadow-sm (shadow-md uniquement pour modales et menus déroulants).
- Espacement généreux : p-4 à p-6 pour les cartes, gap-4 à gap-6 entre les blocs.
- Police : font-sans (Inter si disponible), titres en font-semibold, texte en font-normal.
- Tableaux de notes : en-tête bg-slate-50, lignes bg-white, survol hover:bg-slate-50,
  bordures divide-y divide-slate-200.
- Transitions sur tous les éléments interactifs : transition-colors duration-150.
- Accessibilité : contraste minimum WCAG AA, états focus visibles, taille de
  clic minimale de 40px.

## Mise en œuvre

- Centralise les couleurs dans tailwind.config.js (ou @theme en Tailwind v4)
  avec des noms sémantiques : surface (white), surface-muted (slate-50),
  border (slate-200), primary (blue-600), primary-hover (blue-700).
- Crée des composants réutilisables (Button, Input, Card, Table, Badge, Modal,
  Sidebar) qui respectent ces règles, afin qu'aucune page n'ait de style ad hoc.
- Avant de livrer chaque écran, vérifie que la répartition visuelle est bien
  d'environ 60 % blanc, 30 % nuance de blanc, 10 % bleu (éléments cliquables).

## LOGO

-le logo se trouve dans le dossier image tu rajoutera le logo sur la page de connexion ainsi que sur les different dashboard et de chaque utilisateur le logo doit etre present avec une taille adéquatte