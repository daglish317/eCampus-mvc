MODULE 1 — Authentification et gestion des comptes
Concerne
Création des comptes, connexion, mot de passe, activation/désactivation, aiguillage vers l'espace du rôle. Aucune donnée académique.
Ce que fait et voit chaque acteur
Administrateur système
Voit la liste de tous les comptes : nom, prénom, email, rôles, état (actif / désactivé)
Crée un compte enseignant, responsable pédagogique ou étudiant
Choisit le mot de passe initial de chaque personne
Désactive un compte, le réactive
Voit son tableau de bord : total comptes, actifs, désactivés, répartition par rôle
N'a accès à aucun écran académique
Responsable pédagogique / Enseignant / Étudiant
Se connecte avec l'email et le mot de passe reçus
Doit remplacer son mot de passe à la première connexion, sans possibilité d'y échapper
Peut changer son mot de passe à tout moment
Arrive automatiquement sur le tableau de bord de son rôle
Ne crée, ne désactive, ne voit aucun compte
Visiteur non connecté
Voit l'accueil public et la page de connexion
N'accède à aucune autre page
Contraintes techniques
Email et identité
Tout email se termine par @saintjeaningenieur.org, comparaison insensible à la casse
La partie locale avant @ est obligatoire
Un email ne peut être utilisé deux fois
Nom et prénom obligatoires
Un étudiant requiert un matricule, unique en base
Le rôle attribué vient de l'action appelée, jamais d'un champ du formulaire
Mot de passe
Hashage par ASP.NET Core Identity uniquement, aucun hashage manuel
Jamais de mot de passe en base en clair, dans les logs, ni renvoyé dans une vue
À la création : indicateur de changement obligatoire positionné
Un middleware bloque toute navigation tant que le changement n'est pas fait
Seules la page de changement et la déconnexion sont exemptées
Le nouveau mot de passe doit différer du temporaire, la confirmation doit correspondre, l'ancien doit être correct
Après changement, le cookie d'authentification est régénéré
Création
Compte + rôle + entité métier dans une seule transaction
Si l'entité métier échoue, le compte et le rôle sont annulés
Une notification est envoyée après validation de la transaction
Un échec de notification ne détruit pas le compte : succès partiel avec avertissement
SMTP avec TLS obligatoire ; sans configuration, mode journal sans envoi réel
Désactivation
Verrouillage du compte, jamais de suppression physique
Contrôle du rôle administrateur dans le service, pas seulement au contrôleur
Interdit de désactiver son propre compte
Interdit de désactiver le dernier administrateur actif
Le cookie déjà émis est invalidé
Réversible, historique métier préservé
Aiguillage
Chaque rôle a sa propre URL de tableau de bord
Chaque action de tableau de bord porte son propre rôle : taper l'URL d'un autre rôle est refusé
Un compte sans rôle voit une page explicite, pas une erreur
Divers
Secrets hors du dépôt : administrateur initial, seed, SMTP
Journalisation des actions d'administration avec identifiants pseudonymisés
MODULE 2 — e-Académie
Concerne
Structure de l'établissement et planification pédagogique : années académiques, semestres, niveaux, classes, matières, programmes, étudiants, inscriptions, enseignants, affectations, programmes hebdomadaires, séances.
Ce que fait et voit chaque acteur
Responsable pédagogique
Crée et modifie les années académiques, semestres, niveaux, classes, matières
Crée les programmes (matière + niveau + semestre + année)
Inscrit les étudiants dans une classe pour une année
Affecte un enseignant à un programme, avec date de début
Clôture une affectation par une date de fin
Crée les programmes hebdomadaires et les séances
Publie les programmes hebdomadaires, puis les séances
Voit tout le référentiel
Enseignant
Voit les séances qui lui sont attribuées et publiées
Ne modifie aucune donnée du référentiel
Étudiant
Voit le résultat de son inscription à travers son espace de consultation
Ne modifie rien
Administrateur système
Aucun accès aux écrans académiques
Contraintes techniques
Unicité et relations
Une seule année académique active à la fois : index unique partiel
Matricule étudiant unique
Un compte ↔ un enseignant, un compte ↔ un étudiant : relations 1-1
Suppression d'un compte ne supprime ni l'enseignant ni l'étudiant : Restrict
Affectations
Une affectation porte DateDebut et DateFin nullable
Clôture par date de fin, jamais par suppression
Un enseignant ne peut avoir deux affectations actives sur le même programme
L'accès à un cahier dépend d'une affectation valide à la date de la séance
Publication
Un programme hebdomadaire et une séance ont chacun un indicateur de publication
La publication est un acte explicite, avec auteur et date
Une séance non publiée n'est pas à disposition de l'enseignant
Sécurité
Tous les contrôleurs du module exigent le rôle responsable pédagogique
Toute action POST exige un jeton antiforgery
MODULE 3 — e-TextBook
Concerne
Trace du contenu réellement enseigné lors de chaque séance, sa validation par le responsable pédagogique, et sa consultation par les étudiants.
Ce que fait et voit chaque acteur
Enseignant
Voit la liste de ses séances publiées, avec l'état du cahier de chacune
Ouvre une séance : le cahier et l'entrée se créent automatiquement si nécessaire
Renseigne : contenu enseigné, activités réalisées, activités prévues
Enregistre en brouillon sans soumettre
Soumet au responsable pédagogique
Voit le motif d'un retour et corrige son entrée
Resoumet après correction
Voit son entrée en lecture seule une fois validée
Voit son tableau de bord : séances non remplies, en préparation, retournées, en attente, validées
Reprend le travail d'un enseignant remplacé si le cahier est encore en brouillon ou retourné
Responsable pédagogique
Voit la file des cahiers soumis, triés par date de soumission
Ouvre le détail complet d'une entrée
Valide une entrée
Retourne une entrée avec un commentaire obligatoire
Voit l'historique complet des décisions sur une entrée
Voit toutes les séances d'un programme, y compris celles non remplies
Voit le suivi : heures prévues, heures réalisées, nombre de séances validées, en attente, non remplies
Filtre les programmes par année académique, y compris les années archivées
Voit son tableau de bord : cahiers en attente, programmes suivis, file prioritaire
Accède à la gestion des affectations depuis la fiche d'un programme
Étudiant
Voit les cahiers validés des séances de son niveau d'inscription, pour l'année en cours
Pour chaque cahier : matière, date, horaire, salle, enseignant, contenu enseigné, activités réalisées et prévues
Voit son tableau de bord : nombre de cahiers disponibles, derniers cahiers validés
Ne peut rien créer, modifier, supprimer
Sans inscription : liste vide avec message explicite
Administrateur système
Aucun accès aux cahiers
Contraintes techniques
Cahier et entrée
Un seul cahier par programme : index unique sur ProgrammeId
Création automatique et idempotente à la première ouverture
Deux appels concurrents ne créent pas de doublon : l'exception d'unicité est interceptée et l'existant retourné
Une seule entrée par séance : index unique sur SeanceId
Le cahier et ses entrées sont deux entités distinctes
Conditions d'ouverture
L'appelant doit être l'enseignant titulaire de la séance
Il doit être affecté au programme à la date de la séance
La séance doit être publiée
Le programme hebdomadaire parent doit être publié
La séance ne doit pas être dans le futur
Le programme doit être actif
Cycle de vie
Statuts : non rempli, en préparation, en attente, validé, retourné
Enregistrer ne change pas le statut
Le contenu enseigné est obligatoire pour soumettre, pas pour enregistrer
Soumettre positionne le statut en attente et horodate
En préparation et retourné sont modifiables ; en attente et validé sont figés
Seul l'auteur peut modifier son entrée
Reprise après remplacement
Le nouveau titulaire reprend une entrée en préparation ou retournée
Une entrée en attente ou validée conserve son auteur d'origine
L'ancien titulaire ne peut plus modifier après reprise
Décisions
Seul le responsable pédagogique valide ou retourne, contrôlé dans le service
Un retour exige un commentaire non vide
Chaque décision est enregistrée : auteur, date, type, commentaire
L'historique est conservé, jamais écrasé
Une entrée retournée puis resoumise peut être re-validée
Suivi
Heures réalisées = somme des durées des séances validées uniquement
Les séances non remplies apparaissent dans la liste du responsable
Consultation étudiant
Chaîne obligatoire : compte → étudiant → inscription de l'année active → classe → niveau → programmes → séances → entrées
Double filtre : niveau d'inscription et statut validé
Séance et programme hebdomadaire doivent être publiés
Aucune action d'accès à une entrée par identifiant : prévention de l'accès direct à un objet
Compte sans entité étudiant, ou étudiant sans inscription : liste vide sans exception
Base de données
Toutes les clés étrangères du module en DeleteBehavior.Restrict
OnModelCreating doit se terminer par le chargement automatique des configurations EF ; sans cette ligne, les index uniques et contraintes disparaissent silencieusement
SQLite ne sait pas trier ni sommer un TimeSpan : tri et somme effectués en mémoire après matérialisation
Sécurité
Espace enseignant : rôle enseignant
Espace validation et suivi : rôle responsable pédagogique
Espace consultation : rôle étudiant
Toute action POST exige un jeton antiforgery


MODULE 4 — e-Présence
Concerne
Cahier d'appel en ligne. Enregistrement des présences et absences par séance, calcul des heures, statistiques, alerte au seuil d'absence, correction contrôlée, rapports exportables. EF11 à EF14.
Ce que fait et voit chaque acteur
Enseignant
Sélectionne une séance qui lui est affectée
Voit la liste officielle des étudiants inscrits dans la classe concernée, pour l'année académique
Pour chaque étudiant, indique l'un des trois cas :
Présent : a assisté à toute la séance
Absent : n'a assisté à aucune heure
Heures d'absence : saisit uniquement le nombre d'heures manquées
Voit les heures de présence et d'absence calculées automatiquement
Enregistre la feuille de présence
Consulte les informations de présence relevant de ses autorisations
Ne peut pas corriger une feuille déjà enregistrée
Ne crée pas les séances planifiées
Responsable pédagogique
Corrige les feuilles de présence après enregistrement — seul lui le peut
Voit pour chaque correction : valeur initiale, nouvelle valeur, auteur, date
Consulte les statistiques : heures de cours prévues, heures de présence, heures d'absence, taux de présence
Filtre par période, étudiant, classe, matière, enseignant
Reçoit les alertes d'absence au seuil de 15 heures
Consulte l'étudiant concerné par une alerte, son cumul d'absences, son historique
Génère et exporte les rapports de présence
Filtre les rapports par année académique, période, classe, matière, étudiant, enseignant
Exporte en PDF, Excel (.xlsx), CSV (.csv)
Voit les données historiques après la fin de l'année académique
Étudiant
Voit ses heures de cours prévues
Voit ses heures de présence
Voit ses heures d'absence
Voit son taux de présence
Voit le détail de ses absences par date, matière et séance
Voit l'historique de ses présences pour l'année académique sélectionnée
Voit uniquement ses propres données
Ne modifie rien : en cas d'erreur, il contacte le responsable pédagogique hors plateforme
Administrateur système
Aucune action sur les présences. Le cahier des charges précise qu'il n'obtient pas automatiquement les droits pédagogiques.
Contraintes techniques
Lien avec la séance
Chaque feuille de présence est liée à une séance planifiée — RG11.1
e-TextBook et e-Présence utilisent le même enregistrement de séance, jamais deux séances indépendantes — RG05.9, principe de cohérence n°3
Seul l'enseignant autorisé pour la séance peut enregistrer — RG11.2
La liste affichée correspond aux étudiants inscrits dans la classe pour l'année académique — RG11.3
Unicité
Un étudiant ne doit avoir qu'un seul enregistrement de présence par séance — RG11.9
Contrainte d'unicité composite (SeanceId, EtudiantId) en base — ENF13
Calcul des heures
Présent → heures de présence = durée totale de la séance, heures d'absence = 0 — RG11.4
Absent → heures de présence = 0, heures d'absence = durée totale de la séance — RG11.5
Heures d'absence saisies → Heures de présence = Durée totale de la séance − Heures d'absence — RG11.6
Les heures d'absence ne peuvent être ni négatives, ni supérieures à la durée de la séance — RG11.7
Les retards ne sont pas gérés séparément : les heures non suivies sont des heures d'absence — RG11.8
Taux de présence = (Heures de présence ÷ Heures de cours prévues) × 100 — RG12.5
Les heures prévues proviennent des séances planifiées du programme hebdomadaire publié — RG12.1, principe n°7
Correction
Après enregistrement, toute correction nécessite le responsable pédagogique — RG11.10
Chaque correction conserve valeur initiale, nouvelle valeur, auteur, date — RG11.11
Les corrections sont répercutées dans les statistiques, les calculs et les rapports — RG12.2, RG13.4, RG14.3
Toute correction est historisée — RG13.8, ENF06
Alerte d'absence
Déclenchée quand le cumul des absences d'un étudiant atteint 15 heures — RG12.6
Générée une seule fois par étudiant — RG12.7
La trace de l'alerte est conservée — RG12.9
Pas de régénération à chaque consultation, ni lorsque le cumul dépasse 15 heures — RG12.9
Conservation et accès
Les feuilles restent consultables après la fin de l'année académique — RG11.12, RG12.4, RG14.5
Les historiques et statistiques sont filtrables selon les droits — RG12.3
Un étudiant n'accède jamais aux données d'un autre — RG13.1, ENF02
Seul le responsable pédagogique génère et exporte les rapports globaux — RG14.1
Les exports respectent les permissions de celui qui les génère — ENF32
Rapports
Distinguent heures prévues, heures de présence, heures d'absence — RG14.4
Formats PDF, Excel (.xlsx), CSV (.csv) — RG14.6
Calculés à partir des séances planifiées et des feuilles enregistrées et corrigées — RG14.3
Les filtres limitent les données aux critères demandés — ENF09
Tests exigés explicitement
Calculs d'heures de présence et d'absence — ENF35
Déclenchement de l'alerte au seuil de 15 heures — ENF35
Correction contrôlée des présences — ENF36
Cohérence des séances partagées entre e-TextBook et e-Présence — ENF36
Exports PDF, Excel, CSV — ENF36
MODULE 5 — e-Babillard
Concerne
Publication d'annonces en ligne destinées à tous les utilisateurs de la plateforme. Aucune diffusion ciblée. EF15.
Ce que fait et voit chaque acteur
Responsable pédagogique
Accède à la rubrique e-Babillard
Prépare une annonce avec un titre et un contenu
Publie l'annonce
Voit toutes les annonces publiées
Supprime une annonce pour la remplacer : il supprime, prépare une nouvelle version, publie à nouveau
Ne peut pas modifier directement une annonce publiée
Administrateur système
Voit toutes les annonces publiées
Ne publie, ne modifie, ne supprime aucune annonce
Enseignant
Voit toutes les annonces publiées
Ne publie, ne modifie, ne supprime aucune annonce
Étudiant
Voit toutes les annonces publiées
Ne publie, ne modifie, ne supprime aucune annonce
Contraintes techniques
Autorisation
Seul le responsable pédagogique publie — RG15.1, ENF02
Toutes les annonces sont visibles par tous les utilisateurs, sans ciblage par classe ni par rôle — RG15.2
Contenu
Titre obligatoire — RG15.3
Contenu obligatoire — RG15.3
Traçabilité
Identité de l'auteur enregistrée — RG15.4
Date et heure de publication enregistrées automatiquement — RG15.6
Date et heure affichées avec l'annonce — RG15.6
Après une nouvelle publication, la nouvelle date et heure sont enregistrées et affichées — RG15.7
Cycle de vie
Une annonce publiée n'est pas modifiable directement — RG15.5
Modification = suppression + nouvelle version + nouvelle publication — RG15.5
La suppression d'annonce est explicitement autorisée par le comportement fonctionnel de ce module — ENF34

Création du cahier
Automatique à la création de l'association matière-niveau — RG07.1
À la première ouverture d'une séance par l'enseignant
Historique des modifications
Conserver l'historique des soumissions et des modifications — RG09.9
Historique des décisions conservé, pas celui des modifications de contenu
Rapports d'heures
Par période, enseignant, matière, niveau — EF08
Par programme uniquement