# Parcours à deux chantiers

Démarrer dans Assets/Scenes/Tutorial.unity.
À la fin du tutoriel : E ouvre le chantier 2 ; R rejoue le tutoriel.
À la fin du chantier 2 : E / R rejoue ; T revient au tutoriel.

## Interactions
Clic gauche ou E sur une tuile : inspection immédiate avec barre d'actions.
Déplacer la souris pour tourner l'objet en inspection, sans clic.
La barre permet de confirmer le diagnostic, retirer, poser ou contrôler selon l'état.
Confirmer un diagnostic conserve l'objet en inspection ; aucune nouvelle sélection nécessaire.
E déclenche l'action affichée ; Échap repose l'objet et rend le contrôle au joueur.
Les conditions de préparation, diagnostic et matériau restent appliquées.

## Pose
Clic gauche maintenu + souris : déplacer la tuile dans le cadre.
Molette : tourner. E : poser lorsque ALIGNÉE apparaît.
H : commandes supplémentaires ; Échap : annuler.
Une annulation conserve la tuile transportée.

## Navigation
Seul l'objectif courant indique la progression.
Pas de repères bleus, distances, flèches ou indications directionnelles automatiques.
Le cadre de pose reste une aide au contrôle de la tuile.
Interface et consignes françaises avec TextMesh Pro.

## Vérification
TileMenuSmokeTest couvre l'inspection immédiate, actions visibles, confirmation sans fermeture,
annulation, retrait, pose, contrôle, restauration des commandes et absence de repères dans les deux scènes.
Ces composants sont réservés aux tests et ne doivent pas être enregistrés dans les scènes.

## Superviseur
Le chef de chantier, près de l'établi, répond aux questions par clic / E. Les réponses sont scriptées et adaptées à la mission. Aucun indice n'est imposé ; le bilan ne valide pas automatiquement le chantier. Échap ferme le dialogue.

Le superviseur utilise les touches 1–5 (rangée supérieure ou pavé numérique) : mission, suite, tuile, bilan, indice. Échap ferme le dialogue. Les réponses sont courtes et le curseur reste verrouillé.

## Tutoriel guidé
Dans Tutorial uniquement, le chef mène dix étapes : casque, gants, chaussures, caisse à outils, échelle, diagnostic, retrait, tuile neuve, pose, contrôle. Il pointe l'objet démontré, mène vers l'échelle et rejoint la plateforme pendant la transition. Une seule courte consigne accompagne l'étape réelle ; l'objet est entouré en jaune pendant la démonstration. Le tutoriel ne valide jamais une action à la place du joueur. Les annulations conservent l'étape en cours. Le chantier 2 reste autonome avec aide à la demande.

La caisse à outils est obligatoire avant de monter dans les deux chantiers. Le deuxième briefing annonce que le chef observe et laisse le joueur travailler en autonomie.

## Enquête du chantier 2
Avant de monter : parler à Mme Martin, examiner le plafond de la chambre puis la trace dans les combles. Les portes permettent les allers-retours. Échap annule une observation ; E la confirme. Les protections et outils peuvent être pris en avance, sans sauter l’enquête. Voir ScenarioInfiltration.md pour le périmètre livré et la suite.
